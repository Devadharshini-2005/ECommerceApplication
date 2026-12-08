import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { environment } from '../../../environments/environment';
import { ApiService } from './api.service';

describe('ApiService', () => {
  let service: ApiService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(ApiService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('checks API health at the configured endpoint', () => {
    const health = {
      apiStatus: 'Healthy',
      databaseStatus: 'Healthy',
      time: '2026-01-01T00:00:00Z'
    };

    service.checkHealth().subscribe(result => expect(result).toEqual(health));
    http.expectOne(`${environment.apiBaseUrl}/health`).flush(health);
  });
});
