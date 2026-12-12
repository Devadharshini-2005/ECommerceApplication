
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

import { AuthService } from './auth';
import { environment } from '../../../environments/environment';

function createMockLocalStorage() {
  const store = new Map<string, string>();

  return {
    getItem: (key: string) => store.get(key) ?? null,
    setItem: (key: string, value: string) => store.set(key, String(value)),
    removeItem: (key: string) => store.delete(key),
    clear: () => store.clear()
  };
}

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController | undefined;

  beforeEach(() => {
    vi.stubGlobal('localStorage', createMockLocalStorage());

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock?.verify();
    vi.unstubAllGlobals();
    httpMock = undefined;
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should return false when user is not logged in', () => {
    expect(service.isLoggedIn()).toBe(false);
    expect(service.getToken()).toBeNull();
    expect(service.getUser()).toBeNull();
    expect(service.getRole()).toBeNull();
  });

  it('should return true when token exists', () => {
    localStorage.setItem('ecommerce_token', 'test-jwt-token');

    expect(service.isLoggedIn()).toBe(true);
  });

  it('clears expired and malformed token sessions', () => {
    localStorage.setItem('ecommerce_token', 'expired-token');
    localStorage.setItem('ecommerce_user', JSON.stringify({
      userId: 1,
      fullName: 'Test Customer',
      email: 'customer@example.com',
      role: 'Customer'
    }));
    localStorage.setItem('ecommerce_token_expires_at', '2000-01-01T00:00:00Z');

    expect(service.isLoggedIn()).toBe(false);
    expect(service.getToken()).toBeNull();
    expect(localStorage.getItem('ecommerce_user')).toBeNull();

    localStorage.setItem('ecommerce_token', 'token-with-invalid-expiry');
    localStorage.setItem('ecommerce_token_expires_at', 'not-a-date');
    expect(service.isLoggedIn()).toBe(false);
    expect(service.getToken()).toBeNull();
  });

  it('clears a malformed stored user instead of throwing while reading the session', () => {
    localStorage.setItem('ecommerce_token', 'test-jwt-token');
    localStorage.setItem('ecommerce_user', '{invalid-json');

    expect(service.getUser()).toBeNull();
    expect(service.getToken()).toBeNull();
  });

  it('should store token and user details after login', () => {
    const loginData = {
      email: 'customer@example.com',
      password: 'Password@123'
    };

    const mockResponse = {
      token: 'test-jwt-token',
      expiresAt: '2026-12-08T17:00:00Z',
      userId: 1,
      fullName: 'Test Customer',
      email: 'customer@example.com',
      role: 'Customer'
    };

    service.login(loginData).subscribe();

    const request = httpMock!.expectOne(
      `${environment.apiBaseUrl}/Auth/login`
    );

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(loginData);

    request.flush(mockResponse);

    expect(service.getToken()).toBe('test-jwt-token');
    expect(service.getUser()?.fullName).toBe('Test Customer');
    expect(service.getRole()).toBe('Customer');
    expect(localStorage.getItem('ecommerce_token_expires_at'))
      .toBe(mockResponse.expiresAt);
  });

  it('should register with the auth endpoint and store the returned session', () => {
    const registration = {
      fullName: 'New Customer',
      email: 'new@example.com',
      password: 'Password@123'
    };
    service.register(registration).subscribe();

    const request = httpMock!.expectOne(
      `${environment.apiBaseUrl}/Auth/register`
    );
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(registration);
    request.flush({
      token: 'registration-token',
      expiresAt: '2027-12-08T17:00:00Z',
      userId: 2,
      fullName: 'New Customer',
      email: 'new@example.com',
      role: 'Customer'
    });

    expect(service.getToken()).toBe('registration-token');
    expect(service.getUser()?.email).toBe('new@example.com');
    expect(localStorage.getItem('ecommerce_token_expires_at'))
      .toBe('2027-12-08T17:00:00Z');
  });

  it('should propagate login HTTP errors without persisting a session', () => {
    let status: number | undefined;
    service.login({
      email: 'customer@example.com',
      password: 'Password@123'
    }).subscribe({ error: error => status = error.status });

    httpMock!.expectOne(`${environment.apiBaseUrl}/Auth/login`).flush(
      { message: 'Unauthorized' },
      { status: 401, statusText: 'Unauthorized' }
    );

    expect(status).toBe(401);
    expect(service.getToken()).toBeNull();
    expect(service.getUser()).toBeNull();
    expect(localStorage.getItem('ecommerce_token_expires_at')).toBeNull();
  });

  it('should clear session during logout', () => {
    localStorage.setItem('ecommerce_token', 'test-jwt-token');
    localStorage.setItem(
      'ecommerce_user',
      JSON.stringify({
        userId: 1,
        fullName: 'Test Customer',
        email: 'customer@example.com',
        role: 'Customer'
      })
    );

    service.logout();

    expect(service.getToken()).toBeNull();
    expect(service.getUser()).toBeNull();
    expect(service.isLoggedIn()).toBe(false);
  });
});
