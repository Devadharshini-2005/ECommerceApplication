import { HttpErrorResponse } from '@angular/common/http';
import { describe, expect, it } from 'vitest';

import { getHttpErrorMessage } from './http-error-message';

describe('getHttpErrorMessage', () => {
  it('uses safe, useful messages for network and common HTTP failures', () => {
    expect(getHttpErrorMessage(
      new HttpErrorResponse({ status: 0 }),
      'Request failed.'
    )).toContain('Check your connection');
    expect(getHttpErrorMessage(
      new HttpErrorResponse({ status: 401 }),
      'Request failed.'
    )).toContain('session has expired');
    expect(getHttpErrorMessage(
      new HttpErrorResponse({ status: 403 }),
      'Request failed.'
    )).toContain('permission');
    expect(getHttpErrorMessage(
      new HttpErrorResponse({ status: 404 }),
      'Request failed.'
    )).toContain('could not be found');
  });

  it('shows API validation and conflict messages but never server exception details', () => {
    expect(getHttpErrorMessage({
      status: 400,
      error: { errors: { emailAddress: ['Enter a valid email.'] } }
    }, 'Request failed.')).toBe('email address: Enter a valid email.');

    expect(getHttpErrorMessage({
      status: 409,
      error: { message: 'Email is already registered.' }
    }, 'Request failed.')).toBe('Email is already registered.');

    expect(getHttpErrorMessage({
      status: 500,
      error: { message: 'SQL connection string and stack trace' }
    }, 'Request failed.')).toBe(
      'The service encountered a problem. Please try again later.'
    );
  });
});
