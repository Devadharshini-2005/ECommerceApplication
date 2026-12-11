import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { environment } from '../../../environments/environment';
import { DashboardSummary } from '../../models/dashboard-summary.model';
import { DashboardService } from './dashboard.service';

describe('DashboardService', () => {
  let service: DashboardService;
  let http: HttpTestingController;
  const url = `${environment.apiBaseUrl}/Dashboard/summary`;

  const summary: DashboardSummary = {
    totalProducts: 12,
    activeProducts: 10,
    totalCategories: 4,
    totalCustomers: 8,
    totalOrders: 20,
    pendingOrders: 3,
    lowStockProducts: 2,
    totalRevenue: 1250.5
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(DashboardService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('gets the dashboard summary from the summary endpoint', () => {
    let result: DashboardSummary | undefined;
    service.getSummary().subscribe(value => result = value);

    const request = http.expectOne(url);
    expect(request.request.method).toBe('GET');
    request.flush(summary);

    expect(result).toEqual(summary);
  });

  it('propagates dashboard API failures', () => {
    let status: number | undefined;
    service.getSummary().subscribe({
      error: error => status = error.status
    });
    http.expectOne(url).flush('Unavailable', {
      status: 503,
      statusText: 'Service Unavailable'
    });

    expect(status).toBe(503);
  });
});
