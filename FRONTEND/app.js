const STORAGE_KEY = 'internshipReports';
const VALID_TYPES = ['Günlük', 'Haftalık', 'Proje'];
const VALID_STATUSES = ['Beklemede', 'Onaylandı', 'Reddedildi'];

let reports = [];

const form = document.querySelector('#report-form');
const tableBody = document.querySelector('#report-table-body');
const emptyState = document.querySelector('#empty-state');
const emptyStateTitle = document.querySelector('#empty-state-title');
const emptyStateMessage = document.querySelector('#empty-state-message');
const tableWrapper = document.querySelector('#table-wrapper');
const titleInput = document.querySelector('#title');
const typeSelect = document.querySelector('#report-type');

const kpiTotal = document.querySelector('#kpi-total');
const kpiPending = document.querySelector('#kpi-pending');
const kpiApproved = document.querySelector('#kpi-approved');
const filterStatus = document.querySelector('#filter-status');
const filterType = document.querySelector('#filter-type');

const importSampleButton = document.querySelector('#import-sample');
const clearStorageButton = document.querySelector('#clear-storage');
const appMessage = document.querySelector('#app-message');

form.addEventListener('submit', function (event) {
  event.preventDefault();

  const titleValue = titleInput.value.trim();
  const typeValue = typeSelect.value;

  if (!titleValue) return;

  const newReport = {
    id: createId(),
    title: titleValue,
    type: typeValue,
    status: 'Beklemede',
    date: new Date().toLocaleDateString('tr-TR')
  };

  reports.unshift(newReport);
  const isSaved = saveReports();
  form.reset();
  titleInput.focus();

  updateUI();
  if (isSaved) {
    showMessage('Rapor kaydedildi ve tarayıcı hafızasına eklendi.', 'success');
  }
});

filterStatus.addEventListener('change', applyFilters);
filterType.addEventListener('change', applyFilters);

tableBody.addEventListener('click', function (event) {
  const actionButton = event.target.closest('.btn-action');
  if (!actionButton) return;

  const reportId = actionButton.dataset.id;
  const report = reports.find(item => String(item.id) === reportId);

  if (report) {
    report.status = 'Onaylandı';
    const isSaved = saveReports();
    updateUI();
    if (isSaved) {
      showMessage('Rapor durumu güncellendi.', 'success');
    }
  }
});

importSampleButton.addEventListener('click', importSampleReports);

clearStorageButton.addEventListener('click', function () {
  if (reports.length === 0) {
    showMessage('Temizlenecek kayıt bulunmuyor.', 'info');
    return;
  }

  const shouldClear = window.confirm('Tüm rapor kayıtlarını silmek istediğinize emin misiniz?');
  if (!shouldClear) return;

  try {
    localStorage.removeItem(STORAGE_KEY);
    reports = [];
    filterStatus.value = 'all';
    filterType.value = 'all';
    updateUI();
    showMessage('Tüm rapor kayıtları tarayıcı hafızasından silindi.', 'success');
  } catch (error) {
    console.error('Raporlar temizlenemedi:', error);
    showMessage('Rapor kayıtları tarayıcı hafızasından silinemedi.', 'error');
  }
});

function createId() {
  if (window.crypto && typeof window.crypto.randomUUID === 'function') {
    return window.crypto.randomUUID();
  }

  return `${Date.now()}-${Math.random().toString(16).slice(2)}`;
}

function isValidReport(report) {
  return Boolean(
    report &&
    (typeof report.id === 'string' || typeof report.id === 'number') &&
    typeof report.title === 'string' &&
    VALID_TYPES.includes(report.type) &&
    VALID_STATUSES.includes(report.status)
  );
}

function loadReports() {
  try {
    const rawReports = localStorage.getItem(STORAGE_KEY);
    if (!rawReports) return [];

    const parsedReports = JSON.parse(rawReports);

    if (!Array.isArray(parsedReports) || !parsedReports.every(isValidReport)) {
      throw new Error('Kayıtlı veri beklenen rapor formatında değil.');
    }

    return parsedReports;
  } catch (error) {
    console.error('localStorage verisi okunamadı:', error);
    try {
      localStorage.removeItem(STORAGE_KEY);
    } catch (storageError) {
      console.error('Bozuk localStorage verisi temizlenemedi:', storageError);
    }
    showMessage('Kayıtlı veriler bozuk olduğu için güvenli biçimde sıfırlandı.', 'error');
    return [];
  }
}

