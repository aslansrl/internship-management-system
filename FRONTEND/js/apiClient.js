const API_BASE_URL = '/api';
const LOGIN_URL = '/Login';
const FRONTEND_URL = '/FRONTEND/';

export class ApiError extends Error {
  constructor(message, statusCode = 0, details = null, category = 'api') {
    super(message);
    this.name = 'ApiError';
    this.statusCode = statusCode;
    this.details = details;
    this.category = category;
    this.traceId = details?.traceId ?? null;
  }
}

async function request(path = '', options = {}) {
  const { headers = {}, ...fetchOptions } = options;
  let response;

  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      ...fetchOptions,
      credentials: 'include',
      headers: {
        'Content-Type': 'application/json',
        ...headers
      }
    });
  } catch (error) {
    if (error?.name === 'AbortError') {
      throw error;
    }

    throw new ApiError(
      'Backend API’ye ulaşılamadı. Staj Yönetim Sistemi uygulamasının 5500 portunda çalıştığını kontrol edin.',
      0,
      null,
      'network'
    );
  }

  if (response.status === 204) {
    return null;
  }

  const data = await response.json().catch(() => null);

  if (!response.ok) {
    throw new ApiError(
      getErrorMessage(data, response.status),
      response.status,
      data,
      getErrorCategory(response.status)
    );
  }

  return data;
}

function getErrorMessage(data, statusCode) {
  if (statusCode === 401) {
    return 'Oturum bulunamadı. Görev panelini kullanmak için giriş yapmalısınız.';
  }

  if (statusCode === 403) {
    return 'Bu işlem için Admin yetkisi gerekiyor.';
  }

  if (statusCode >= 500) {
    return 'Beklenmeyen bir sunucu hatası oluştu. Lütfen daha sonra tekrar deneyin.';
  }

  if (data?.errors) {
    const validationMessages = Object.values(data.errors).flat();

    if (validationMessages.length > 0) {
      return validationMessages.join(' ');
    }
  }

  if (data?.detail) {
    return data.detail;
  }

  if (data?.title) {
    return data.title;
  }

  if (data?.message) {
    return data.message;
  }

  return `API isteği tamamlanamadı (${statusCode}).`;
}

function getErrorCategory(statusCode) {
  if (statusCode === 400) {
    return 'backend-validation';
  }

  if (statusCode === 401 || statusCode === 403) {
    return 'authorization';
  }

  if (statusCode === 404) {
    return 'not-found';
  }

  if (statusCode === 409) {
    return 'conflict';
  }

  if (statusCode >= 500) {
    return 'server';
  }

  return 'api';
}

export function getTasks(query = {}, signal = undefined) {
  const searchParams = new URLSearchParams();

  Object.entries(query).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== '') {
      searchParams.set(key, String(value));
    }
  });

  const queryString = searchParams.toString();
  const path = queryString ? `/tasks?${queryString}` : '/tasks';

  return request(path, { signal });
}

export function createTask(task) {
  return request('/tasks', {
    method: 'POST',
    body: JSON.stringify(task)
  });
}

export function updateTask(taskId, task) {
  return request(`/tasks/${taskId}`, {
    method: 'PUT',
    body: JSON.stringify(task)
  });
}

export function updateTaskStatus(taskId, status, version) {
  return request(`/tasks/${taskId}/status`, {
    method: 'PATCH',
    body: JSON.stringify({ status, version })
  });
}

export function deleteTask(taskId) {
  return request(`/tasks/${taskId}`, {
    method: 'DELETE'
  });
}

export function getCurrentUser() {
  return request('/auth/me');
}

export function logout() {
  return request('/auth/logout', {
    method: 'POST'
  });
}

export function getLoginUrl(returnUrl = FRONTEND_URL) {
  return `${LOGIN_URL}?returnUrl=${encodeURIComponent(returnUrl)}`;
}
