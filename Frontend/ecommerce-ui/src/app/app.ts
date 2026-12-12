
import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import {
  NavigationEnd,
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { filter } from 'rxjs';

import { AuthService } from './core/services/auth';
import { ProductService } from './core/services/product.service';
import { getHttpErrorMessage } from './core/utils/http-error-message';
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
  private readonly destroyRef = inject(DestroyRef);

  readonly title = 'E-Commerce';

  products: Product[] = [];
  isLoading = true;
  errorMessage = '';
  private lastObservedPath = '';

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
    this.lastObservedPath = this.currentPath;
    if (this.isHomePage) {
      this.loadProducts();
    }

    this.router.events.pipe(
      filter((event): event is NavigationEnd => event instanceof NavigationEnd),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(() => {
      const currentPath = this.currentPath;
      if (currentPath === '/' && this.lastObservedPath !== '/') {
        this.loadProducts();
      }
      this.lastObservedPath = currentPath;
    });
  }

  private get currentPath(): string {
    return this.router.url.split(/[?#]/)[0];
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
        this.errorMessage = getHttpErrorMessage(
          error,
          'Unable to load products. Please try again.'
        );
        this.isLoading = false;
      }
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/']);
  }
}
