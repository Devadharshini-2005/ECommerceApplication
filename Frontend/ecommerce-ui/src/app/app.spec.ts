import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { AuthService } from './core/services/auth';
import { ProductService } from './core/services/product.service';
import { App } from './app';

describe('App', () => {
  let component: App;
  let fixture: ComponentFixture<App>;
  let auth: {
    isLoggedIn: ReturnType<typeof vi.fn>;
    getUser: ReturnType<typeof vi.fn>;
    logout: ReturnType<typeof vi.fn>;
  };
  let productService: { getAll: ReturnType<typeof vi.fn> };
  let router: Router;

  const products = [
    {
      productId: 1,
      productName: 'Mug',
      price: 12.5,
      stockQuantity: 4,
      isActive: true,
      categoryId: 2,
      categoryName: 'Kitchen'
    },
    {
      productId: 2,
      productName: 'Hidden',
      price: 10,
      stockQuantity: 1,
      isActive: false,
      categoryId: 2,
      categoryName: 'Kitchen'
    }
  ];

  beforeEach(async () => {
    auth = {
      isLoggedIn: vi.fn(() => false),
      getUser: vi.fn(() => null),
      logout: vi.fn()
    };
    productService = { getAll: vi.fn(() => of(products)) };
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        { provide: AuthService, useValue: auth },
        { provide: ProductService, useValue: productService },
        provideRouter([])
      ]
    }).compileComponents();
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    fixture = TestBed.createComponent(App);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads only active products for the home view', () => {
    expect(component.title).toBe('E-Commerce');
    expect(component.products.map(product => product.productName)).toEqual(['Mug']);
    expect(component.isLoading).toBe(false);
    expect(component.isHomePage).toBe(true);
  });

  it('selects dashboard links by role and detects non-home routes', () => {
    auth.isLoggedIn.mockReturnValue(true);
    auth.getUser.mockReturnValue({
      userId: 1,
      fullName: 'Admin',
      email: 'admin@example.com',
      role: 'Admin'
    });
    expect(component.isLoggedIn).toBe(true);
    expect(component.dashboardLink).toBe('/admin/dashboard');

    Object.defineProperty(router, 'url', {
      configurable: true,
      get: () => '/customer/products?categoryId=2'
    });
    expect(component.isHomePage).toBe(false);
  });

  it('does not request the public catalog on non-home routes', () => {
    Object.defineProperty(router, 'url', {
      configurable: true,
      get: () => '/admin/dashboard'
    });
    productService.getAll.mockClear();
    fixture.destroy();

    fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    expect(productService.getAll).not.toHaveBeenCalled();
    expect(component.isHomePage).toBe(false);
  });

  it('routes non-admin users to the customer dashboard', () => {
    auth.getUser.mockReturnValue({
      userId: 2,
      fullName: 'Customer',
      email: 'customer@example.com',
      role: 'Customer'
    });

    expect(component.dashboardLink).toBe('/customer/dashboard');
  });

  it('reports load failures and retries by loading again', () => {
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    productService.getAll.mockReturnValueOnce(throwError(() => new Error('offline')));
    component.loadProducts();
    expect(component.errorMessage)
      .toBe('Unable to load products. Please try again.');
    component.loadProducts();
    expect(component.errorMessage).toBe('');
    expect(component.isLoading).toBe(false);
    errorSpy.mockRestore();
  });

  it('logs out and navigates to home', () => {
    component.logout();
    expect(auth.logout).toHaveBeenCalledOnce();
    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });
});
