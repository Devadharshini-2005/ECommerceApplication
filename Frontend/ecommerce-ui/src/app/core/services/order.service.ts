
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  AdminOrder,
  CheckoutRequest,
  Order,
  OrderStatus
} from '../../models/order.model';

@Injectable({
  providedIn: 'root'
})
export class OrderService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiBaseUrl}/orders`;
  private readonly adminApiUrl = `${environment.apiBaseUrl}/admin/orders`;

  // Place a new order.
  checkout(request: CheckoutRequest): Observable<Order> {
    return this.http.post<Order>(
      `${this.apiUrl}/checkout`,
      request
    );
  }

  // Get all orders belonging to the logged-in customer.
  getOrderHistory(): Observable<Order[]> {
    return this.http.get<Order[]>(this.apiUrl);
  }

  // Get a specific order.
  getOrderById(orderId: number): Observable<Order> {
    return this.http.get<Order>(
      `${this.apiUrl}/${orderId}`
    );
  }

  // Cancel an existing order.
  cancelOrder(orderId: number): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(
      `${this.apiUrl}/${orderId}/cancel`,
      {}
    );
  }

  getAllForAdmin(): Observable<AdminOrder[]> {
    return this.http.get<AdminOrder[]>(this.adminApiUrl);
  }

  getForAdmin(orderId: number): Observable<AdminOrder> {
    return this.http.get<AdminOrder>(
      `${this.adminApiUrl}/${orderId}`
    );
  }

  updateStatusForAdmin(
    orderId: number,
    status: OrderStatus
  ): Observable<AdminOrder> {
    return this.http.put<AdminOrder>(
      `${this.adminApiUrl}/${orderId}/status`,
      { status }
    );
  }
}
