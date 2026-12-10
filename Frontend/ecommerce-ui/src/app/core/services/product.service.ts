
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Product, ProductRequest } from '../../models/product.model';
import {
  ProductSearchRequest,
  ProductSearchResponse
} from '../../models/product.model';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiBaseUrl}/products`;

  getAll(): Observable<Product[]> {
    return this.http.get<Product[]>(this.apiUrl);
  }

  getById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.apiUrl}/${id}`);
  }

  create(data: ProductRequest): Observable<Product> {
    return this.http.post<Product>(this.apiUrl, data);
  }

  update(id: number, data: ProductRequest): Observable<Product> {
    return this.http.put<Product>(`${this.apiUrl}/${id}`, data);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  search(request: ProductSearchRequest): Observable<ProductSearchResponse> {
  let params = new HttpParams();

  if (request.searchTerm) {
    params = params.set('SearchTerm', request.searchTerm);
  }

  if (request.categoryId != null) {
    params = params.set('CategoryId', request.categoryId);
  }

  if (request.minPrice != null) {
    params = params.set('MinPrice', request.minPrice);
  }

  if (request.maxPrice != null) {
    params = params.set('MaxPrice', request.maxPrice);
  }

  params = params
    .set('SortBy', request.sortBy ?? 'name')
    .set('SortOrder', request.sortOrder ?? 'asc')
    .set('PageNumber', request.pageNumber ?? 1)
    .set('PageSize', request.pageSize ?? 10);

  return this.http.get<ProductSearchResponse>(
    `${this.apiUrl}/search`,
    { params }
  );
}

}
