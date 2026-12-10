
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  Cart,
  AddToCartRequest,
  UpdateCartItemRequest
} from '../../models/cart.model';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiBaseUrl}/cart`;

  // Stores the latest cart state.
  private readonly cartSubject = new BehaviorSubject<Cart | null>(null);

  // Observable that other components can subscribe to.
  readonly cart$ = this.cartSubject.asObservable();

  // Get the customer's cart.
  getCart(): Observable<Cart> {
    return this.http.get<Cart>(this.apiUrl).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Add a product to the cart.
  addToCart(data: AddToCartRequest): Observable<Cart> {
    return this.http.post<Cart>(this.apiUrl, data).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Update the quantity of a cart item.
  updateCartItem(
    cartItemId: number,
    data: UpdateCartItemRequest
  ): Observable<Cart> {
    return this.http.put<Cart>(
      `${this.apiUrl}/items/${cartItemId}`,
      data
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Remove a product from the cart.
  removeCartItem(cartItemId: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/items/${cartItemId}`
    );
  }
}
