import {
  getTasks,
  createTask as createTaskRequest,
  updateTask as updateTaskRequest,
  updateTaskStatus as updateTaskStatusRequest,
  deleteTask as deleteTaskRequest,
  getCurrentUser,
  logout as logoutRequest,
  getLoginUrl
} from './js/apiClient.js';

let tasks = [];
let currentUser = null;

const form = document.querySelector('#task-form');
const titleInput = document.querySelector('#title');
const prioritySelect = document.querySelector('#priority');
const descriptionInput = document.querySelector('#description');
const submitButton = document.querySelector('#submit-button');
const formMessage = document.querySelector('#form-message');
const refreshButton = document.querySelector('#refresh-button');

const tableBody = document.querySelector('#task-table-body');
const tableWrapper = document.querySelector('#table-wrapper');
const emptyState = document.querySelector('#empty-state');
const emptyStateTitle = document.querySelector('#empty-state-title');
const emptyStateMessage = document.querySelector('#empty-state-message');
const appMessage = document.querySelector('#app-message');

const filterStatus = document.querySelector('#filter-status');
const filterPriority = document.querySelector('#filter-priority');
const kpiTotal = document.querySelector('#kpi-total');
const kpiOpen = document.querySelector('#kpi-open');
const kpiProgress = document.querySelector('#kpi-progress');
const kpiCompleted = document.querySelector('#kpi-completed');
const connectionStatus = document.querySelector('#connection-status');
const connectionText = document.querySelector('#connection-text');
const userPanel = document.querySelector('#user-panel');
const currentUsername = document.querySelector('#current-username');
const currentUserRole = document.querySelector('#current-user-role');
const logoutButton = document.querySelector('#logout-button');

form.addEventListener('submit', handleCreateTask);
refreshButton.addEventListener('click', () => loadTasks({
  successMessage: 'Görev listesi API’den yenilendi.'
}));
filterStatus.addEventListener('change', applyFilters);
filterPriority.addEventListener('change', applyFilters);
tableBody.addEventListener('click', handleTaskAction);
logoutButton.addEventListener('click', handleLogout);

async function initializeApp() {
  setApplicationDisabled(true);
  showAppMessage('Oturum ve API bağlantısı kontrol ediliyor...', 'info');

  try {
    currentUser = await getCurrentUser();
    showCurrentUser();
    setApplicationDisabled(false);
    await loadTasks({ showLoading: false });
  } catch (error) {
    logClientError('Oturum bilgisi alınamadı', error);
    tasks = [];
    updateUI();
    setConnectionState(false);
    showAppMessage(error.message, 'error', getErrorSource(error));

    if (error.statusCode === 401) {
      connectionText.textContent = 'Giriş gerekli';
      window.setTimeout(() => {
        window.location.assign(getLoginUrl());
      }, 900);
    }
  }
}

function showCurrentUser() {
  currentUsername.textContent = currentUser.username;
  currentUserRole.textContent = currentUser.role;
  currentUserRole.className = `user-role role-${currentUser.role.toLowerCase()}`;
  userPanel.hidden = false;
}

async function handleLogout() {
  logoutButton.disabled = true;
  logoutButton.textContent = 'Çıkış yapılıyor...';

  try {
    await logoutRequest();
    window.location.assign(getLoginUrl());
  } catch (error) {
    logClientError('Çıkış yapılamadı', error);
    showAppMessage(error.message, 'error', getErrorSource(error));
    logoutButton.disabled = false;
    logoutButton.textContent = 'Çıkış Yap';
  }
}

async function loadTasks({ successMessage = '', showLoading = true } = {}) {
  setRefreshLoading(true);

  if (showLoading) {
    showAppMessage('Görevler API’den yükleniyor...', 'info');
  }

  try {
    const response = await getTasks();

    if (!Array.isArray(response)) {
      throw new Error('API beklenen görev listesini döndürmedi.');
    }

    tasks = response;
    updateUI();
    setConnectionState(true);

    if (successMessage) {
      showAppMessage(`${successMessage} Toplam ${tasks.length} kayıt var.`, 'success');
    } else {
      hideAppMessage();
    }

    return true;
  } catch (error) {
    logClientError('Görevler yüklenemedi', error);
    tasks = [];
    updateUI();
    setConnectionState(false);
    showAppMessage(error.message, 'error', getErrorSource(error));
    return false;
  } finally {
    setRefreshLoading(false);
  }
}

