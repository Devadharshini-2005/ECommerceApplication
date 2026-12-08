
import { Component, OnInit, inject } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ProductService } from '../../../core/services/product.service';
import { Product } from '../../../models/product.model';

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

  products: Product[] = [];
  allProducts: Product[] = [];

  selectedCategoryId: number | null = null;
  selectedCategoryName = '';

  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.loadProducts();

    this.route.queryParamMap.subscribe(params => {
      const categoryId = params.get('categoryId');

      this.selectedCategoryId = categoryId
        ? Number(categoryId)
        : null;

      this.filterProducts();
    });
  }

  loadProducts(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.productService.getAll().subscribe({
      next: (data) => {
        this.allProducts = data.filter(product => product.isActive);
        this.filterProducts();
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading products:', error);
        this.errorMessage = 'Unable to load products. Please try again.';
        this.isLoading = false;
      }
    });
  }

  filterProducts(): void {
    if (this.selectedCategoryId === null) {
      this.products = [...this.allProducts];
      this.selectedCategoryName = '';
      return;
    }

    this.products = this.allProducts.filter(
      product => product.categoryId === this.selectedCategoryId
    );

    this.selectedCategoryName =
      this.products.length > 0
        ? this.products[0].categoryName
        : 'Selected Category';
  }
}
