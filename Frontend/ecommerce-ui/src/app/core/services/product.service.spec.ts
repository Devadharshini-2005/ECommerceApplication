import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { environment } from '../../../environments/environment';
import { ProductRequest } from '../../models/product.model';
import { ProductService } from './product.service';

describe('ProductService', () => {
  let service: ProductService;
  let http: HttpTestingController;
  const url = `${environment.apiBaseUrl}/products`;
  const product = {
    productId: 7,
    productName: 'Mug',
    description: 'Ceramic mug',
    price: 12.5,
    stockQuantity: 4,
    isActive: true,
    categoryId: 2,
    categoryName: 'Kitchen'
  };
  const request: ProductRequest = {
    productName: product.productName,
    description: product.description,
    price: product.price,
    stockQuantity: product.stockQuantity,
    isActive: product.isActive,
    categoryId: product.categoryId
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(ProductService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('gets products and a product by id', () => {
    service.getAll().subscribe(result => expect(result).toEqual([product]));
    http.expectOne({ method: 'GET', url }).flush([product]);

    service.getById(7).subscribe(result => expect(result).toEqual(product));
    http.expectOne({ method: 'GET', url: `${url}/7` }).flush(product);
  });

  it('sends create and update payloads', () => {
    service.create(request).subscribe(result => expect(result).toEqual(product));
    http.expectOne({ method: 'POST', url }).flush(product);

    service.update(7, request).subscribe(result => expect(result).toEqual(product));
    const update = http.expectOne({ method: 'PUT', url: `${url}/7` });
    expect(update.request.body).toEqual(request);
    update.flush(product);
  });

  it('deletes a product and propagates HTTP errors', () => {
    service.delete(7).subscribe();
    http.expectOne({ method: 'DELETE', url: `${url}/7` }).flush(null);

    let status: number | undefined;
    service.getAll().subscribe({ error: error => status = error.status });
    http.expectOne(url).flush('Unavailable', {
      status: 503,
      statusText: 'Service Unavailable'
    });
    expect(status).toBe(503);
  });
});
