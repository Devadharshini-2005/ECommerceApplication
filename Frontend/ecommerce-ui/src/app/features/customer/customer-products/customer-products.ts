
import {
  Component,
  OnInit,
  DestroyRef,
  inject
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { Subject, of } from 'rxjs';

import {
  debounceTime,
  distinctUntilChanged,
  switchMap,
  catchError,
  finalize,
  takeUntil
} from 'rxjs/operators';

import { ProductService } from '../../../core/services/product.service';
import { CartService } from '../../../core/services/cart.service';
import { getHttpErrorMessage } from '../../../core/utils/http-error-message';

import {
  Product,
  ProductSearchRequest
} from '../../../models/product.model';

@Component({
  selector: 'app-customer-products',
  standalone: true,
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './customer-products.html',
  styleUrl: './customer-products.css'
})
export class CustomerProducts implements OnInit {

  private readonly productService = inject(ProductService);
  private readonly route = inject(ActivatedRoute);
  private readonly cartService = inject(CartService);
  private readonly destroyRef = inject(DestroyRef);

  // Subject receives search requests.
  private readonly searchSubject = new Subject<ProductSearchRequest>();

  products: Product[] = [];
  allProducts: Product[] = [];

  addingProductId: number | null = null;

  cartMessage = '';
  cartError = '';

  selectedCategoryId: number | null = null;
  selectedCategoryName = '';

  searchTerm = '';

  pageNumber = 1;
  pageSize = 10;
  totalCount = 0;
  totalPages = 0;

  sortBy = 'name';
  sortOrder = 'asc';

  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {

    // Listen for search requests.
    this.searchSubject.pipe(

      debounceTime(300),

      distinctUntilChanged(
        (previous, current) =>
          JSON.stringify(previous) === JSON.stringify(current)
      ),

      switchMap(request => {

        this.isLoading = true;
        this.errorMessage = '';

        return this.productService.search(request).pipe(

          catchError(error => {
            console.error('Error searching products:', error);

            this.errorMessage = getHttpErrorMessage(
              error,
              'Unable to load products. Please try again.'
            );

            return of(null);
          }),

          finalize(() => {
            this.isLoading = false;
          })

        );
      }),

      takeUntilDestroyed(this.destroyRef)

    ).subscribe(result => {

      if (!result) {
        return;
      }

      this.allProducts = result.products.filter(
        product => product.isActive
      );

      this.products = this.allProducts;

      this.totalCount = result.totalCount;
      this.pageNumber = result.pageNumber;
      this.pageSize = result.pageSize;
      this.totalPages = result.totalPages;

      this.selectedCategoryName =
        this.selectedCategoryId !== null
          ? this.products[0]?.categoryName || 'Selected Category'
          : '';

    });

    // Listen for category navigation.
    this.route.queryParamMap.pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(params => {

      const categoryId = params.get('categoryId');

      this.selectedCategoryId = categoryId
        ? Number(categoryId)
        : null;

      this.pageNumber = 1;
      this.loadProducts();

    });

  }

  // Load products using the search API.
  loadProducts(): void {

    const request: ProductSearchRequest = {
      searchTerm: this.searchTerm.trim(),
      categoryId: this.selectedCategoryId ?? undefined,
      sortBy: this.sortBy,
      sortOrder: this.sortOrder,
      pageNumber: this.pageNumber,
      pageSize: this.pageSize
    };

    this.searchSubject.next(request);
  }

  // Handle search input.
  onSearchChange(value: string): void {

    this.searchTerm = value;
    this.pageNumber = 1;

    this.loadProducts();
  }

  // Change sorting.
  onSortChange(sortBy: string, sortOrder: string): void {

    this.sortBy = sortBy;
    this.sortOrder = sortOrder;
    this.pageNumber = 1;

    this.loadProducts();
  }

  // Change page.
  changePage(page: number): void {

    if (page < 1 || page > this.totalPages) {
      return;
    }

    this.pageNumber = page;
    this.loadProducts();
  }

  // Add product to cart.
  addToCart(productId: number): void {

    this.addingProductId = productId;
    this.cartMessage = '';
    this.cartError = '';

    this.cartService.addToCart({
      productId,
      quantity: 1
    }).subscribe({

      next: () => {
        this.cartMessage = 'Product added to cart successfully.';
        this.addingProductId = null;
      },

      error: error => {

        console.error('Error adding product to cart:', error);

        this.cartError = getHttpErrorMessage(
        error,
        'Unable to add product to cart. Please try again.'
        );

        this.addingProductId = null;
      }

    });
  }

}
