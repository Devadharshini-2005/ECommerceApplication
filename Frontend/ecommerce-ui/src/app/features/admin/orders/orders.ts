import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';

import { OrderService } from '../../../core/services/order.service';
import { getHttpErrorMessage } from '../../../core/utils/http-error-message';
import {
  AdminOrder,
  OrderStatus
} from '../../../models/order.model';

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './orders.html',
  styleUrl: './orders.css'
})
export class AdminOrders implements OnInit {
  private readonly orderService = inject(OrderService);

  readonly orders = signal<AdminOrder[]>([]);
  readonly loading = signal(true);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);
  readonly updatingOrderId = signal<number | null>(null);
  readonly detailsLoadingId = signal<number | null>(null);
  readonly selectedOrder = signal<AdminOrder | null>(null);
  readonly selectedStatuses = signal<Partial<Record<number, string>>>({});

  private readonly transitions: Record<string, OrderStatus[]> = {
    Pending: ['Confirmed', 'Cancelled'],
    Confirmed: ['Processing', 'Cancelled'],
    Processing: ['Shipped'],
    Shipped: ['Delivered'],
    Delivered: [],
    Cancelled: []
  };

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.orderService.getAllForAdmin().subscribe({
      next: orders => {
        this.orders.set(orders);
        this.loading.set(false);
      },
      error: error => {
        console.error('Admin order loading failed:', error);
        this.errorMessage.set(getHttpErrorMessage(
          error,
          'Unable to load orders.'
        ));
        this.loading.set(false);
      }
    });
  }

  availableStatuses(currentStatus: string): OrderStatus[] {
    return this.transitions[currentStatus] ?? [];
  }

  onStatusSelectionChange(orderId: number, status: string): void {
    this.selectedStatuses.update(current => ({
      ...current,
      [orderId]: status
    }));
  }

  updateStatus(order: AdminOrder, status: string): void {
    const nextStatus = this.availableStatuses(order.status)
      .find(candidate => candidate === status);

    if (!nextStatus) {
      this.errorMessage.set('Select an allowed next order status.');
      return;
    }

    if (
      nextStatus === 'Cancelled' &&
      !window.confirm(`Cancel order #${order.orderId}? Stock will be restored and any successful payment refunded.`)
    ) {
      return;
    }

    this.updatingOrderId.set(order.orderId);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.orderService.updateStatusForAdmin(
      order.orderId,
      nextStatus
    ).subscribe({
      next: updatedOrder => {
        this.orders.update(orders => orders.map(existing =>
          existing.orderId === updatedOrder.orderId
            ? updatedOrder
            : existing
        ));
        this.selectedStatuses.update(current => {
          const next = { ...current };
          delete next[order.orderId];
          return next;
        });
        if (this.selectedOrder()?.orderId === updatedOrder.orderId) {
          this.selectedOrder.set(updatedOrder);
        }
        this.successMessage.set(`Order #${order.orderId} updated to ${nextStatus}.`);
        this.updatingOrderId.set(null);
      },
      error: error => {
        console.error('Admin order status update failed:', error);
        this.errorMessage.set(getHttpErrorMessage(
          error,
          'Unable to update order status.'
        ));
        this.updatingOrderId.set(null);
      }
    });
  }

  toggleDetails(orderId: number): void {
    if (this.selectedOrder()?.orderId === orderId) {
      this.selectedOrder.set(null);
      return;
    }

    this.detailsLoadingId.set(orderId);
    this.errorMessage.set(null);

    this.orderService.getForAdmin(orderId).subscribe({
      next: order => {
        this.selectedOrder.set(order);
        this.detailsLoadingId.set(null);
      },
      error: error => {
        console.error('Admin order details loading failed:', error);
        this.errorMessage.set(getHttpErrorMessage(
          error,
          'Unable to load order details.'
        ));
        this.detailsLoadingId.set(null);
      }
    });
  }
}
