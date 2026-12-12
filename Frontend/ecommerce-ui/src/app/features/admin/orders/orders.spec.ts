import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { OrderService } from '../../../core/services/order.service';
import { AdminOrder } from '../../../models/order.model';
import { AdminOrders } from './orders';

describe('AdminOrders', () => {
  let fixture: ComponentFixture<AdminOrders>;
  let component: AdminOrders;
  let orderService: {
    getAllForAdmin: ReturnType<typeof vi.fn>;
    getForAdmin: ReturnType<typeof vi.fn>;
    updateStatusForAdmin: ReturnType<typeof vi.fn>;
  };

  const order: AdminOrder = {
    orderId: 17,
    orderDate: '2026-12-12T10:00:00Z',
    status: 'Confirmed',
    customerName: 'Test Customer',
    customerEmail: 'customer@example.com',
    shippingFullName: 'Test Customer',
    phoneNumber: '9876543210',
    addressLine1: '1 Test Street',
    city: 'Test City',
    state: 'Test State',
    postalCode: '123456',
    country: 'India',
    subtotal: 100,
    shippingFee: 50,
    totalAmount: 150,
    items: [{
      orderItemId: 1,
      productId: 5,
      productName: 'Phone',
      unitPrice: 100,
      quantity: 1,
      subtotal: 100
    }],
    paymentMethod: 'Card',
    paymentStatus: 'Successful',
    transactionReference: 'SIM-test'
  };

  beforeEach(async () => {
    orderService = {
      getAllForAdmin: vi.fn(() => of([order])),
      getForAdmin: vi.fn(() => of(order)),
      updateStatusForAdmin: vi.fn(() => of({
        ...order,
        status: 'Processing'
      }))
    };

    await TestBed.configureTestingModule({
      imports: [AdminOrders],
      providers: [{ provide: OrderService, useValue: orderService }]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminOrders);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads and displays customer orders', () => {
    expect(orderService.getAllForAdmin).toHaveBeenCalledOnce();
    expect(component.orders()).toEqual([order]);

    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('#17');
    expect(text).toContain('Test Customer');
    expect(text).toContain('customer@example.com');
    expect(text).toContain('Confirmed');
    expect(text).toContain('Successful');
    expect(text).toContain('₹150.00');
  });

  it('loads and displays order details on request', () => {
    component.toggleDetails(17);
    fixture.detectChanges();

    expect(orderService.getForAdmin).toHaveBeenCalledWith(17);
    expect(fixture.nativeElement.textContent).toContain('Delivery Details');
    expect(fixture.nativeElement.textContent).toContain('Phone × 1');
    expect(fixture.nativeElement.textContent).toContain('SIM-test');
  });

  it('updates order status using the selected next lifecycle status', () => {
    component.updateStatus(order, 'Processing');
    fixture.detectChanges();

    expect(orderService.updateStatusForAdmin)
      .toHaveBeenCalledWith(17, 'Processing');
    expect(component.orders()[0].status).toBe('Processing');
    expect(component.successMessage()).toContain('updated to Processing');
  });

  it('does not send a status outside the allowed transitions', () => {
    component.updateStatus(order, 'Delivered');

    expect(orderService.updateStatusForAdmin).not.toHaveBeenCalled();
    expect(component.errorMessage()).toBe(
      'Select an allowed next order status.'
    );
  });

  it('confirms cancellation before calling the API', () => {
    const confirmSpy = vi.spyOn(window, 'confirm').mockReturnValue(false);
    component.updateStatus(order, 'Cancelled');
    expect(orderService.updateStatusForAdmin).not.toHaveBeenCalled();

    confirmSpy.mockReturnValue(true);
    orderService.updateStatusForAdmin.mockReturnValueOnce(of({
      ...order,
      status: 'Cancelled',
      paymentStatus: 'Refunded'
    }));
    component.updateStatus(order, 'Cancelled');

    expect(orderService.updateStatusForAdmin)
      .toHaveBeenCalledWith(17, 'Cancelled');
    expect(component.orders()[0].paymentStatus).toBe('Refunded');
    confirmSpy.mockRestore();
  });

  it('displays API errors for list and status updates', () => {
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    orderService.getAllForAdmin.mockReturnValueOnce(
      throwError(() => ({ status: 0 }))
    );
    component.loadOrders();
    expect(component.errorMessage()).toBe(
      'Unable to reach the service. Check your connection and try again.'
    );
    expect(component.loading()).toBe(false);

    orderService.updateStatusForAdmin.mockReturnValueOnce(
      throwError(() => ({ status: 0 }))
    );
    component.updateStatus(order, 'Processing');
    expect(component.errorMessage()).toBe(
      'Unable to reach the service. Check your connection and try again.'
    );
    expect(component.updatingOrderId()).toBeNull();
    errorSpy.mockRestore();
  });
});
