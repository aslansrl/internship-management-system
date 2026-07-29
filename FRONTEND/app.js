const API_URL = 'http://localhost:5081/api/tasks';

let tasks = [];

const form = document.querySelector('#task-form');
const titleInput = document.querySelector('#title');
const prioritySelect = document.querySelector('#priority');
const descriptionInput = document.querySelector('#description');
const submitButton = document.querySelector('#submit-button');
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

form.addEventListener('submit', createTask);
refreshButton.addEventListener('click', () => loadTasks(true));
filterStatus.addEventListener('change', applyFilters);
filterPriority.addEventListener('change', applyFilters);
tableBody.addEventListener('click', updateTaskStatus);

async function loadTasks(showSuccessMessage = false) {
  setRefreshLoading(true);

  if (!showSuccessMessage) {
    showMessage('Görevler API’den yükleniyor...', 'info');
  }

  try {
    const response = await requestJson(API_URL);

    if (!Array.isArray(response)) {
      throw new Error('API beklenen görev listesini döndürmedi.');
    }

    tasks = response;
    updateUI();
    setConnectionState(true);

    if (showSuccessMessage) {
      showMessage(`${tasks.length} görev API’den yenilendi.`, 'success');
    } else {
      hideMessage();
    }
  } catch (error) {
    console.error('Görevler yüklenemedi:', error);
    tasks = [];
    updateUI();
    setConnectionState(false);
    showMessage(error.message, 'error');
  } finally {
    setRefreshLoading(false);
  }
}

async function createTask(event) {
  event.preventDefault();

  const payload = {
    title: titleInput.value.trim(),
    priority: prioritySelect.value,
    description: descriptionInput.value.trim()
  };

  if (!payload.title) {
    showMessage('Görev başlığı boş bırakılamaz.', 'error');
    titleInput.focus();
    return;
  }

  setSubmitLoading(true);

  try {
    const createdTask = await requestJson(API_URL, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(payload)
    });

    tasks.unshift(createdTask);
    form.reset();
    titleInput.focus();
    updateUI();
    setConnectionState(true);
    showMessage(`“${createdTask.title}” görevi API’ye eklendi.`, 'success');
  } catch (error) {
    console.error('Görev eklenemedi:', error);
    showMessage(error.message, 'error');
  } finally {
    setSubmitLoading(false);
  }
}

async function updateTaskStatus(event) {
  const actionButton = event.target.closest('.btn-action');
  if (!actionButton) {
    return;
  }

  const taskId = Number(actionButton.dataset.id);
  const statusSelect = document.querySelector(`#status-${taskId}`);
  const selectedStatus = statusSelect.value;

  actionButton.disabled = true;
  actionButton.textContent = 'Kaydediliyor...';

  try {
    const updatedTask = await requestJson(
      `${API_URL}/${taskId}/status`,
      {
        method: 'PATCH',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({ status: selectedStatus })
      }
    );

    tasks = tasks.map(task => task.id === taskId ? updatedTask : task);
    updateUI();
    setConnectionState(true);
    showMessage(`“${updatedTask.title}” görevinin durumu güncellendi.`, 'success');
  } catch (error) {
    console.error('Durum güncellenemedi:', error);
    actionButton.disabled = false;
    actionButton.textContent = 'Durumu Kaydet';
    showMessage(error.message, 'error');
  }
}

async function requestJson(url, options = {}) {
  let response;

  try {
    response = await fetch(url, options);
  } catch {
    throw new Error(
      'Backend API’ye ulaşılamadı. TaskBoard.Web uygulamasının 5081 portunda çalıştığını kontrol edin.'
    );
  }

  const data = await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(getErrorMessage(data, response.status));
  }

  return data;
}

function getErrorMessage(data, statusCode) {
  if (data?.errors) {
    const validationMessages = Object.values(data.errors).flat();
    if (validationMessages.length > 0) {
      return validationMessages.join(' ');
    }
  }

  if (data?.message) {
    return data.message;
  }

  if (data?.title) {
    return data.title;
  }

  return `API isteği tamamlanamadı (${statusCode}).`;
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
          <div class="status-action">
            <label class="sr-only" for="status-${task.id}">
              ${escapeHtml(task.title)} durumunu seç
            </label>
            <select id="status-${task.id}" aria-label="${escapeHtml(task.title)} durumu">
              ${createStatusOptions(task.status)}
            </select>
            <button class="btn-action" type="button" data-id="${task.id}">
              Durumu Kaydet
            </button>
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
  connectionText.textContent = isConnected ? 'API bağlantısı aktif' : 'API bağlantısı kurulamadı';
}

function setSubmitLoading(isLoading) {
  submitButton.disabled = isLoading;
  submitButton.textContent = isLoading ? 'Gönderiliyor...' : 'API’ye Gönder';
}

function setRefreshLoading(isLoading) {
  refreshButton.disabled = isLoading;
  refreshButton.textContent = isLoading ? 'Yükleniyor...' : 'Yenile';
}

function showMessage(message, type = 'info') {
  appMessage.textContent = message;
  appMessage.className = `app-message message-${type}`;
  appMessage.hidden = false;
}

function hideMessage() {
  appMessage.hidden = true;
}

function escapeHtml(value) {
  const temporaryElement = document.createElement('div');
  temporaryElement.textContent = String(value);
  return temporaryElement.innerHTML;
}

loadTasks();