async function handleCreateTask(event) {
  event.preventDefault();
  hideFormMessage();

  const payload = {
    title: titleInput.value.trim(),
    priority: prioritySelect.value,
    description: descriptionInput.value.trim()
  };

  const validationError = validateTaskForm(payload);

  if (validationError) {
    showFormMessage(validationError.message, 'error', 'Frontend doğrulaması');
    validationError.field.focus();
    return;
  }

  setSubmitLoading(true);

  try {
    const createdTask = await createTaskRequest(payload);

    form.reset();
    titleInput.focus();
    setConnectionState(true);
    showFormMessage(`“${createdTask.title}” görevi veritabanına kaydedildi.`, 'success');
    await loadTasks({
      successMessage: 'Yeni görevden sonra liste yeniden yüklendi.',
      showLoading: false
    });
  } catch (error) {
    logClientError('Görev eklenemedi', error);
    showFormMessage(error.message, 'error', getErrorSource(error));
  } finally {
    setSubmitLoading(false);
  }
}

function handleTaskAction(event) {
  const actionButton = event.target.closest('[data-action]');

  if (!actionButton) {
    return;
  }

  const handlers = {
    status: saveTaskStatus,
    complete: completeTask,
    edit: editTask,
    delete: removeTask
  };

  handlers[actionButton.dataset.action]?.(actionButton);
}

async function saveTaskStatus(actionButton) {
  const taskId = Number(actionButton.dataset.id);
  const statusSelect = document.querySelector(`#status-${taskId}`);
  const selectedStatus = statusSelect.value;

  setActionLoading(actionButton, true, 'Kaydediliyor...');

  try {
    const updatedTask = await updateTaskStatusRequest(taskId, selectedStatus);
    setConnectionState(true);
    await loadTasks({
      successMessage: `“${updatedTask.title}” görevinin durumu güncellendi.`,
      showLoading: false
    });
  } catch (error) {
    logClientError('Durum güncellenemedi', error);
    showAppMessage(error.message, 'error', getErrorSource(error));
  } finally {
    setActionLoading(actionButton, false);
  }
}

async function completeTask(actionButton) {
  const taskId = Number(actionButton.dataset.id);
  const task = tasks.find(item => item.id === taskId);

  if (!task) {
    showAppMessage('Tamamlanacak görev bulunamadı.', 'error');
    return;
  }

  setActionLoading(actionButton, true, 'Tamamlanıyor...');

  try {
    const updatedTask = await updateTaskStatusRequest(taskId, 'Tamamlandı');
    setConnectionState(true);
    await loadTasks({
      successMessage: `“${updatedTask.title}” görevi tamamlandı.`,
      showLoading: false
    });
  } catch (error) {
    logClientError('Görev tamamlanamadı', error);
    showAppMessage(error.message, 'error', getErrorSource(error));
  } finally {
    setActionLoading(actionButton, false);
  }
}

async function editTask(actionButton) {
  const taskId = Number(actionButton.dataset.id);
  const task = tasks.find(item => item.id === taskId);

  if (!task) {
    showAppMessage('Güncellenecek görev bulunamadı.', 'error');
    return;
  }

  const title = window.prompt('Yeni görev başlığını yazın:', task.title);

  if (title === null) {
    return;
  }

  const priority = window.prompt(
    'Yeni önceliği yazın (Düşük, Orta veya Yüksek):',
    task.priority
  );

  if (priority === null) {
    return;
  }

  if (!title.trim()) {
    showAppMessage('Görev başlığı boş bırakılamaz.', 'error');
    return;
  }

  if (!['Düşük', 'Orta', 'Yüksek'].includes(priority)) {
    showAppMessage('Öncelik Düşük, Orta veya Yüksek olmalıdır.', 'error');
    return;
  }

  setActionLoading(actionButton, true, 'Güncelleniyor...');

  try {
    const updatedTask = await updateTaskRequest(taskId, {
      title: title.trim(),
      priority,
      description: task.description
    });

    setConnectionState(true);
    await loadTasks({
      successMessage: `“${updatedTask.title}” görevi güncellendi.`,
      showLoading: false
    });
  } catch (error) {
    logClientError('Görev güncellenemedi', error);
    showAppMessage(error.message, 'error', getErrorSource(error));
  } finally {
    setActionLoading(actionButton, false);
  }
}

