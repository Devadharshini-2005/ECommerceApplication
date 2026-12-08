import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { BehaviorSubject, of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { ProductService } from '../../../core/services/product.service';
import { Product } from '../../../models/product.model';
import { CustomerProducts } from './customer-products';

describe('CustomerProducts', () => {
  let component: CustomerProducts;
  let fixture: ComponentFixture<CustomerProducts>;
  let productService: { getAll: ReturnType<typeof vi.fn> };
  let routeParams: BehaviorSubject<ReturnType<typeof convertToParamMap>>;
  const inventory: Product[] = [
    {
      productId: 1,
      productName: 'Mug',
      description: 'Ceramic mug',
      price: 12.5,
      stockQuantity: 4,
      isActive: true,
      categoryId: 2,
      categoryName: 'Kitchen'
    },
    {
      productId: 2,
      productName: 'Plate',
      price: 8,
      stockQuantity: 0,
      isActive: true,
      categoryId: 2,
      categoryName: 'Kitchen'
    },
    {
      productId: 3,
      productName: 'Archived',
      price: 5,
      stockQuantity: 1,
      isActive: false,
      categoryId: 3,
      categoryName: 'Other'
    }
  ];

  beforeEach(async () => {
    productService = { getAll: vi.fn(() => of(inventory)) };
    routeParams = new BehaviorSubject(convertToParamMap({}));
    await TestBed.configureTestingModule({
      imports: [CustomerProducts],
      providers: [
        { provide: ProductService, useValue: productService },
        provideRouter([])
      ]
    }).compileComponents();
    Object.defineProperty(TestBed.inject(ActivatedRoute), 'queryParamMap', {
      configurable: true,
      value: routeParams.asObservable()
    });
    fixture = TestBed.createComponent(CustomerProducts);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads active products and starts with no category selected', () => {
    expect(component.allProducts).toHaveLength(2);
    expect(component.products).toEqual(component.allProducts);
    expect(component.isLoading).toBe(false);
    expect(component.selectedCategoryId).toBeNull();
  });

  it('filters by category and handles categories with no matching products', () => {
    component.selectedCategoryId = 2;
    component.filterProducts();
    expect(component.products.map(product => product.productName))
      .toEqual(['Mug', 'Plate']);
    expect(component.selectedCategoryName).toBe('Kitchen');

    component.selectedCategoryId = 99;
    component.filterProducts();
    expect(component.products).toEqual([]);
    expect(component.selectedCategoryName).toBe('Selected Category');
  });

  it('applies the category id from route query parameters', () => {
    routeParams.next(convertToParamMap({ categoryId: '2' }));

    expect(component.selectedCategoryId).toBe(2);
    expect(component.products.map(product => product.productName))
      .toEqual(['Mug', 'Plate']);
  });

  it('surfaces product loading errors', () => {
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    productService.getAll.mockReturnValueOnce(throwError(() => new Error('offline')));
    component.loadProducts();

    expect(component.errorMessage)
      .toBe('Unable to load products. Please try again.');
    expect(component.isLoading).toBe(false);
    errorSpy.mockRestore();
  });
});
