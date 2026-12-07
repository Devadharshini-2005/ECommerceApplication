
import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./features/home/home').then(m => m.Home)
  },
  {
    path: 'categories',
    loadComponent: () =>
      import('./features/categories/categories').then(m => m.Categories)
  },
  {
    path: 'products',
    loadComponent: () =>
      import('./features/products/products').then(m => m.Products)
  },
  { path: '**', redirectTo: '' }
];
