import {
  HttpErrorResponse,
  HttpRequest,
  HttpResponse
} from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';

import { AuthService } from '../services/auth';
import { authInterceptor } from './auth-interceptor';

describe('authInterceptor', () => {
  function configureAuth(
    token: string | null,
    isLoggedIn = token !== null
  ) {
    const authService = {
      getToken: vi.fn(() => token),
      isLoggedIn: vi.fn(() => isLoggedIn),
      logout: vi.fn()
    };

    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: authService }
      ]
    });

    return {
      authService,
      router: TestBed.inject(Router)
    };
  }

  it('adds a bearer token when one is stored', () => {
    configureAuth('jwt-token');
    const request = new HttpRequest('GET', '/api/products');
    let forwarded: HttpRequest<unknown> | undefined;

    TestBed.runInInjectionContext(() =>
      authInterceptor(request, req => {
        forwarded = req;
        return of(new HttpResponse({ body: null }));
      })
    );

    expect(forwarded?.headers.get('Authorization')).toBe('Bearer jwt-token');
    expect(request.headers.has('Authorization')).toBe(false);
  });

  it('forwards requests unchanged without a token', () => {
    configureAuth(null);
    const request = new HttpRequest('GET', '/api/products');
    let forwarded: HttpRequest<unknown> | undefined;

    TestBed.runInInjectionContext(() =>
      authInterceptor(request, req => {
        forwarded = req;
        return of(new HttpResponse({ body: null }));
      })
    );

    expect(forwarded).toBe(request);
    expect(forwarded?.headers.has('Authorization')).toBe(false);
  });

  it('does not send an existing token to login and registration endpoints', () => {
    configureAuth('jwt-token');
    const request = new HttpRequest('POST', '/api/Auth/login', {});
    let forwarded: HttpRequest<unknown> | undefined;

    TestBed.runInInjectionContext(() =>
      authInterceptor(request, req => {
        forwarded = req;
        return of(new HttpResponse({ body: null }));
      })
    );

    expect(forwarded?.headers.has('Authorization')).toBe(false);
  });

  it('does not send tokens to requests outside the configured API origin', () => {
    const { authService } = configureAuth('jwt-token');
    const request = new HttpRequest('GET', 'https://other.example/products');
    let forwarded: HttpRequest<unknown> | undefined;

    TestBed.runInInjectionContext(() =>
      authInterceptor(request, req => {
        forwarded = req;
        return of(new HttpResponse({ body: null }));
      })
    );

    expect(forwarded).toBe(request);
    expect(authService.isLoggedIn).not.toHaveBeenCalled();
  });

  it('clears expired sessions and redirects only to the login page', () => {
    const { authService, router } = configureAuth('expired-token', false);
    const navigate = vi.spyOn(router, 'navigateByUrl').mockResolvedValue(true);
    const request = new HttpRequest('GET', '/api/orders');

    TestBed.runInInjectionContext(() =>
      authInterceptor(request, req => of(new HttpResponse({ body: req })))
    );

    expect(authService.logout).toHaveBeenCalledOnce();
    expect(navigate).toHaveBeenCalledWith('/login?sessionExpired=true');
  });

  it('clears an invalid token after a protected request returns 401', () => {
    const { authService, router } = configureAuth('invalid-token');
    const navigate = vi.spyOn(router, 'navigateByUrl').mockResolvedValue(true);
    const request = new HttpRequest('GET', '/api/orders');
    let status: number | undefined;

    TestBed.runInInjectionContext(() =>
      authInterceptor(request, () =>
        throwError(() => new HttpErrorResponse({ status: 401 }))
      ).subscribe({ error: error => status = error.status })
    );

    expect(status).toBe(401);
    expect(authService.logout).toHaveBeenCalledOnce();
    expect(navigate).toHaveBeenCalledWith('/login?sessionExpired=true');
  });

  it('does not redirect a login response when credentials are rejected', () => {
    const { authService, router } = configureAuth('existing-token');
    const navigate = vi.spyOn(router, 'navigateByUrl').mockResolvedValue(true);
    const request = new HttpRequest('POST', '/api/Auth/login', {});
    let status: number | undefined;

    TestBed.runInInjectionContext(() =>
      authInterceptor(request, () =>
        throwError(() => new HttpErrorResponse({ status: 401 }))
      ).subscribe({ error: error => status = error.status })
    );

    expect(status).toBe(401);
    expect(authService.logout).not.toHaveBeenCalled();
    expect(navigate).not.toHaveBeenCalled();
  });
});
