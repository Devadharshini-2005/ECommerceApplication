import { HttpErrorResponse } from '@angular/common/http';

type ErrorRecord = Record<string, unknown>;

function isRecord(value: unknown): value is ErrorRecord {
  return typeof value === 'object' && value !== null;
}

function getResponseBody(error: unknown): unknown {
  if (error instanceof HttpErrorResponse) {
    return error.error;
  }

  return isRecord(error) ? error['error'] : undefined;
}

function getApiMessage(body: unknown): string | null {
  if (!isRecord(body)) {
    return null;
  }

  const message = body['message'];
  return typeof message === 'string' && message.trim()
    ? message.trim()
    : null;
}

function getValidationMessage(body: unknown): string | null {
  if (!isRecord(body) || !isRecord(body['errors'])) {
    return null;
  }

  const messages = Object.entries(body['errors']).flatMap(([field, value]) => {
    const fieldName = field
      .replace(/([a-z])([A-Z])/g, '$1 $2')
      .toLowerCase();
    const details = Array.isArray(value) ? value : [value];

    return details
      .filter((detail): detail is string =>
        typeof detail === 'string' && detail.trim().length > 0
      )
      .map(detail => `${fieldName}: ${detail.trim()}`);
  });

  return messages.length > 0 ? messages.join(' ') : null;
}

export function getHttpErrorMessage(
  error: unknown,
  fallback: string
): string {
  const status = error instanceof HttpErrorResponse
    ? error.status
    : isRecord(error) && typeof error['status'] === 'number'
      ? error['status']
      : undefined;
  const body = getResponseBody(error);

  switch (status) {
    case 0:
      return 'Unable to reach the service. Check your connection and try again.';
    case 400:
      return getApiMessage(body)
        ?? getValidationMessage(body)
        ?? 'Please check the information you entered and try again.';
    case 401:
      return 'Your credentials are invalid or your session has expired. Please sign in again.';
    case 403:
      return 'You do not have permission to perform this action.';
    case 404:
      return 'The requested information could not be found.';
    case 409:
      return getApiMessage(body)
        ?? 'This request conflicts with existing information.';
    default:
      return status !== undefined && status >= 500
        ? 'The service encountered a problem. Please try again later.'
        : fallback;
  }
}