async function removeTask(actionButton) {
  if (!currentUser?.canDelete) {
    showAppMessage('Bu işlem için Admin yetkisi gerekiyor.', 'error');
    return;
  }

  const taskId = Number(actionButton.dataset.id);
  const task = tasks.find(item => item.id === taskId);

  if (!task) {
    showAppMessage('Silinecek görev bulunamadı.', 'error');
    return;
  }

  const shouldDelete = window.confirm(
    `“${task.title}” görevi kalıcı olarak silinsin mi?`
  );

  if (!shouldDelete) {
    return;
  }

  setActionLoading(actionButton, true, 'Siliniyor...');

  try {
    await deleteTaskRequest(taskId);
    setConnectionState(true);
    await loadTasks({
      successMessage: `“${task.title}” görevi silindi.`,
      showLoading: false
    });
  } catch (error) {
    logClientError('Görev silinemedi', error);
    showAppMessage(error.message, 'error', getErrorSource(error));
  } finally {
    setActionLoading(actionButton, false);
  }
}

function renderTasks(items) {
  if (items.length === 0) {
    const hasTasks = tasks.length > 0;
    emptyStateTitle.textContent = hasTasks
      ? 'Filtreye uygun görev yok'
      : 'Henüz görev yok';
    emptyStateMessage.textContent = hasTasks
      ? 'Farklı bir durum veya öncelik seçerek tekrar deneyin.'
      : 'İlk görevi sol taraftaki form üzerinden API’ye ekleyebilirsiniz.';
    emptyState.hidden = false;
    tableWrapper.hidden = true;
    tableBody.innerHTML = '';
    return;
  }

  emptyState.hidden = true;
  tableWrapper.hidden = false;
  tableBody.innerHTML = items.map(task => {
    const priorityClass = getPriorityClass(task.priority);
    const statusClass = getStatusClass(task.status);
    const isCompleted = task.status === 'Tamamlandı';

    return `
      <tr>
        <td>
          <strong class="task-title">${escapeHtml(task.title)}</strong>
          <span class="task-description">${escapeHtml(task.description || 'Açıklama girilmedi.')}</span>
        </td>
        <td>
          <span class="badge ${priorityClass}">${escapeHtml(task.priority)}</span>
        </td>
        <td>
          <span class="badge ${statusClass}">${escapeHtml(task.status)}</span>
        </td>
        <td>${formatDate(task.createdAt)}</td>
        <td>
          <div class="task-actions">
            <label class="sr-only" for="status-${task.id}">
              ${escapeHtml(task.title)} durumunu seç
            </label>
            <select id="status-${task.id}" aria-label="${escapeHtml(task.title)} durumu">
              ${createStatusOptions(task.status)}
            </select>
            <button class="btn-action btn-status" type="button" data-action="status" data-id="${task.id}">
              Durumu Kaydet
            </button>
            <button
              class="btn-action btn-complete"
              type="button"
              data-action="complete"
              data-id="${task.id}"
              ${isCompleted ? 'disabled' : ''}>
              ${isCompleted ? 'Tamamlandı' : 'Tamamla'}
            </button>
            <div class="task-action-row">
              <button class="btn-action btn-edit" type="button" data-action="edit" data-id="${task.id}">
                Düzenle
              </button>
              ${currentUser?.canDelete ? `
                <button class="btn-action btn-delete" type="button" data-action="delete" data-id="${task.id}">
                  Sil
                </button>
              ` : ''}
            </div>
          </div>
        </td>
      </tr>
    `;
  }).join('');
}

function createStatusOptions(currentStatus) {
  return ['Açık', 'Devam Ediyor', 'Tamamlandı']
    .map(status => `
      <option value="${status}" ${status === currentStatus ? 'selected' : ''}>
        ${status}
      </option>
    `)
    .join('');
}

function applyFilters() {
  const statusValue = filterStatus.value;
  const priorityValue = filterPriority.value;

  const filteredTasks = tasks.filter(task => {
    const statusMatches = statusValue === 'all' || task.status === statusValue;
    const priorityMatches = priorityValue === 'all' || task.priority === priorityValue;
    return statusMatches && priorityMatches;
  });

  renderTasks(filteredTasks);
}

