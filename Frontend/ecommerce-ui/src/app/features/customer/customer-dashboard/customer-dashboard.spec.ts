import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { AuthService } from '../../../core/services/auth';
import { CustomerDashboard } from './customer-dashboard';

describe('CustomerDashboard', () => {
  let component: CustomerDashboard;
  let fixture: ComponentFixture<CustomerDashboard>;
  let auth: { getUser: ReturnType<typeof vi.fn>; logout: ReturnType<typeof vi.fn> };
  let router: Router;

  beforeEach(async () => {
    auth = {
      getUser: vi.fn(() => ({
        userId: 2,
        fullName: 'Customer User',
        email: 'customer@example.com',
        role: 'Customer'
      })),
      logout: vi.fn()
    };
    await TestBed.configureTestingModule({
      imports: [CustomerDashboard],
      providers: [
        { provide: AuthService, useValue: auth },
        provideRouter([])
      ]
    }).compileComponents();
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    fixture = TestBed.createComponent(CustomerDashboard);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('displays the signed-in customer', () => {
    expect(component.user?.fullName).toBe('Customer User');
  });

  it('logs out and navigates to login', () => {
    component.logout();
    expect(auth.logout).toHaveBeenCalledOnce();
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });
});
