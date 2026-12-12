import { Component, OnInit, inject } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';

import { CartService } from '../../../core/services/cart.service';
import { getHttpErrorMessage } from '../../../core/utils/http-error-message';
import { Cart } from '../../../models/cart.model';

@Component({
  selector: 'app-customer-cart',
  standalone: true,
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './customer-cart.html',
  styleUrl: './customer-cart.css'
})
export class CustomerCart implements OnInit {

  private readonly cartService = inject(CartService);

  cart: Cart | null = null;

  isLoading = true;
  errorMessage = '';
  successMessage = '';

  updatingItemId: number | null = null;
  removingItemId: number | null = null;

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.getCart().subscribe({
      next: (data) => {
        this.cart = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading cart:', error);
        this.errorMessage = getHttpErrorMessage(
          error,
          'Unable to load your cart. Please try again.'
        );
        this.isLoading = false;
      }
    });
  }

  updateQuantity(cartItemId: number, quantity: number): void {
    if (quantity < 1) {
      return;
    }

    this.updatingItemId = cartItemId;
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.updateCartItem(cartItemId, { quantity }).subscribe({
      next: (data) => {
        this.cart = data;
        this.updatingItemId = null;
        this.successMessage = 'Cart quantity updated successfully.';
      },
      error: (error) => {
        console.error('Error updating cart item:', error);
        this.errorMessage = getHttpErrorMessage(
          error,
          'Unable to update quantity. Check product stock.'
        );
        this.updatingItemId = null;
      }
    });
  }

  removeItem(cartItemId: number): void {
    this.removingItemId = cartItemId;
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.removeCartItem(cartItemId).subscribe({
      next: () => {
        this.removingItemId = null;
        this.loadCart();
        this.successMessage = 'Product removed from your cart.';
      },
      error: (error) => {
        console.error('Error removing cart item:', error);
        this.errorMessage = getHttpErrorMessage(
          error,
          'Unable to remove the product. Please try again.'
        );
        this.removingItemId = null;
      }
    });
  }
}