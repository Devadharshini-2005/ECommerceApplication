import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { Home } from './home';
import { environment } from '../../../environments/environment';

describe('Home', () => {
  let fixture: ComponentFixture<Home>;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Home],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(Home);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('creates the component', () => {
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('shows API and database status from the health endpoint', () => {
    fixture.detectChanges();
    const request = httpMock.expectOne(`${environment.apiBaseUrl}/health`);
    expect(request.request.method).toBe('GET');
    request.flush({
      apiStatus: 'Running',
      databaseStatus: 'Connected',
      time: '2026-12-06T12:00:00Z'
    });
    fixture.detectChanges();

    expect(fixture.componentInstance.apiStatus).toBe('Running');
    expect(fixture.componentInstance.databaseStatus).toBe('Connected');
  });

  it('shows an error state when the API request fails', () => {
    fixture.detectChanges();
    const request = httpMock.expectOne(`${environment.apiBaseUrl}/health`);
    request.error(new ProgressEvent('network error'));
    fixture.detectChanges();

    expect(fixture.componentInstance.apiStatus).toBe('Unavailable');
    expect(fixture.componentInstance.errorMessage).toContain('Could not reach the API');
  });
});
