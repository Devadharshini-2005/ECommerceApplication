import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { AuthService } from '../../../core/services/auth';
import { Login } from './login';

describe('Login', () => {
  let component: Login;
  let fixture: ComponentFixture<Login>;
  let auth: { login: ReturnType<typeof vi.fn> };
  let router: Router;

  beforeEach(async () => {
    auth = { login: vi.fn() };
    await TestBed.configureTestingModule({
      imports: [Login],
      providers: [
        { provide: AuthService, useValue: auth },
        provideRouter([])
      ]
    }).compileComponents();
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    fixture = TestBed.createComponent(Login);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('creates with empty credentials and does not submit incomplete input', () => {
    expect(component).toBeTruthy();
    expect(component.email).toBe('');
    component.onLogin();
    expect(component.errorMessage).toBe('Please enter email and password.');
    expect(auth.login).not.toHaveBeenCalled();
  });

  it('explains why the user was redirected after their session expired', () => {
    Object.defineProperty(router, 'url', {
      configurable: true,
      get: () => '/login?sessionExpired=true'
    });
    fixture.destroy();
    fixture = TestBed.createComponent(Login);
    component = fixture.componentInstance;
    fixture.detectChanges();

    expect(component.errorMessage)
      .toBe('Your session expired. Please sign in again.');
  });

  it('submits trimmed email and routes admins to the admin area', () => {
    auth.login.mockReturnValue(of({ role: 'Admin' }));
    component.email = ' admin@example.com ';
    component.password = 'secret';

    component.onLogin();

    expect(auth.login).toHaveBeenCalledWith({
      email: 'admin@example.com',
      password: 'secret'
    });
    expect(router.navigate).toHaveBeenCalledWith(['/admin']);
    expect(component.isLoading).toBe(false);
  });

  it('routes customers to the customer area and exposes API errors', () => {
    auth.login.mockReturnValueOnce(of({ role: 'Customer' }));
    component.email = 'customer@example.com';
    component.password = 'secret';
    component.onLogin();
    expect(router.navigate).toHaveBeenCalledWith(['/customer']);

    auth.login.mockReturnValueOnce(throwError(() => ({
      status: 401,
      error: { message: 'Account disabled' }
    })));
    component.onLogin();
    expect(component.errorMessage).toContain('credentials are invalid');
    expect(component.isLoading).toBe(false);
  });
});
