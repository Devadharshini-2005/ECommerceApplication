
import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { OrderService } from '../../../core/services/order.service';
import { getHttpErrorMessage } from '../../../core/utils/http-error-message';
import { Order } from '../../../models/order.model';

@Component({
  selector: 'app-customer-orders',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './customer-orders.html',
  styleUrl: './customer-orders.css'
})
export class CustomerOrders implements OnInit {
  private readonly orderService = inject(OrderService);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  orders: Order[] = [];
  isLoading = true;
  errorMessage = '';
  successMessage = '';
  cancellingOrderId: number | null = null;

  ngOnInit(): void {
    this.route.queryParamMap.pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(params => {
      const placedOrderId = params.get('placed');

      if (placedOrderId) {
        this.successMessage =
          `Your order #${placedOrderId} has been placed successfully!`;
      }
    });

    this.loadOrders();
  }

  loadOrders(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.orderService.getOrderHistory().subscribe({
      next: data => {
        this.orders = data;
        this.isLoading = false;
      },
      error: error => {
        console.error('Error loading orders:', error);
        this.errorMessage = getHttpErrorMessage(
          error,
          'Unable to load your orders. Please try again.'
        );
        this.isLoading = false;
      }
    });
  }

  cancelOrder(orderId: number): void {
    const confirmed = window.confirm(
      `Are you sure you want to cancel order #${orderId}?`
    );

    if (!confirmed) {
      return;
    }

    this.cancellingOrderId = orderId;
    this.errorMessage = '';
    this.successMessage = '';

    this.orderService.cancelOrder(orderId).subscribe({
      next: response => {
        this.successMessage = response.message;
        this.cancellingOrderId = null;
        this.loadOrders();
      },
      error: error => {
        console.error('Error cancelling order:', error);

        this.errorMessage = getHttpErrorMessage(
          error,
          'Unable to cancel this order. Please try again.'
        );

        this.cancellingOrderId = null;
      }
    });
  }

  canCancel(order: Order): boolean {
    return order.status === 'Pending' ||
           order.status === 'Confirmed';
  }
}
