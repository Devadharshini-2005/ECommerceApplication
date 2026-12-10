
import { Component, OnInit, inject } from '@angular/core';
import {
  AsyncPipe
} from '@angular/common';
import {
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';

import { AuthService } from '../../core/services/auth';
import { CartService } from '../../core/services/cart.service';

@Component({
  selector: 'app-customer-layout',
  standalone: true,
  imports: [
    AsyncPipe,
    RouterOutlet,
    RouterLink,
    RouterLinkActive
  ],
  templateUrl: './customer-layout.html',
  styleUrl: './customer-layout.css'
})
export class CustomerLayout implements OnInit {

  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly cartService = inject(CartService);

  readonly cart$ = this.cartService.cart$;

  ngOnInit(): void {
    // Load the cart when the customer layout opens.
    this.cartService.getCart().subscribe({
      error: (error) => {
        console.error('Unable to load cart count:', error);
      }
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/']);
  }
}
