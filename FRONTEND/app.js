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

const DEFAULT_QUERY = Object.freeze({
  search: '',
  status: '',
  priority: '',
  dueDate: '',
  page: 1,
  pageSize: 10,
  sortOrder: 'desc'
});

let tasks = [];
let currentUser = null;
let activeRequestController = null;
let searchDebounceTimer = null;
let hasLoadedTasks = false;
let activeEditSnapshot = null;
let queryState = { ...DEFAULT_QUERY };
let pageState = createEmptyPageState();

const form = document.querySelector('#task-form');
const titleInput = document.querySelector('#title');
const prioritySelect = document.querySelector('#priority');
const descriptionInput = document.querySelector('#description');
const dueDateInput = document.querySelector('#due-date');
const submitButton = document.querySelector('#submit-button');
const formMessage = document.querySelector('#form-message');
const refreshButton = document.querySelector('#refresh-button');

const tableBody = document.querySelector('#task-table-body');
const tableWrapper = document.querySelector('#table-wrapper');
const emptyState = document.querySelector('#empty-state');
const emptyStateTitle = document.querySelector('#empty-state-title');
const emptyStateMessage = document.querySelector('#empty-state-message');
const appMessage = document.querySelector('#app-message');

const searchInput = document.querySelector('#search-input');
const filterStatus = document.querySelector('#filter-status');
const filterPriority = document.querySelector('#filter-priority');
const filterDueDate = document.querySelector('#filter-due-date');
const sortOrderSelect = document.querySelector('#sort-order');
const pageSizeSelect = document.querySelector('#page-size');
const resetFiltersButton = document.querySelector('#reset-filters-button');
const pagination = document.querySelector('#pagination');
const paginationSummary = document.querySelector('#pagination-summary');
const previousPageButton = document.querySelector('#previous-page-button');
const nextPageButton = document.querySelector('#next-page-button');

const kpiTotal = document.querySelector('#kpi-total');
const kpiOpen = document.querySelector('#kpi-open');
const kpiProgress = document.querySelector('#kpi-progress');
const kpiCompleted = document.querySelector('#kpi-completed');
const kpiOverdue = document.querySelector('#kpi-overdue');
const connectionStatus = document.querySelector('#connection-status');
const connectionText = document.querySelector('#connection-text');
const userPanel = document.querySelector('#user-panel');
const currentUsername = document.querySelector('#current-username');
const currentUserRole = document.querySelector('#current-user-role');
const logoutButton = document.querySelector('#logout-button');
const editDialog = document.querySelector('#edit-task-dialog');
const editForm = document.querySelector('#edit-task-form');
const editTaskIdInput = document.querySelector('#edit-task-id');
const editTaskVersionInput = document.querySelector('#edit-task-version');
const editTitleInput = document.querySelector('#edit-title');
const editPrioritySelect = document.querySelector('#edit-priority');
const editDescriptionInput = document.querySelector('#edit-description');
const editDueDateInput = document.querySelector('#edit-due-date');
const editFormMessage = document.querySelector('#edit-form-message');
const editSubmitButton = document.querySelector('#edit-submit-button');
const editDialogCloseButton = document.querySelector('#edit-dialog-close-button');
const editDialogCancelButton = document.querySelector('#edit-dialog-cancel-button');

form.addEventListener('submit', handleCreateTask);
refreshButton.addEventListener('click', () => loadTasks({
  successMessage: 'Görev listesi API’den yenilendi.'
}));
searchInput.addEventListener('input', handleSearchInput);
filterStatus.addEventListener('change', handleFilterChange);
filterPriority.addEventListener('change', handleFilterChange);
filterDueDate.addEventListener('change', handleFilterChange);
sortOrderSelect.addEventListener('change', handleFilterChange);
pageSizeSelect.addEventListener('change', handlePageSizeChange);
resetFiltersButton.addEventListener('click', resetFilters);
previousPageButton.addEventListener('click', () => changePage(-1));
nextPageButton.addEventListener('click', () => changePage(1));
tableBody.addEventListener('click', handleTaskAction);
logoutButton.addEventListener('click', handleLogout);
editForm.addEventListener('submit', handleEditTask);
editDialogCloseButton.addEventListener('click', requestCloseEditDialog);
editDialogCancelButton.addEventListener('click', requestCloseEditDialog);
editDialog.addEventListener('cancel', handleEditDialogCancel);
editDialog.addEventListener('click', handleEditDialogBackdropClick);
window.addEventListener('beforeunload', handleBeforeUnload);