function saveReports() {
  try {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(reports));
    return true;
  } catch (error) {
    console.error('Raporlar kaydedilemedi:', error);
    showMessage('Raporlar tarayıcı hafızasına kaydedilemedi.', 'error');
    return false;
  }
}

async function loadSampleReports() {
  const response = await fetch('./data/tasks.json');

  if (!response.ok) {
    throw new Error(`Örnek raporlar yüklenemedi (${response.status}).`);
  }

  const sampleReports = await response.json();

  if (!Array.isArray(sampleReports) || !sampleReports.every(isValidReport)) {
    throw new Error('Örnek JSON verisi beklenen formatta değil.');
  }

  return sampleReports;
}

async function importSampleReports() {
  setImportLoading(true);
  showMessage('Örnek raporlar yükleniyor...', 'info');

  try {
    const sampleReports = await loadSampleReports();
    const existingIds = new Set(reports.map(report => String(report.id)));
    const newReports = sampleReports.filter(report => !existingIds.has(String(report.id)));

    if (newReports.length === 0) {
      showMessage('Örnek raporlar daha önce içeri aktarılmış.', 'info');
      return;
    }

    reports = [...reports, ...newReports];
    const isSaved = saveReports();
    updateUI();
    if (isSaved) {
      showMessage(`${newReports.length} örnek rapor başarıyla içeri aktarıldı.`, 'success');
    }
  } catch (error) {
    console.error('Fetch hatası:', error);
    const serverHint = window.location.protocol === 'file:'
      ? ' Projeyi Live Server veya yerel bir HTTP sunucusu ile açın.'
      : '';
    showMessage(`Örnek raporlar alınamadı.${serverHint}`, 'error');
  } finally {
    setImportLoading(false);
  }
}

function renderReports(items) {
  if (items.length === 0) {
    const hasReports = reports.length > 0;
    emptyStateTitle.textContent = hasReports ? 'Filtreye uygun rapor yok' : 'Henüz rapor yok';
    emptyStateMessage.textContent = hasReports
      ? 'Farklı bir durum veya rapor türü seçerek tekrar deneyin.'
      : 'İlk staj raporunuzu sol taraftaki formdan ekleyerek süreci başlatın.';
    emptyState.hidden = false;
    tableWrapper.hidden = true;
    tableBody.innerHTML = '';
    return;
  }

  emptyState.hidden = true;
  tableWrapper.hidden = false;

  tableBody.innerHTML = items.map(report => {
    let badgeClass = 'badge-warning';
    if (report.status === 'Onaylandı') badgeClass = 'badge-success';
    if (report.status === 'Reddedildi') badgeClass = 'badge-danger';

    return `
      <tr>
        <td>${escapeHtml(report.title)}</td>
        <td>${escapeHtml(report.type)}</td>
        <td><span class="badge ${badgeClass}">${escapeHtml(report.status)}</span></td>
        <td>
          <button class="btn-action" data-id="${escapeHtml(String(report.id))}" ${report.status === 'Onaylandı' ? 'disabled' : ''}>
            ${report.status === 'Onaylandı' ? 'Onaylandı' : 'Onayla (Test)'}
          </button>
        </td>
      </tr>
    `;
  }).join('');
}

function calculateKPIs() {
  kpiTotal.textContent = reports.length;
  kpiPending.textContent = reports.filter(report => report.status === 'Beklemede').length;
  kpiApproved.textContent = reports.filter(report => report.status === 'Onaylandı').length;
}

function applyFilters() {
  let filteredReports = reports;
  const statusValue = filterStatus.value;
  const typeValue = filterType.value;

  if (statusValue !== 'all') {
    filteredReports = filteredReports.filter(report => report.status === statusValue);
  }

  if (typeValue !== 'all') {
    filteredReports = filteredReports.filter(report => report.type === typeValue);
  }

  renderReports(filteredReports);
}

function updateUI() {
  applyFilters();
  calculateKPIs();
}

function showMessage(message, type = 'info') {
  appMessage.textContent = message;
  appMessage.className = `app-message message-${type}`;
  appMessage.hidden = false;
}

function setImportLoading(isLoading) {
  importSampleButton.disabled = isLoading;
  importSampleButton.textContent = isLoading
    ? 'Yükleniyor...'
    : 'Örnek Raporları İçe Aktar';
}

function escapeHtml(value) {
  const temporaryElement = document.createElement('div');
  temporaryElement.textContent = value;
  return temporaryElement.innerHTML;
}

reports = loadReports();
updateUI();
