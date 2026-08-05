const API_BASE_URL = 'http://localhost:5081/api';
const LOGIN_URL = 'http://localhost:5081/Login';
const FRONTEND_URL = 'http://localhost:5500/FRONTEND/';

export class ApiError extends Error {
  constructor(message, statusCode = 0, details = null) {
    super(message);
    this.name = 'ApiError';
    this.statusCode = statusCode;
    this.details = details;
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
    throw new ApiError(
      'Backend API’ye ulaşılamadı. TaskBoard.Web uygulamasının 5081 portunda çalıştığını kontrol edin.',
      0,
      error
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
      data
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

export function getTasks() {
  return request('/tasks');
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

export function updateTaskStatus(taskId, status) {
  return request(`/tasks/${taskId}/status`, {
    method: 'PATCH',
    body: JSON.stringify({ status })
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
