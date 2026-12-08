import { HttpRequest, HttpResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';

import { authInterceptor } from './auth-interceptor';

describe('authInterceptor', () => {
  it('adds a bearer token when one is stored', () => {
    vi.stubGlobal('localStorage', {
      getItem: vi.fn(() => 'jwt-token')
    });
    TestBed.configureTestingModule({});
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
    vi.unstubAllGlobals();
  });

  it('forwards requests unchanged without a token', () => {
    vi.stubGlobal('localStorage', {
      getItem: vi.fn(() => null)
    });
    TestBed.configureTestingModule({});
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
    vi.unstubAllGlobals();
  });
});
