
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  Inventory,
  StockAdjustmentRequest
} from '../../models/inventory.model';

@Injectable({
  providedIn: 'root'
})
export class InventoryService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiBaseUrl}/Inventory`;

  // Get all inventory movements.
  getAllMovements(): Observable<Inventory[]> {
    return this.http.get<Inventory[]>(this.apiUrl);
  }

  // Get inventory movements for a particular product.
  getMovementsByProductId(productId: number): Observable<Inventory[]> {
    return this.http.get<Inventory[]>(
      `${this.apiUrl}/product/${productId}`
    );
  }

  // Adjust product stock.
  adjustStock(request: StockAdjustmentRequest): Observable<Inventory> {
    return this.http.post<Inventory>(
      `${this.apiUrl}/adjust`,
      request
    );
  }
}
