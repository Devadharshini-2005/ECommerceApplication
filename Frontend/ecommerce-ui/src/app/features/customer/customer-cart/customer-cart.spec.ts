import { ComponentFixture, TestBed } from '@angular/core/testing';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';

import { CartService } from '../../../core/services/cart.service';
import { Cart } from '../../../models/cart.model';
import { CustomerCart } from './customer-cart';

describe('CustomerCart', () => {
  let component: CustomerCart;
  let fixture: ComponentFixture<CustomerCart>;
  let cartService: {
    getCart: ReturnType<typeof vi.fn>;
    updateCartItem: ReturnType<typeof vi.fn>;
    removeCartItem: ReturnType<typeof vi.fn>;
  };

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
    cartService = {
      getCart: vi.fn(() => of(mockCart)),
      updateCartItem: vi.fn(() => of(mockCart)),
      removeCartItem: vi.fn(() => of(undefined))
    };

    await TestBed.configureTestingModule({
      imports: [CustomerCart],
      providers: [
        { provide: CartService, useValue: cartService },
        provideRouter([])
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CustomerCart);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
    expect(component.cart).toEqual(mockCart);
    expect(component.isLoading).toBe(false);
    expect(cartService.getCart).toHaveBeenCalledOnce();
    expect(fixture.nativeElement.textContent).toContain('Laptop');
    expect(
      fixture.nativeElement.querySelector('a.checkout-button').getAttribute('href')
    ).toBe('/customer/checkout');
  });

  it('shows an empty cart', () => {
    cartService.getCart.mockReturnValueOnce(of({
      ...mockCart,
      items: [],
      totalItems: 0,
      totalAmount: 0
    }));
    component.loadCart();
    fixture.detectChanges();

    expect(component.cart?.items).toEqual([]);
  });

  it('loads cart errors', () => {
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    cartService.getCart.mockReturnValueOnce(
      throwError(() => new Error('offline'))
    );
    component.loadCart();

    expect(component.errorMessage).toBe('Unable to load your cart. Please try again.');
    expect(component.isLoading).toBe(false);
    errorSpy.mockRestore();
  });

  it('updates quantity and prevents values below one', () => {
    component.updateQuantity(10, 0);
    expect(cartService.updateCartItem).not.toHaveBeenCalled();

    component.updateQuantity(10, 3);
    expect(cartService.updateCartItem).toHaveBeenCalledWith(10, { quantity: 3 });
    expect(component.successMessage).toBe('Cart quantity updated successfully.');
  });

  it('handles quantity update failures', () => {
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    cartService.updateCartItem.mockReturnValueOnce(
      throwError(() => ({
        status: 400,
        error: { message: 'Insufficient stock' }
      }))
    );
    component.updateQuantity(10, 3);

    expect(component.errorMessage).toBe('Insufficient stock');
    expect(component.updatingItemId).toBeNull();
    errorSpy.mockRestore();
  });

  it('removes an item and reloads the cart', () => {
    component.removeItem(10);
    expect(cartService.removeCartItem).toHaveBeenCalledWith(10);
    expect(cartService.getCart).toHaveBeenCalled();
    expect(component.successMessage).toBe('Product removed from your cart.');
  });
});
