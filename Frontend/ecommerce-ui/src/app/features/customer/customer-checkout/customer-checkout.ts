
import { Component, OnInit, inject } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { CartService } from '../../../core/services/cart.service';
import { OrderService } from '../../../core/services/order.service';
import { getHttpErrorMessage } from '../../../core/utils/http-error-message';
import { Cart } from '../../../models/cart.model';
import { CheckoutRequest } from '../../../models/order.model';

@Component({
  selector: 'app-customer-checkout',
  standalone: true,
  imports: [ReactiveFormsModule, CurrencyPipe, RouterLink],
  templateUrl: './customer-checkout.html',
  styleUrl: './customer-checkout.css'
})
export class CustomerCheckout implements OnInit {

  private readonly fb = inject(FormBuilder);
  private readonly cartService = inject(CartService);
  private readonly orderService = inject(OrderService);
  private readonly router = inject(Router);

  cart: Cart | null = null;

  isLoading = true;
  isSubmitting = false;

  errorMessage = '';

  readonly shippingFee = 50;

  checkoutForm = this.fb.nonNullable.group({
    shippingFullName: ['', [
      Validators.required,
      Validators.maxLength(100)
    ]],
    phoneNumber: ['', [
      Validators.required,
      Validators.pattern(/^[0-9]{10}$/)
    ]],
    addressLine1: ['', [
      Validators.required,
      Validators.maxLength(200)
    ]],
    addressLine2: ['', Validators.maxLength(200)],
    city: ['', [
      Validators.required,
      Validators.maxLength(100)
    ]],
    state: ['', [
      Validators.required,
      Validators.maxLength(100)
    ]],
    postalCode: ['', [
      Validators.required,
      Validators.pattern(/^[0-9]{6}$/)
    ]],
    country: ['India', Validators.required],
    paymentMethod: [
      'UPI' as 'UPI' | 'Card' | 'CashOnDelivery',
      Validators.required
    ]
  });

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.cartService.getCart().subscribe({
      next: (data) => {
        this.cart = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading cart:', error);
        this.errorMessage = getHttpErrorMessage(
          error,
          'Unable to load your cart.'
        );
        this.isLoading = false;
      }
    });
  }

  get subtotal(): number {
    return this.cart?.totalAmount ?? 0;
  }

  get totalAmount(): number {
    return this.subtotal + this.shippingFee;
  }

  submitCheckout(): void {
    this.checkoutForm.markAllAsTouched();

    if (this.checkoutForm.invalid || !this.cart?.items.length) {
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = '';

    const request: CheckoutRequest =
      this.checkoutForm.getRawValue();

    this.orderService.checkout(request).subscribe({
      next: (order) => {
        this.isSubmitting = false;

        this.router.navigate(['/customer/orders'], {
          queryParams: { placed: order.orderId }
        });
      },
      error: (error) => {
        console.error('Checkout failed:', error);

        this.errorMessage = getHttpErrorMessage(
          error,
          'Unable to place your order. Please try again.'
        );

        this.isSubmitting = false;
      }
    });
  }
}
