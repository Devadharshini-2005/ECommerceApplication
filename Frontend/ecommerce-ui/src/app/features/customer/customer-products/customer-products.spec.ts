
import { ComponentFixture, TestBed } from '@angular/core/testing';
import {
  ActivatedRoute,
  convertToParamMap,
  provideRouter
} from '@angular/router';

import { BehaviorSubject, of, throwError } from 'rxjs';

import {
  afterEach,
  beforeEach,
  describe,
  expect,
  it,
  vi
} from 'vitest';

import { ProductService } from '../../../core/services/product.service';
import { CartService } from '../../../core/services/cart.service';

import {
  Product,
  ProductSearchResponse
} from '../../../models/product.model';

import { CustomerProducts } from './customer-products';

describe('CustomerProducts', () => {

  let component: CustomerProducts;
  let fixture: ComponentFixture<CustomerProducts>;

  let productService: {
    search: ReturnType<typeof vi.fn>;
  };

  let cartService: {
    addToCart: ReturnType<typeof vi.fn>;
  };

  let routeParams: BehaviorSubject<
    ReturnType<typeof convertToParamMap>
  >;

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

  const searchResponse: ProductSearchResponse = {
    products: inventory,
    totalCount: 3,
    pageNumber: 1,
    pageSize: 10,
    totalPages: 1
  };

  beforeEach(async () => {

    vi.useFakeTimers();

    productService = {
      search: vi.fn((request) => {
        if (request.categoryId === 99) {
          return of({
            ...searchResponse,
            products: [],
            totalCount: 0,
            totalPages: 0
          });
        }

        if (request.categoryId === 2) {
          return of({
            ...searchResponse,
            products: inventory.filter(product => product.categoryId === 2),
            totalCount: 2
          });
        }

        return of(searchResponse);
      })
    };

    cartService = {
      addToCart: vi.fn(() => of(searchResponse as never))
    };

    routeParams = new BehaviorSubject(
      convertToParamMap({})
    );

    await TestBed.configureTestingModule({
      imports: [CustomerProducts],
      providers: [
        {
          provide: ProductService,
          useValue: productService
        },
        {
          provide: CartService,
          useValue: cartService
        },
        provideRouter([])
      ]
    }).compileComponents();

    Object.defineProperty(
      TestBed.inject(ActivatedRoute),
      'queryParamMap',
      {
        configurable: true,
        value: routeParams.asObservable()
      }
    );

    fixture = TestBed.createComponent(CustomerProducts);
    component = fixture.componentInstance;

    fixture.detectChanges();

    // Complete the 300 ms search debounce.
    await vi.advanceTimersByTimeAsync(300);
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('loads active products successfully', () => {

    expect(productService.search).toHaveBeenCalled();

    expect(component.allProducts).toHaveLength(2);

    expect(component.products).toEqual(
      component.allProducts
    );

    expect(component.isLoading).toBe(false);

    expect(component.selectedCategoryId).toBeNull();

  });

  it('filters products using the category query parameter', async () => {

    routeParams.next(
      convertToParamMap({ categoryId: '2' })
    );

    await vi.advanceTimersByTimeAsync(300);

    expect(component.selectedCategoryId).toBe(2);

    expect(component.products.map(
      product => product.productName
    )).toEqual(['Mug', 'Plate']);

    expect(component.selectedCategoryName).toBe('Kitchen');

  });

  it('handles categories without matching products', async () => {

    routeParams.next(
      convertToParamMap({ categoryId: '99' })
    );

    await vi.advanceTimersByTimeAsync(300);

    expect(component.products).toEqual([]);

    expect(component.selectedCategoryName)
      .toBe('Selected Category');

  });

  it('updates search term and resets pagination', async () => {

    component.pageNumber = 3;

    component.onSearchChange('Mug');

    expect(component.searchTerm).toBe('Mug');

    expect(component.pageNumber).toBe(1);

    await vi.advanceTimersByTimeAsync(300);

    expect(productService.search).toHaveBeenLastCalledWith(
      expect.objectContaining({
        searchTerm: 'Mug',
        pageNumber: 1
      })
    );

  });

  it('changes sorting and resets pagination', async () => {

    component.pageNumber = 2;

    component.onSortChange('price', 'desc');

    await vi.advanceTimersByTimeAsync(300);

    expect(component.sortBy).toBe('price');

    expect(component.sortOrder).toBe('desc');

    expect(component.pageNumber).toBe(1);

  });

  it('handles product search errors', async () => {

    const errorSpy = vi.spyOn(
      console,
      'error'
    ).mockImplementation(() => undefined);

    productService.search.mockReturnValueOnce(
      throwError(() => new Error('offline'))
    );

    component.onSearchChange('offline');
    component.loadProducts();

    await vi.advanceTimersByTimeAsync(300);

    expect(component.errorMessage)
      .toBe('Unable to load products. Please try again.');

    expect(component.isLoading).toBe(false);

    errorSpy.mockRestore();

  });

  it('adds a product to the cart successfully', () => {

    component.addToCart(1);

    expect(cartService.addToCart).toHaveBeenCalledWith({
      productId: 1,
      quantity: 1
    });

    expect(component.cartMessage)
      .toBe('Product added to cart successfully.');

    expect(component.addingProductId).toBeNull();

  });

});
