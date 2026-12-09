import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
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

  getCart(): Observable<Cart> {
    return this.http.get<Cart>(this.apiUrl);
  }

  addToCart(data: AddToCartRequest): Observable<Cart> {
    return this.http.post<Cart>(this.apiUrl, data);
  }

  updateCartItem(
    cartItemId: number,
    data: UpdateCartItemRequest
  ): Observable<Cart> {
    return this.http.put<Cart>(
      `${this.apiUrl}/items/${cartItemId}`,
      data
    );
  }

  removeCartItem(cartItemId: number): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/items/${cartItemId}`
    );
  }
}