dueDateInput.min = getTodayIsoDate();
editDueDateInput.min = getTodayIsoDate();

async function initializeApp() {
  restoreQueryStateFromUrl();
  reflectQueryStateToControls();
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
    pageState = createEmptyPageState();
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
  activeRequestController?.abort();
  const requestController = new AbortController();
  activeRequestController = requestController;
  setRefreshLoading(true);

  if (showLoading) {
    showAppMessage('Görevler API’den yükleniyor...', 'info');
  }

  try {
    const response = await getTasks(queryState, requestController.signal);
    validatePageResponse(response);

    tasks = response.items;
    pageState = response;
    hasLoadedTasks = true;
    queryState.page = response.page;
    updateUI();
    syncBrowserQuery();
    setConnectionState(true);

    if (successMessage) {
      showAppMessage(
        `${successMessage} Filtreye uyan ${response.totalCount} kayıt var.`,
        'success'
      );
    } else {
      hideAppMessage();
    }

    return true;
  } catch (error) {
    if (error?.name === 'AbortError') {
      return false;
    }

    logClientError('Görevler yüklenemedi', error);
    tasks = [];
    pageState = createEmptyPageState();
    hasLoadedTasks = false;
    updateUI();
    setConnectionState(false);
    showAppMessage(error.message, 'error', getErrorSource(error));
    return false;
  } finally {
    if (activeRequestController === requestController) {
      activeRequestController = null;
      setRefreshLoading(false);
    }
  }
}

function validatePageResponse(response) {
  if (!response || !Array.isArray(response.items) || !response.summary) {
    throw new Error('API beklenen sayfalı görev yanıtını döndürmedi.');
  }
}