function updateKPIs() {
  kpiTotal.textContent = tasks.length;
  kpiOpen.textContent = tasks.filter(task => task.status === 'Açık').length;
  kpiProgress.textContent = tasks.filter(task => task.status === 'Devam Ediyor').length;
  kpiCompleted.textContent = tasks.filter(task => task.status === 'Tamamlandı').length;
}

function updateUI() {
  updateKPIs();
  applyFilters();
}

function getPriorityClass(priority) {
  if (priority === 'Yüksek') {
    return 'badge-danger';
  }

  if (priority === 'Orta') {
    return 'badge-warning';
  }

  return 'badge-success';
}

function getStatusClass(status) {
  if (status === 'Tamamlandı') {
    return 'badge-completed';
  }

  if (status === 'Devam Ediyor') {
    return 'badge-progress';
  }

  return 'badge-open';
}

function formatDate(value) {
  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return '-';
  }

  return new Intl.DateTimeFormat('tr-TR').format(date);
}

function setConnectionState(isConnected) {
  connectionStatus.classList.toggle('is-connected', isConnected);
  connectionStatus.classList.toggle('is-disconnected', !isConnected);
  connectionText.textContent = isConnected
    ? 'API bağlantısı aktif'
    : 'API bağlantısı kurulamadı';
}

function setSubmitLoading(isLoading) {
  submitButton.disabled = isLoading;
  submitButton.textContent = isLoading ? 'Gönderiliyor...' : 'API’ye Gönder';
}

function setRefreshLoading(isLoading) {
  refreshButton.disabled = isLoading;
  refreshButton.textContent = isLoading ? 'Yükleniyor...' : 'Yenile';
}

function setActionLoading(button, isLoading, loadingText = '') {
  if (!button.dataset.defaultText) {
    button.dataset.defaultText = button.textContent.trim();
  }

  button.disabled = isLoading;
  button.textContent = isLoading ? loadingText : button.dataset.defaultText;
}

function setApplicationDisabled(isDisabled) {
  form.querySelectorAll('input, select, textarea, button').forEach(element => {
    element.disabled = isDisabled;
  });
  refreshButton.disabled = isDisabled;
  filterStatus.disabled = isDisabled;
  filterPriority.disabled = isDisabled;
}

function validateTaskForm(payload) {
  if (!payload.title) {
    return {
      message: 'Görev başlığı boş bırakılamaz.',
      field: titleInput
    };
  }

  if (payload.title.length > 80) {
    return {
      message: 'Görev başlığı en fazla 80 karakter olabilir.',
      field: titleInput
    };
  }

  if (!['Düşük', 'Orta', 'Yüksek'].includes(payload.priority)) {
    return {
      message: 'Düşük, Orta veya Yüksek önceliklerinden birini seçin.',
      field: prioritySelect
    };
  }

  if (payload.description.length > 500) {
    return {
      message: 'Açıklama en fazla 500 karakter olabilir.',
      field: descriptionInput
    };
  }

  return null;
}

function getErrorSource(error) {
  const sources = {
    'backend-validation': 'Backend doğrulaması',
    authorization: 'Yetkilendirme',
    'not-found': 'API yanıtı',
    server: 'Güvenli sunucu hatası',
    network: 'Bağlantı hatası'
  };

  return sources[error?.category] ?? 'API hatası';
}

function logClientError(context, error) {
  console.warn(context, {
    statusCode: error?.statusCode ?? 0,
    category: error?.category ?? 'client',
    message: error?.message ?? 'Bilinmeyen hata',
    traceId: error?.traceId ?? null
  });
}

function setMessage(element, message, type, source = '') {
  element.replaceChildren();

  if (source) {
    const sourceLabel = document.createElement('strong');
    sourceLabel.className = 'message-source';
    sourceLabel.textContent = source;
    element.append(sourceLabel);
  }

  element.append(document.createTextNode(message));
  element.className = `${element === appMessage ? 'app-message' : 'form-message'} message-${type}`;
  element.hidden = false;
}

function showAppMessage(message, type = 'info', source = '') {
  setMessage(appMessage, message, type, source);
}

function hideAppMessage() {
  appMessage.hidden = true;
}

function showFormMessage(message, type = 'info', source = '') {
  setMessage(formMessage, message, type, source);
}

function hideFormMessage() {
  formMessage.hidden = true;
}

function escapeHtml(value) {
  const temporaryElement = document.createElement('div');
  temporaryElement.textContent = String(value);
  return temporaryElement.innerHTML;
}

initializeApp();
