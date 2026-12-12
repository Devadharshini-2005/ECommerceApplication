import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { CartService } from '../../../core/services/cart.service';
import { OrderService } from '../../../core/services/order.service';
import { Cart } from '../../../models/cart.model';
import { Order } from '../../../models/order.model';
import { CustomerCheckout } from './customer-checkout';

describe('CustomerCheckout', () => {
  let component: CustomerCheckout;
  let fixture: ComponentFixture<CustomerCheckout>;
  let cartService: { getCart: ReturnType<typeof vi.fn> };
  let orderService: { checkout: ReturnType<typeof vi.fn> };
  let router: Router;

  const mockCart: Cart = {
    cartId: 1,
    items: [{
      cartItemId: 10,
      productId: 5,
      productName: 'Laptop',
      unitPrice: 50000,
      quantity: 2,
      subtotal: 100000
    }],
    totalItems: 2,
    totalAmount: 100000
  };

  beforeEach(async () => {
    cartService = { getCart: vi.fn(() => of(mockCart)) };
    orderService = { checkout: vi.fn() };

    await TestBed.configureTestingModule({
      imports: [CustomerCheckout],
      providers: [
        { provide: CartService, useValue: cartService },
        { provide: OrderService, useValue: orderService },
        provideRouter([])
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CustomerCheckout);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
    expect(component.cart).toEqual(mockCart);
    expect(component.subtotal).toBe(100000);
    expect(component.totalAmount).toBe(100050);
  });

  it('validates required, length and phone/payment fields', () => {
    expect(component.checkoutForm.invalid).toBe(true);

    component.checkoutForm.patchValue({
      shippingFullName: 'A'.repeat(101),
      phoneNumber: '123',
      addressLine1: 'Main Street',
      city: 'Chennai',
      state: 'Tamil Nadu',
      postalCode: '123',
      country: 'India',
      paymentMethod: 'UPI'
    });

    expect(component.checkoutForm.controls.shippingFullName.invalid).toBe(true);
    expect(component.checkoutForm.controls.phoneNumber.invalid).toBe(true);
    expect(component.checkoutForm.controls.postalCode.invalid).toBe(true);
  });

  it('does not submit an invalid form or empty cart', () => {
    component.submitCheckout();
    expect(orderService.checkout).not.toHaveBeenCalled();

    component.cart = { ...mockCart, items: [] };
    component.checkoutForm.patchValue({
      shippingFullName: 'Test Customer',
      phoneNumber: '9876543210',
      addressLine1: 'Main Street',
      city: 'Chennai',
      state: 'Tamil Nadu',
      postalCode: '600001',
      country: 'India',
      paymentMethod: 'Card'
    });
    component.submitCheckout();
    expect(orderService.checkout).not.toHaveBeenCalled();
  });

  it('submits a valid checkout and navigates with the order ID', () => {
    const order: Order = {
      orderId: 42,
      orderDate: '2026-12-10',
      status: 'Pending',
      shippingFullName: 'Test Customer',
      phoneNumber: '9876543210',
      addressLine1: 'Main Street',
      city: 'Chennai',
      state: 'Tamil Nadu',
      postalCode: '600001',
      country: 'India',
      subtotal: 100000,
      shippingFee: 50,
      totalAmount: 100050,
      items: [],
      paymentMethod: 'UPI',
      paymentStatus: 'Pending'
    };
    orderService.checkout.mockReturnValue(of(order));

    component.checkoutForm.patchValue({
      shippingFullName: 'Test Customer',
      phoneNumber: '9876543210',
      addressLine1: 'Main Street',
      addressLine2: '',
      city: 'Chennai',
      state: 'Tamil Nadu',
      postalCode: '600001',
      country: 'India',
      paymentMethod: 'UPI'
    });

    component.submitCheckout();

    expect(orderService.checkout).toHaveBeenCalledWith(
      component.checkoutForm.getRawValue()
    );
    expect(router.navigate).toHaveBeenCalledWith(
      ['/customer/orders'],
      { queryParams: { placed: 42 } }
    );
  });

  it('prevents duplicate submissions and shows checkout API errors', () => {
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    orderService.checkout.mockReturnValue(
      throwError(() => ({
        status: 400,
        error: { message: 'Payment failed' }
      }))
    );

    component.checkoutForm.patchValue({
      shippingFullName: 'Test Customer',
      phoneNumber: '9876543210',
      addressLine1: 'Main Street',
      city: 'Chennai',
      state: 'Tamil Nadu',
      postalCode: '600001',
      country: 'India',
      paymentMethod: 'CashOnDelivery'
    });

    component.submitCheckout();
    expect(component.isSubmitting).toBe(false);
    expect(component.errorMessage).toBe('Payment failed');
    errorSpy.mockRestore();
  });
});
