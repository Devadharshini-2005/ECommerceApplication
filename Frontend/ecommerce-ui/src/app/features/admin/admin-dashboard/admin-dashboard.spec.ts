import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { Observable, Subject, of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { AuthService } from '../../../core/services/auth';
import { DashboardService } from '../../../core/services/dashboard.service';
import { DashboardSummary } from '../../../models/dashboard-summary.model';
import { AdminDashboard } from './admin-dashboard';

describe('AdminDashboard', () => {
  let component: AdminDashboard;
  let fixture: ComponentFixture<AdminDashboard>;
  let auth: { getUser: ReturnType<typeof vi.fn>; logout: ReturnType<typeof vi.fn> };
  let dashboard: { getSummary: ReturnType<typeof vi.fn> };
  let router: Router;

  const summary: DashboardSummary = {
    totalProducts: 12,
    activeProducts: 10,
    totalCategories: 4,
    totalCustomers: 8,
    totalOrders: 20,
    pendingOrders: 3,
    lowStockProducts: 2,
    totalRevenue: 1250.5
  };

  beforeEach(async () => {
    auth = {
      getUser: vi.fn(() => ({
        userId: 1,
        fullName: 'Admin User',
        email: 'admin@example.com',
        role: 'Admin'
      })),
      logout: vi.fn()
    };
    dashboard = {
      getSummary: vi.fn(() => of(summary))
    };
    await TestBed.configureTestingModule({
      imports: [AdminDashboard],
      providers: [
        { provide: AuthService, useValue: auth },
        { provide: DashboardService, useValue: dashboard },
        provideRouter([])
      ]
    }).compileComponents();
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    fixture = TestBed.createComponent(AdminDashboard);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('creates, displays the signed-in user and loads the dashboard summary', () => {
    expect(component.user?.fullName).toBe('Admin User');
    expect(dashboard.getSummary).toHaveBeenCalledOnce();
    expect(component.summary()).toEqual(summary);
    expect(component.loading()).toBe(false);
    expect(fixture.nativeElement.textContent).toContain('Welcome, Admin User!');
  });

  it('exposes computed summary values and renders the overview', () => {
    expect(component.hasDashboardData()).toBe(true);
    expect(component.totalProducts()).toBe(12);
    expect(component.totalOrders()).toBe(20);
    expect(component.totalRevenue()).toBe(1250.5);
    expect(component.lowStockProducts()).toBe(2);

    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('Total Products');
    expect(text).toContain('Total Orders');
    expect(text).toContain('Low Stock Products');
    expect(text).toContain('1,250.50');
    expect(text).toContain('₹1,250.50');
  });

  it('renders zero revenue when the API reports no successful payments', () => {
    dashboard.getSummary.mockReturnValueOnce(of({
      ...summary,
      totalRevenue: 0
    }));

    component.loadDashboard();
    fixture.detectChanges();

    expect(component.totalRevenue()).toBe(0);
    expect(fixture.nativeElement.textContent).toContain('₹0.00');
  });

  it('shows loading until the summary request completes', () => {
    const pending = new Subject<DashboardSummary>();
    dashboard.getSummary.mockReturnValueOnce(pending as Observable<DashboardSummary>);

    component.loadDashboard();
    fixture.detectChanges();
    expect(component.loading()).toBe(true);
    expect(fixture.nativeElement.textContent).toContain(
      'Loading dashboard statistics...'
    );

    pending.next(summary);
    fixture.detectChanges();
    expect(component.loading()).toBe(false);
    expect(component.hasDashboardData()).toBe(true);
  });

  it('shows API errors and retries successfully', () => {
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    dashboard.getSummary.mockReturnValueOnce(throwError(() => ({
      status: 503,
      error: { message: 'Dashboard unavailable' }
    })));

    component.loadDashboard();
    fixture.detectChanges();

    expect(component.errorMessage()).toBe(
      'The service encountered a problem. Please try again later.'
    );
    expect(component.loading()).toBe(false);
    expect(component.hasDashboardData()).toBe(true);

    const retry = fixture.nativeElement.querySelector('button') as HTMLButtonElement;
    retry.click();
    fixture.detectChanges();
    expect(dashboard.getSummary).toHaveBeenCalledTimes(3);
    expect(component.errorMessage()).toBeNull();
    expect(component.loading()).toBe(false);
    errorSpy.mockRestore();
  });

  it('logs out and navigates to login', () => {
    component.logout();
    expect(auth.logout).toHaveBeenCalledOnce();
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });
});
