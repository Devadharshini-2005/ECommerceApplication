
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ProductService } from '../../../core/services/product.service';
import { CategoryService } from '../../../core/services/category.service';
import { Product, ProductRequest } from '../../../models/product.model';
import { Category } from '../../../models/category.model';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);

  products: Product[] = [];
  categories: Category[] = [];

  form: ProductRequest = {
    productName: '',
    description: '',
    price: 0,
    stockQuantity: 0,
    isActive: true,
    categoryId: 0
  };

  editingId: number | null = null;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

  loadProducts(): void {
    this.productService.getAll().subscribe({
      next: data => this.products = data,
      error: () => this.errorMessage = 'Unable to load products.'
    });
  }

  loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: data => this.categories = data,
      error: () => this.errorMessage = 'Unable to load categories.'
    });
  }

  save(): void {
    this.errorMessage = '';
    this.successMessage = '';

    const request = this.editingId === null
      ? this.productService.create(this.form)
      : this.productService.update(this.editingId, this.form);

    request.subscribe({
      next: () => {
        this.successMessage = 'Product saved successfully.';
        this.resetForm();
        this.loadProducts();
      },
      error: err => {
        this.errorMessage =
          err.error?.message ?? 'Unable to save product.';
      }
    });
  }

  edit(product: Product): void {
    this.editingId = product.productId;
    this.form = {
      productName: product.productName,
      description: product.description ?? '',
      price: product.price,
      stockQuantity: product.stockQuantity,
      isActive: product.isActive,
      categoryId: product.categoryId
    };
  }

  delete(id: number): void {
    if (!confirm('Are you sure you want to delete this product?')) return;

    this.productService.delete(id).subscribe({
      next: () => {
        this.successMessage = 'Product deleted.';
        this.loadProducts();
      },
      error: () => this.errorMessage = 'Unable to delete product.'
    });
  }

  resetForm(): void {
    this.editingId = null;
    this.form = {
      productName: '',
      description: '',
      price: 0,
      stockQuantity: 0,
      isActive: true,
      categoryId: 0
    };
  }
}