async function handleCreateTask(event) {
  event.preventDefault();
  hideFormMessage();

  const payload = {
    title: titleInput.value.trim(),
    priority: prioritySelect.value,
    description: descriptionInput.value.trim(),
    dueDate: toApiDate(dueDateInput.value)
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
    queryState.page = 1;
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
  const task = tasks.find(item => item.id === taskId);
  const statusSelect = document.querySelector(`#status-${taskId}`);

  if (!task) {
    showAppMessage('Durumu güncellenecek görev bulunamadı.', 'error');
    return;
  }

  if (statusSelect.value === task.status) {
    showAppMessage('Görev durumunda değişiklik yapılmadı.', 'info');
    return;
  }

  setActionLoading(actionButton, true, 'Kaydediliyor...');

  try {
    const updatedTask = await updateTaskStatusRequest(
      taskId,
      statusSelect.value,
      task.version
    );
    setConnectionState(true);
    await loadTasks({
      successMessage: `“${updatedTask.title}” görevinin durumu güncellendi.`,
      showLoading: false
    });
  } catch (error) {
    logClientError('Durum güncellenemedi', error);

    if (error.statusCode === 409) {
      await loadTasks({ showLoading: false });
    }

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
    const updatedTask = await updateTaskStatusRequest(
      taskId,
      'Tamamlandı',
      task.version
    );
    setConnectionState(true);
    await loadTasks({
      successMessage: `“${updatedTask.title}” görevi tamamlandı.`,
      showLoading: false
    });
  } catch (error) {
    logClientError('Görev tamamlanamadı', error);

    if (error.statusCode === 409) {
      await loadTasks({ showLoading: false });
    }

    showAppMessage(error.message, 'error', getErrorSource(error));
  } finally {
    setActionLoading(actionButton, false);
  }
}

function editTask(actionButton) {
  const taskId = Number(actionButton.dataset.id);
  const task = tasks.find(item => item.id === taskId);

  if (!task) {
    showAppMessage('Güncellenecek görev bulunamadı.', 'error');
    return;
  }

  editTaskIdInput.value = String(task.id);
  editTaskVersionInput.value = String(task.version);
  editTitleInput.value = task.title;
  editPrioritySelect.value = task.priority;
  editDescriptionInput.value = task.description ?? '';
  editDueDateInput.value = task.dueDate?.slice(0, 10) ?? '';
  hideEditFormMessage();
  activeEditSnapshot = serializeEditPayload(getEditPayload());
  editDialog.showModal();
  editTitleInput.focus();
}

async function handleEditTask(event) {
  event.preventDefault();
  hideEditFormMessage();

  const taskId = Number(editTaskIdInput.value);
  const payload = getEditPayload();
  const validationError = validateTaskForm(payload, {
    title: editTitleInput,
    priority: editPrioritySelect,
    description: editDescriptionInput,
    dueDate: editDueDateInput
  });

  if (validationError) {
    showEditFormMessage(validationError.message, 'error', 'Frontend doğrulaması');
    validationError.field.focus();
    return;
  }

  if (serializeEditPayload(payload) === activeEditSnapshot) {
    showEditFormMessage('Kaydedilecek bir değişiklik yapılmadı.', 'info');
    return;
  }

  setEditSubmitLoading(true);

  try {
    const updatedTask = await updateTaskRequest(taskId, {
      ...payload,
      version: Number(editTaskVersionInput.value)
    });

    activeEditSnapshot = null;
    editDialog.close();
    setConnectionState(true);
    await loadTasks({
      successMessage: `“${updatedTask.title}” görevi güncellendi.`,
      showLoading: false
    });
  } catch (error) {
    logClientError('Görev güncellenemedi', error);

    if (error.statusCode === 409) {
      activeEditSnapshot = null;
      editDialog.close();
      await loadTasks({ showLoading: false });
      showAppMessage(error.message, 'error', getErrorSource(error));
    } else {
      showEditFormMessage(error.message, 'error', getErrorSource(error));
    }
  } finally {
    setEditSubmitLoading(false);
  }
}

function getEditPayload() {
  return {
    title: editTitleInput.value.trim(),
    priority: editPrioritySelect.value,
    description: editDescriptionInput.value.trim(),
    dueDate: toApiDate(editDueDateInput.value)
  };
}

function serializeEditPayload(payload) {
  return JSON.stringify(payload);
}

function isEditFormDirty() {
  return editDialog.open &&
    activeEditSnapshot !== null &&
    serializeEditPayload(getEditPayload()) !== activeEditSnapshot;
}

function requestCloseEditDialog() {
  if (isEditFormDirty() && !window.confirm('Kaydedilmemiş değişiklikler silinsin mi?')) {
    return;
  }

  activeEditSnapshot = null;
  editDialog.close();
}

function handleEditDialogCancel(event) {
  event.preventDefault();
  requestCloseEditDialog();
}

function handleEditDialogBackdropClick(event) {
  if (event.target === editDialog) {
    requestCloseEditDialog();
  }
}

function handleBeforeUnload(event) {
  if (!isEditFormDirty()) {
    return;
  }

  event.preventDefault();
  event.returnValue = '';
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

function handleSearchInput() {
  window.clearTimeout(searchDebounceTimer);
  searchDebounceTimer = window.setTimeout(() => {
    queryState.search = searchInput.value.trim();
    queryState.page = 1;
    loadTasks();
  }, 300);
}

function handleFilterChange() {
  queryState.status = filterStatus.value;
  queryState.priority = filterPriority.value;
  queryState.dueDate = filterDueDate.value;
  queryState.sortOrder = sortOrderSelect.value;
  queryState.page = 1;
  loadTasks();
}

function handlePageSizeChange() {
  queryState.pageSize = Number(pageSizeSelect.value);
  queryState.page = 1;
  loadTasks();
}

function resetFilters() {
  window.clearTimeout(searchDebounceTimer);
  queryState = { ...DEFAULT_QUERY };
  reflectQueryStateToControls();
  loadTasks({ successMessage: 'Filtreler temizlendi.' });
}

function changePage(direction) {
  const nextPage = queryState.page + direction;

  if (nextPage < 1 || nextPage > pageState.totalPages) {
    return;
  }

  queryState.page = nextPage;
  loadTasks();
}

function renderTasks(items) {
  if (!hasLoadedTasks) {
    emptyState.hidden = true;
    tableWrapper.hidden = true;
    tableBody.innerHTML = '';
    return;
  }

  if (items.length === 0) {
    const hasAnyTask = pageState.summary.total > 0;
    const hasActiveFilters = Boolean(
      queryState.search || queryState.status || queryState.priority || queryState.dueDate
    );
    emptyStateTitle.textContent = hasAnyTask && hasActiveFilters
      ? 'Aramana uygun görev bulunamadı'
      : 'Henüz görev yok';
    emptyStateMessage.textContent = hasAnyTask && hasActiveFilters
      ? 'Arama metnini veya filtreleri değiştirerek tekrar deneyin.'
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
    const dueDateState = getDueDateState(task);

    return `
      <tr>
        <td>
          <strong class="task-title">${escapeHtml(task.title)}</strong>
          <span class="task-description">${escapeHtml(task.description || 'Açıklama girilmedi.')}</span>
        </td>
        <td><span class="badge ${priorityClass}">${escapeHtml(task.priority)}</span></td>
        <td><span class="badge ${statusClass}">${escapeHtml(task.status)}</span></td>
        <td>
          <span class="due-date ${dueDateState.className}">${formatDateOnly(task.dueDate)}</span>
          <small class="due-date-state">${dueDateState.label}</small>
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

function updateKPIs() {
  kpiTotal.textContent = pageState.summary.total;
  kpiOpen.textContent = pageState.summary.open;
  kpiProgress.textContent = pageState.summary.inProgress;
  kpiCompleted.textContent = pageState.summary.completed;
  kpiOverdue.textContent = pageState.summary.overdue;
}

function updatePagination() {
  if (!hasLoadedTasks) {
    pagination.hidden = true;
    return;
  }

  const displayedPage = pageState.totalPages === 0 ? 0 : pageState.page;
  paginationSummary.textContent =
    `Sayfa ${displayedPage} / ${pageState.totalPages} · Toplam ${pageState.totalCount} kayıt`;
  previousPageButton.disabled = pageState.page <= 1 || pageState.totalPages === 0;
  nextPageButton.disabled =
    pageState.totalPages === 0 || pageState.page >= pageState.totalPages;
  pagination.hidden = false;
}

function updateUI() {
  updateKPIs();
  renderTasks(tasks);
  updatePagination();
}

function createEmptyPageState() {
  return {
    items: [],
    page: 1,
    pageSize: DEFAULT_QUERY.pageSize,
    totalCount: 0,
    totalPages: 0,
    summary: {
      total: 0,
      open: 0,
      inProgress: 0,
      completed: 0,
      overdue: 0
    }
  };
}

function restoreQueryStateFromUrl() {
  const params = new URLSearchParams(window.location.search);
  const pageSize = Number(params.get('pageSize'));
  const page = Number(params.get('page'));
  const sortOrder = params.get('sortOrder');

  queryState = {
    search: (params.get('search') ?? '').slice(0, 80),
    status: ['Açık', 'Devam Ediyor', 'Tamamlandı'].includes(params.get('status'))
      ? params.get('status')
      : '',
    priority: ['Düşük', 'Orta', 'Yüksek'].includes(params.get('priority'))
      ? params.get('priority')
      : '',
    dueDate: ['overdue', 'today', 'upcoming', 'none'].includes(params.get('dueDate'))
      ? params.get('dueDate')
      : '',
    page: Number.isInteger(page) && page > 0 ? page : 1,
    pageSize: [5, 10, 20].includes(pageSize) ? pageSize : 10,
    sortOrder: ['asc', 'desc'].includes(sortOrder) ? sortOrder : 'desc'
  };
}

function reflectQueryStateToControls() {
  searchInput.value = queryState.search;
  filterStatus.value = queryState.status;
  filterPriority.value = queryState.priority;
  filterDueDate.value = queryState.dueDate;
  sortOrderSelect.value = queryState.sortOrder;
  pageSizeSelect.value = String(queryState.pageSize);
}

function syncBrowserQuery() {
  const params = new URLSearchParams();

  Object.entries(queryState).forEach(([key, value]) => {
    if (value !== '' && value !== null && value !== undefined) {
      params.set(key, String(value));
    }
  });

  window.history.replaceState(null, '', `${window.location.pathname}?${params}`);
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

function formatDateOnly(value) {
  if (!value) {
    return '—';
  }

  const isoDate = String(value).slice(0, 10);
  const date = new Date(`${isoDate}T00:00:00`);

  return Number.isNaN(date.getTime())
    ? '—'
    : new Intl.DateTimeFormat('tr-TR').format(date);
}

function getDueDateState(task) {
  if (!task.dueDate) {
    return { label: 'Tarih yok', className: 'due-date-none' };
  }

  if (task.status === 'Tamamlandı') {
    return { label: 'Tamamlandı', className: 'due-date-completed' };
  }

  const dueDate = String(task.dueDate).slice(0, 10);
  const today = getTodayIsoDate();

  if (dueDate < today) {
    return { label: 'Gecikti', className: 'due-date-overdue' };
  }

  if (dueDate === today) {
    return { label: 'Bugün', className: 'due-date-today' };
  }

  return { label: 'Yaklaşıyor', className: 'due-date-upcoming' };
}

function getTodayIsoDate() {
  const now = new Date();
  const localDate = new Date(now.getTime() - now.getTimezoneOffset() * 60000);
  return localDate.toISOString().slice(0, 10);
}

function isValidDateInput(value) {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value)) {
    return false;
  }

  const date = new Date(`${value}T00:00:00`);
  const [year, month, day] = value.split('-').map(Number);

  return !Number.isNaN(date.getTime()) &&
    date.getFullYear() === year &&
    date.getMonth() + 1 === month &&
    date.getDate() === day &&
    year >= 2020 &&
    year <= 2100;
}

function toApiDate(value) {
  return value ? `${value}T00:00:00` : null;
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

function setEditSubmitLoading(isLoading) {
  editSubmitButton.disabled = isLoading;
  editDialogCancelButton.disabled = isLoading;
  editDialogCloseButton.disabled = isLoading;
  editSubmitButton.textContent = isLoading
    ? 'Kaydediliyor...'
    : 'Değişiklikleri Kaydet';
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

  [
    refreshButton,
    searchInput,
    filterStatus,
    filterPriority,
    filterDueDate,
    sortOrderSelect,
    pageSizeSelect,
    resetFiltersButton,
    previousPageButton,
    nextPageButton
  ].forEach(element => {
    element.disabled = isDisabled;
  });
}

function validateTaskForm(payload, fields = {
  title: titleInput,
  priority: prioritySelect,
  description: descriptionInput,
  dueDate: dueDateInput
}) {
  if (!payload.title) {
    return {
      message: 'Görev başlığı boş bırakılamaz.',
      field: fields.title
    };
  }

  if (payload.title.length > 80) {
    return {
      message: 'Görev başlığı en fazla 80 karakter olabilir.',
      field: fields.title
    };
  }

  if (!['Düşük', 'Orta', 'Yüksek'].includes(payload.priority)) {
    return {
      message: 'Düşük, Orta veya Yüksek önceliklerinden birini seçin.',
      field: fields.priority
    };
  }

  if (payload.description.length > 500) {
    return {
      message: 'Açıklama en fazla 500 karakter olabilir.',
      field: fields.description
    };
  }

  if (payload.dueDate && !isValidDateInput(payload.dueDate.slice(0, 10))) {
    return {
      message: 'Son tarih 2020 ile 2100 arasında geçerli bir tarih olmalıdır.',
      field: fields.dueDate
    };
  }

  return null;
}

function getErrorSource(error) {
  const sources = {
    'backend-validation': 'Backend doğrulaması',
    authorization: 'Yetkilendirme',
    'not-found': 'API yanıtı',
    conflict: 'Eşzamanlı güncelleme',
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

function showEditFormMessage(message, type = 'info', source = '') {
  setMessage(editFormMessage, message, type, source);
}

function hideEditFormMessage() {
  editFormMessage.hidden = true;
}

function escapeHtml(value) {
  const temporaryElement = document.createElement('div');
  temporaryElement.textContent = String(value);
  return temporaryElement.innerHTML;
}

initializeApp();
