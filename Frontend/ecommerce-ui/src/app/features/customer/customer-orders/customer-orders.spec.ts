import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { BehaviorSubject, of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { OrderService } from '../../../core/services/order.service';
import { Order } from '../../../models/order.model';
import { CustomerOrders } from './customer-orders';

describe('CustomerOrders', () => {
  let component: CustomerOrders;
  let fixture: ComponentFixture<CustomerOrders>;
  let orderService: {
    getOrderHistory: ReturnType<typeof vi.fn>;
    cancelOrder: ReturnType<typeof vi.fn>;
  };
  let queryParams: BehaviorSubject<ReturnType<typeof convertToParamMap>>;

  const pendingOrder: Order = {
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
    items: [{
      orderItemId: 1,
      productId: 5,
      productName: 'Laptop',
      unitPrice: 500,
      quantity: 1,
      subtotal: 500
    }],
    paymentMethod: 'UPI',
    paymentStatus: 'Paid'
  };

  beforeEach(async () => {
    orderService = {
      getOrderHistory: vi.fn(() => of([pendingOrder])),
      cancelOrder: vi.fn(() => of({ message: 'Order cancelled successfully' }))
    };
    queryParams = new BehaviorSubject(convertToParamMap({ placed: '42' }));

    await TestBed.configureTestingModule({
      imports: [CustomerOrders],
      providers: [
        { provide: OrderService, useValue: orderService },
        provideRouter([])
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CustomerOrders);
    component = fixture.componentInstance;
    Object.defineProperty(
      TestBed.inject(ActivatedRoute),
      'queryParamMap',
      { configurable: true, value: queryParams.asObservable() }
    );
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
    expect(component.orders).toEqual([pendingOrder]);
    expect(component.successMessage).toContain('order #42');
    expect(fixture.nativeElement.textContent).toContain('Laptop');
    expect(fixture.nativeElement.textContent).toContain('Test Customer');
  });

  it('shows empty history and loading/error states', () => {
    orderService.getOrderHistory.mockReturnValueOnce(of([]));
    component.loadOrders();
    expect(component.orders).toEqual([]);
    expect(component.isLoading).toBe(false);

    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    orderService.getOrderHistory.mockReturnValueOnce(
      throwError(() => new Error('offline'))
    );
    component.loadOrders();
    expect(component.errorMessage).toBe('Unable to load your orders. Please try again.');
    expect(component.isLoading).toBe(false);
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent)
      .not.toContain('No orders yet');
    expect(fixture.nativeElement.textContent).toContain('Try Again');
    errorSpy.mockRestore();
  });

  it('allows cancellation only for Pending and Confirmed orders', () => {
    expect(component.canCancel(pendingOrder)).toBe(true);
    expect(component.canCancel({ ...pendingOrder, status: 'Confirmed' })).toBe(true);
    expect(component.canCancel({ ...pendingOrder, status: 'Shipped' })).toBe(false);
    expect(component.canCancel({ ...pendingOrder, status: 'Delivered' })).toBe(false);
    expect(component.canCancel({ ...pendingOrder, status: 'Cancelled' })).toBe(false);
  });

  it('cancels an order after confirmation and refreshes history', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    component.cancelOrder(42);

    expect(orderService.cancelOrder).toHaveBeenCalledWith(42);
    expect(orderService.getOrderHistory).toHaveBeenCalled();
    expect(component.successMessage).toBe('Order cancelled successfully');
  });

  it('does not cancel when confirmation is declined', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(false);
    component.cancelOrder(42);
    expect(orderService.cancelOrder).not.toHaveBeenCalled();
  });

  it('shows cancellation failures', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    orderService.cancelOrder.mockReturnValueOnce(
      throwError(() => ({
        status: 400,
        error: { message: 'Cannot cancel shipped order' }
      }))
    );

    component.cancelOrder(42);
    expect(component.errorMessage).toBe('Cannot cancel shipped order');
    expect(component.cancellingOrderId).toBeNull();
    errorSpy.mockRestore();
  });
});
