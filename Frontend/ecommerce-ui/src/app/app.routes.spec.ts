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

  it('provides dashboard, product, and category child routes for both roles', () => {
    for (const roleRoute of routes.filter(route =>
      route.path === 'admin' || route.path === 'customer'
    )) {
      const childPaths = roleRoute.children?.map(route => route.path);
      expect(childPaths).toContain('');
      expect(childPaths).toContain('dashboard');
      expect(childPaths).toContain('products');
      expect(childPaths).toContain('categories');
    }

    const customer = routes.find(route => route.path === 'customer');
    expect(customer?.children?.map(route => route.path)).toEqual([
      '', 'dashboard', 'products', 'categories', 'cart', 'checkout', 'orders'
    ]);
  });

  it('resolves every lazy-loaded view', async () => {
    const routesWithComponents = routes.flatMap(route => [
      route,
      ...(route.children ?? [])
    ]);
    const components = await Promise.all(
      routesWithComponents
        .filter(route => route.loadComponent)
        .map(route => route.loadComponent?.())
    );

    expect(components).toHaveLength(13);
    expect(components.every(Boolean)).toBe(true);
  });
});
