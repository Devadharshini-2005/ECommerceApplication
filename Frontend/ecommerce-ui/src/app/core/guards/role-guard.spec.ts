import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot, provideRouter } from '@angular/router';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { AuthService } from '../services/auth';
import { roleGuard } from './role-guard';

describe('roleGuard', () => {
  let userRole: string | null;

  beforeEach(() => {
    userRole = null;
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: { getRole: vi.fn(() => userRole) } }
      ]
    });
  });

  function runGuard(requiredRole: string) {
    const route = Object.assign(
      new ActivatedRouteSnapshot(),
      { data: { role: requiredRole } }
    );

    return TestBed.runInInjectionContext(() =>
      roleGuard(route, {} as RouterStateSnapshot)
    );
  }

  it('allows users with the required role', () => {
    userRole = 'Admin';
    expect(runGuard('Admin')).toBe(true);
  });

  it('redirects users with a different or missing role to home', () => {
    userRole = 'Customer';
    const wrongRole = runGuard('Admin');
    expect(TestBed.inject(Router).serializeUrl(wrongRole as ReturnType<Router['createUrlTree']>))
      .toBe('/');

    userRole = null;
    const missingRole = runGuard('Customer');
    expect(TestBed.inject(Router).serializeUrl(missingRole as ReturnType<Router['createUrlTree']>))
      .toBe('/');
  });
});
