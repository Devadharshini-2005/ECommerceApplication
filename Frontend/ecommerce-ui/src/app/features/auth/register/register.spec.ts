import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { AuthService } from '../../../core/services/auth';
import { Register } from './register';

describe('Register', () => {
  let component: Register;
  let fixture: ComponentFixture<Register>;
  let auth: { register: ReturnType<typeof vi.fn> };
  let router: Router;

  beforeEach(async () => {
    auth = { register: vi.fn() };
    await TestBed.configureTestingModule({
      imports: [Register],
      providers: [
        { provide: AuthService, useValue: auth },
        provideRouter([])
      ]
    }).compileComponents();
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    fixture = TestBed.createComponent(Register);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('rejects empty fields and passwords shorter than eight characters', () => {
    component.onRegister();
    expect(component.errorMessage).toBe('Please fill in all fields.');
    expect(auth.register).not.toHaveBeenCalled();

    component.fullName = 'Customer';
    component.email = 'customer@example.com';
    component.password = 'short';
    component.confirmPassword = 'short';
    component.onRegister();
    expect(component.errorMessage)
      .toBe('Password must contain at least 8 characters.');
    expect(auth.register).not.toHaveBeenCalled();
  });

  it('rejects mismatched passwords', () => {
    component.fullName = 'Customer';
    component.email = 'customer@example.com';
    component.password = 'Password@123';
    component.confirmPassword = 'Password@124';

    component.onRegister();

    expect(component.errorMessage).toBe('Passwords do not match.');
    expect(auth.register).not.toHaveBeenCalled();
  });

  it('submits normalized registration data and navigates on success', () => {
    auth.register.mockReturnValue(of({}));
    component.fullName = ' Customer ';
    component.email = ' customer@example.com ';
    component.password = 'Password@123';
    component.confirmPassword = 'Password@123';

    component.onRegister();

    expect(auth.register).toHaveBeenCalledWith({
      fullName: 'Customer',
      email: 'customer@example.com',
      password: 'Password@123'
    });
    expect(router.navigate).toHaveBeenCalledWith(['/customer']);
    expect(component.isLoading).toBe(false);
  });

  it('displays the backend error on registration failure', () => {
    auth.register.mockReturnValue(throwError(() => ({
      status: 409,
      error: { message: 'Email is already registered' }
    })));
    component.fullName = 'Customer';
    component.email = 'customer@example.com';
    component.password = 'Password@123';
    component.confirmPassword = 'Password@123';

    component.onRegister();

    expect(component.errorMessage).toBe('Email is already registered');
    expect(component.isLoading).toBe(false);
  });
});
