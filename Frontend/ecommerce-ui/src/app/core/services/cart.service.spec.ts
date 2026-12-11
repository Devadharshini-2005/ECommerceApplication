
import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { CartService } from './cart.service';
import { Cart } from '../../models/cart.model';
import { environment } from '../../../environments/environment';

describe('CartService', () => {
  let service: CartService;
  let httpMock: HttpTestingController;

  const apiUrl = `${environment.apiBaseUrl}/cart`;

  const mockCart: Cart = {
    cartId: 1,
    items: [
      {
        cartItemId: 10,
        productId: 5,
        productName: 'Laptop',
        unitPrice: 50000,
        quantity: 2,
        subtotal: 100000
      }
    ],
    totalItems: 2,
    totalAmount: 100000
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CartService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should initially have a null cart state', () => {
    let cart: Cart | null | undefined;

    service.cart$.subscribe(value => cart = value);

    expect(cart).toBeNull();
  });

  it('should retrieve the customer cart', () => {
    service.getCart().subscribe();

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush(mockCart);

    let cart: Cart | null = null;
    service.cart$.subscribe(value => cart = value);

    expect(cart).toEqual(mockCart);
  });

  it('should add a product to the cart', () => {
    const requestData = {
      productId: 5,
      quantity: 2
    };

    service.addToCart(requestData).subscribe();

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(requestData);

    request.flush(mockCart);

    let cart: Cart | null = null;
    service.cart$.subscribe(value => cart = value);
    expect(cart).toEqual(mockCart);
  });

  it('should update a cart item quantity', () => {
    const requestData = { quantity: 3 };

    service.updateCartItem(10, requestData).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/items/10`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(requestData);

    request.flush(mockCart);
  });

  it('should remove a cart item', () => {
    service.removeCartItem(10).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/items/10`);

    expect(request.request.method).toBe('DELETE');

    request.flush(null);
  });

  it('should propagate cart API failures without emitting a successful cart', () => {
    let status: number | undefined;
    service.getCart().subscribe({
      error: error => status = error.status
    });

    httpMock.expectOne(apiUrl).flush('Unavailable', {
      status: 503,
      statusText: 'Service Unavailable'
    });

    expect(status).toBe(503);
    let cart: Cart | null = null;
    service.cart$.subscribe(value => cart = value);
    expect(cart).toBeNull();
  });
});
