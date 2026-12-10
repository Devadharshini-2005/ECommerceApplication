import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { environment } from '../../../environments/environment';
import { CheckoutRequest, Order } from '../../models/order.model';
import { OrderService } from './order.service';

describe('OrderService', () => {
  let service: OrderService;
  let httpMock: HttpTestingController;
  const apiUrl = `${environment.apiBaseUrl}/orders`;

  const checkoutRequest: CheckoutRequest = {
    shippingFullName: 'Test Customer',
    phoneNumber: '9876543210',
    addressLine1: 'Main Street',
    city: 'Chennai',
    state: 'Tamil Nadu',
    postalCode: '600001',
    country: 'India',
    paymentMethod: 'UPI'
  };

  const order: Order = {
    orderId: 42,
    orderDate: '2026-12-10T10:00:00Z',
    status: 'Pending',
    shippingFullName: 'Test Customer',
    phoneNumber: '9876543210',
    addressLine1: 'Main Street',
    city: 'Chennai',
    state: 'Tamil Nadu',
    postalCode: '600001',
    country: 'India',
    subtotal: 500,
    shippingFee: 50,
    totalAmount: 550,
    items: [],
    paymentMethod: 'UPI',
    paymentStatus: 'Paid'
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });
    service = TestBed.inject(OrderService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should checkout with the correct endpoint and body', () => {
    let result: Order | undefined;

    service.checkout(checkoutRequest).subscribe(value => result = value);

    const request = httpMock.expectOne(`${apiUrl}/checkout`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(checkoutRequest);
    request.flush(order);

    expect(result).toEqual(order);
  });

  it('should propagate checkout failures', () => {
    let status: number | undefined;
    service.checkout(checkoutRequest).subscribe({
      error: error => status = error.status
    });

    httpMock.expectOne(`${apiUrl}/checkout`).flush(
      { message: 'Payment failed' },
      { status: 400, statusText: 'Bad Request' }
    );

    expect(status).toBe(400);
  });

  it('should retrieve order history', () => {
    let result: Order[] | undefined;
    service.getOrderHistory().subscribe(value => result = value);

    const request = httpMock.expectOne(apiUrl);
    expect(request.request.method).toBe('GET');
    request.flush([order]);

    expect(result).toEqual([order]);
  });

  it('should retrieve a specific order', () => {
    let result: Order | undefined;
    service.getOrderById(42).subscribe(value => result = value);

    const request = httpMock.expectOne(`${apiUrl}/42`);
    expect(request.request.method).toBe('GET');
    request.flush(order);

    expect(result).toEqual(order);
  });

  it('should cancel an order', () => {
    let result: { message: string } | undefined;
    service.cancelOrder(42).subscribe(value => result = value);

    const request = httpMock.expectOne(`${apiUrl}/42/cancel`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({});
    request.flush({ message: 'Order cancelled successfully' });

    expect(result?.message).toBe('Order cancelled successfully');
  });
});
