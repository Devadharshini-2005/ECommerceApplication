import { describe, expect, it } from 'vitest';

import { routes } from './app.routes';

describe('application routes', () => {
  it('declares public auth routes, role-protected areas, and a wildcard redirect', () => {
    expect(routes.map(route => route.path)).toEqual([
      'login', 'register', 'admin', 'customer', '**'
    ]);

    const admin = routes.find(route => route.path === 'admin');
    const customer = routes.find(route => route.path === 'customer');
    expect(admin?.data?.['role']).toBe('Admin');
    expect(admin?.canActivate).toHaveLength(2);
    expect(customer?.data?.['role']).toBe('Customer');
    expect(customer?.canActivate).toHaveLength(2);
    expect(routes[routes.length - 1]?.redirectTo).toBe('');
  });

  it('declares all admin and customer child routes', () => {
    const admin = routes.find(route => route.path === 'admin');
    const customer = routes.find(route => route.path === 'customer');

    expect(admin?.children?.map(route => route.path)).toEqual([
      '', 'dashboard', 'products', 'categories', 'inventory', 'orders'
    ]);
    expect(customer?.children?.map(route => route.path)).toEqual([
      '', 'dashboard', 'products', 'categories', 'cart', 'checkout', 'orders'
    ]);
  });

  it('resolves each lazy route to its intended component', async () => {
    const expectations = [
      ['login', () => import('./features/auth/login/login').then(m => m.Login)],
      ['register', () => import('./features/auth/register/register').then(m => m.Register)],
      ['admin', () => import('./layouts/admin-layout/admin-layout').then(m => m.AdminLayout)],
      ['admin/dashboard', () => import('./features/admin/admin-dashboard/admin-dashboard')
        .then(m => m.AdminDashboard)],
      ['admin/products', () => import('./features/admin/products/products').then(m => m.Products)],
      ['admin/categories', () => import('./features/admin/categories/categories')
        .then(m => m.Categories)],
      ['admin/inventory', () => import('./features/admin/inventory/inventory')
        .then(m => m.InventoryComponent)],
      ['admin/orders', () => import('./features/admin/orders/orders')
        .then(m => m.AdminOrders)],
      ['customer', () => import('./layouts/customer-layout/customer-layout')
        .then(m => m.CustomerLayout)],
      ['customer/dashboard', () => import('./features/customer/customer-dashboard/customer-dashboard')
        .then(m => m.CustomerDashboard)],
      ['customer/products', () => import('./features/customer/customer-products/customer-products')
        .then(m => m.CustomerProducts)],
      ['customer/categories', () => import('./features/customer/customer-categories/customer-categories')
        .then(m => m.CustomerCategories)],
      ['customer/cart', () => import('./features/customer/customer-cart/customer-cart')
        .then(m => m.CustomerCart)],
      ['customer/checkout', () => import('./features/customer/customer-checkout/customer-checkout')
        .then(m => m.CustomerCheckout)],
      ['customer/orders', () => import('./features/customer/customer-orders/customer-orders')
        .then(m => m.CustomerOrders)]
    ] as const;

    const findRoute = (path: string) => {
      const [parentPath, childPath] = path.split('/');
      const parent = routes.find(route => route.path === parentPath);
      return childPath
        ? parent?.children?.find(route => route.path === childPath)
        : parent;
    };

    const resolved = await Promise.all(expectations.map(async ([path, expectedComponent]) => {
      const route = findRoute(path);
      expect(route?.loadComponent).toBeTypeOf('function');
      const component = await route?.loadComponent?.();
      expect(component).toBeTruthy();
      expect(component).toBe(await expectedComponent());
      return component;
    }));

    expect(resolved).toHaveLength(expectations.length);
  });
});
