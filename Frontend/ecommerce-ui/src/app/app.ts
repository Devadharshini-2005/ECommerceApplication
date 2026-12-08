
import { Component, OnInit, inject } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import {
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';

import { AuthService } from './core/services/auth';
import { ProductService } from './core/services/product.service';
import { Product } from './models/product.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    CurrencyPipe
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {

  private readonly authService = inject(AuthService);
  private readonly productService = inject(ProductService);
  private readonly router = inject(Router);

  readonly title = 'E-Commerce';

  products: Product[] = [];
  isLoading = true;
  errorMessage = '';

  get isLoggedIn(): boolean {
    return this.authService.isLoggedIn();
  }

  get isHomePage(): boolean {
    return this.router.url.split(/[?#]/)[0] === '/';
  }

  get user() {
    return this.authService.getUser();
  }

  get dashboardLink(): string {
    return this.user?.role === 'Admin'
      ? '/admin/dashboard'
      : '/customer/dashboard';
  }


  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.productService.getAll().subscribe({
      next: (data) => {
        this.products = data.filter(product => product.isActive);
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Product loading error:', error);
        this.errorMessage = 'Unable to load products. Please try again.';
        this.isLoading = false;
      }
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/']);
  }
}
