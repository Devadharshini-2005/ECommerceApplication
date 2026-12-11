import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { CategoryService } from '../../../core/services/category.service';
import { Category } from '../../../models/category.model';
import { CustomerCategories } from './customer-categories';

describe('CustomerCategories', () => {
  let component: CustomerCategories;
  let fixture: ComponentFixture<CustomerCategories>;
  let categoryService: { getAll: ReturnType<typeof vi.fn> };
  const category: Category = {
    categoryId: 2,
    categoryName: 'Kitchen',
    description: 'Kitchenware'
  };

  beforeEach(async () => {
    categoryService = { getAll: vi.fn(() => of([category])) };
    await TestBed.configureTestingModule({
      imports: [CustomerCategories],
      providers: [
        { provide: CategoryService, useValue: categoryService },
        provideRouter([])
      ]
    }).compileComponents();
    fixture = TestBed.createComponent(CustomerCategories);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads and displays categories', () => {
    expect(component.categories).toEqual([category]);
    expect(component.isLoading).toBe(false);
    expect(component.errorMessage).toBe('');
    expect(fixture.nativeElement.textContent).toContain('Kitchen');
    expect(
      fixture.nativeElement.querySelector('.category-link').getAttribute('href')
    ).toBe('/customer/products?categoryId=2');
  });

  it('supports an empty category list', () => {
    categoryService.getAll.mockReturnValueOnce(of([]));
    component.loadCategories();
    expect(component.categories).toEqual([]);
    expect(component.isLoading).toBe(false);
  });

  it('shows an error and exits the loading state when loading fails', () => {
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    categoryService.getAll.mockReturnValueOnce(throwError(() => new Error('offline')));
    component.loadCategories();

    expect(component.errorMessage)
      .toBe('Unable to load categories. Please try again.');
    expect(component.isLoading).toBe(false);
    errorSpy.mockRestore();
  });
});
