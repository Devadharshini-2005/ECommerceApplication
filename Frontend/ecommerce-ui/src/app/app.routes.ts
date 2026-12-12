
import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';
import { roleGuard } from './core/guards/role-guard';

export const routes: Routes = [

  // Authentication
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login').then(m => m.Login)
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./features/auth/register/register').then(m => m.Register)
  },

  // Admin Layout and Child Routes
  {
    path: 'admin',
    canActivate: [authGuard, roleGuard],
    data: { role: 'Admin' },
    loadComponent: () =>
      import('./layouts/admin-layout/admin-layout')
        .then(m => m.AdminLayout),
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/admin/admin-dashboard/admin-dashboard')
            .then(m => m.AdminDashboard)
      },
      {
        path: 'products',
        loadComponent: () =>
          import('./features/admin/products/products')
            .then(m => m.Products)
      },
      {
        path: 'categories',
        loadComponent: () =>
          import('./features/admin/categories/categories')
            .then(m => m.Categories)
      },
      {
        path: 'inventory',
        loadComponent: () =>
          import('./features/admin/inventory/inventory')
            .then(m => m.InventoryComponent)
      },
      {
        path: 'orders',
        loadComponent: () =>
          import('./features/admin/orders/orders')
            .then(m => m.AdminOrders)
      }
    ]
  },

  // Customer Layout and Child Routes
  {
    path: 'customer',
    canActivate: [authGuard, roleGuard],
    data: { role: 'Customer' },
    loadComponent: () =>
      import('./layouts/customer-layout/customer-layout')
        .then(m => m.CustomerLayout),
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/customer/customer-dashboard/customer-dashboard')
            .then(m => m.CustomerDashboard)
      },
      {
        path: 'products',
        loadComponent: () =>
          import('./features/customer/customer-products/customer-products')
            .then(m => m.CustomerProducts)
      },
      {
        path: 'categories',
        loadComponent: () =>
          import('./features/customer/customer-categories/customer-categories')
            .then(m => m.CustomerCategories)
      },
      {
        path: 'cart',
        loadComponent: () =>
          import('./features/customer/customer-cart/customer-cart')
            .then(m => m.CustomerCart)
      },
      {
        path: 'checkout',
        loadComponent: () =>
          import('./features/customer/customer-checkout/customer-checkout')
            .then(m => m.CustomerCheckout)
      },
      {
        path: 'orders',
        loadComponent: () =>
          import('./features/customer/customer-orders/customer-orders')
            .then(m => m.CustomerOrders)
      }
    ]
  },

  // Unknown Routes
  {
    path: '**',
    redirectTo: ''
  }
];
