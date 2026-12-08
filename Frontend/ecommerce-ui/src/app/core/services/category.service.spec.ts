import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { environment } from '../../../environments/environment';
import { CategoryRequest } from '../../models/category.model';
import { CategoryService } from './category.service';

describe('CategoryService', () => {
  let service: CategoryService;
  let http: HttpTestingController;
  const url = `${environment.apiBaseUrl}/categories`;
  const category = {
    categoryId: 3,
    categoryName: 'Books',
    description: 'Printed books'
  };
  const request: CategoryRequest = {
    categoryName: category.categoryName,
    description: category.description
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(CategoryService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('gets categories and one category by id', () => {
    service.getAll().subscribe(result => expect(result).toEqual([category]));
    http.expectOne({ method: 'GET', url }).flush([category]);

    service.getById(3).subscribe(result => expect(result).toEqual(category));
    http.expectOne({ method: 'GET', url: `${url}/3` }).flush(category);
  });

  it('sends create and update payloads', () => {
    service.create(request).subscribe(result => expect(result).toEqual(category));
    const create = http.expectOne({ method: 'POST', url });
    expect(create.request.body).toEqual(request);
    create.flush(category);

    service.update(3, request).subscribe(result => expect(result).toEqual(category));
    const update = http.expectOne({ method: 'PUT', url: `${url}/3` });
    expect(update.request.body).toEqual(request);
    update.flush(category);
  });

  it('deletes a category and propagates HTTP errors', () => {
    service.delete(3).subscribe();
    http.expectOne({ method: 'DELETE', url: `${url}/3` }).flush(null);

    let status: number | undefined;
    service.getAll().subscribe({ error: error => status = error.status });
    http.expectOne(url).flush('Unavailable', {
      status: 503,
      statusText: 'Service Unavailable'
    });
    expect(status).toBe(503);
  });
});
