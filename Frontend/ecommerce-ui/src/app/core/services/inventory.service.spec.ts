import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { environment } from '../../../environments/environment';
import { Inventory, StockAdjustmentRequest } from '../../models/inventory.model';
import { InventoryService } from './inventory.service';

describe('InventoryService', () => {
  let service: InventoryService;
  let http: HttpTestingController;
  const url = `${environment.apiBaseUrl}/Inventory`;
  const movement: Inventory = {
    inventoryId: 5,
    productId: 8,
    productName: 'Lamp',
    quantityChanged: -2,
    stockAfter: 6,
    movementType: 'StockOut',
    notes: 'Order fulfilled',
    createdAt: '2026-12-11T10:00:00Z'
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(InventoryService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('gets all movements from the inventory endpoint', () => {
    let result: Inventory[] | undefined;
    service.getAllMovements().subscribe(value => result = value);

    const request = http.expectOne(url);
    expect(request.request.method).toBe('GET');
    request.flush([movement]);
    expect(result).toEqual([movement]);
  });

  it('gets movements for a product from the product-specific endpoint', () => {
    let result: Inventory[] | undefined;
    service.getMovementsByProductId(8).subscribe(value => result = value);

    const request = http.expectOne(`${url}/product/8`);
    expect(request.request.method).toBe('GET');
    request.flush([movement]);
    expect(result).toEqual([movement]);
  });

  it('posts the stock adjustment request to the adjust endpoint', () => {
    const adjustment: StockAdjustmentRequest = {
      productId: 8,
      quantityChanged: 4,
      movementType: 'Adjustment',
      notes: 'Stock count'
    };
    let result: Inventory | undefined;
    service.adjustStock(adjustment).subscribe(value => result = value);

    const request = http.expectOne(`${url}/adjust`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(adjustment);
    request.flush(movement);
    expect(result).toEqual(movement);
  });

  it('propagates inventory API failures', () => {
    let status: number | undefined;
    service.getAllMovements().subscribe({
      error: error => status = error.status
    });
    http.expectOne(url).flush('Unavailable', {
      status: 503,
      statusText: 'Service Unavailable'
    });

    expect(status).toBe(503);
  });
});
