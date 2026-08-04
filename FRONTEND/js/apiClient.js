const API_BASE_URL = 'http://localhost:5081/api/tasks';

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
  return request();
}

export function createTask(task) {
  return request('', {
    method: 'POST',
    body: JSON.stringify(task)
  });
}

export function updateTask(taskId, task) {
  return request(`/${taskId}`, {
    method: 'PUT',
    body: JSON.stringify(task)
  });
}

export function updateTaskStatus(taskId, status) {
  return request(`/${taskId}/status`, {
    method: 'PATCH',
    body: JSON.stringify({ status })
  });
}

export function deleteTask(taskId) {
  return request(`/${taskId}`, {
    method: 'DELETE'
  });
}
