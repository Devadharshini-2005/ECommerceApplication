import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { CategoryService } from '../../../core/services/category.service';
import { ProductService } from '../../../core/services/product.service';
import { Product } from '../../../models/product.model';
import { Products } from './products';

describe('Products', () => {
  let component: Products;
  let fixture: ComponentFixture<Products>;
  let products: {
    getAll: ReturnType<typeof vi.fn>;
    create: ReturnType<typeof vi.fn>;
    update: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };
  let categories: { getAll: ReturnType<typeof vi.fn> };

  const product: Product = {
    productId: 7,
    productName: 'Mug',
    description: 'Ceramic mug',
    price: 12.5,
    stockQuantity: 4,
    isActive: true,
    categoryId: 2,
    categoryName: 'Kitchen'
  };

  beforeEach(async () => {
    products = {
      getAll: vi.fn(() => of([product])),
      create: vi.fn(() => of(product)),
      update: vi.fn(() => of(product)),
      delete: vi.fn(() => of(undefined))
    };
    categories = { getAll: vi.fn(() => of([])) };
    await TestBed.configureTestingModule({
      imports: [Products],
      providers: [
        { provide: ProductService, useValue: products },
        { provide: CategoryService, useValue: categories }
      ]
    }).compileComponents();
    fixture = TestBed.createComponent(Products);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads products and categories on initialization', () => {
    expect(component.products).toEqual([product]);
    expect(component.categories).toEqual([]);
    expect(products.getAll).toHaveBeenCalledOnce();
    expect(categories.getAll).toHaveBeenCalledOnce();
    expect(fixture.nativeElement.textContent).toContain('Mug');
    expect(
      fixture.nativeElement.querySelector('form button[type="submit"]').disabled
    ).toBe(true);
  });

  it('renders empty and retryable product list states', () => {
    products.getAll.mockReturnValueOnce(of([]));
    component.loadProducts();
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('No products available.');

    products.getAll.mockReturnValueOnce(
      throwError(() => new Error('offline'))
    );
    component.loadProducts();
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Unable to load products.');
    expect(fixture.nativeElement.textContent).toContain('Try Again');
  });

  it('creates a product, resets the form, and reloads products', () => {
    component.form = {
      productName: 'New mug',
      description: 'Blue',
      price: 15,
      stockQuantity: 3,
      isActive: true,
      categoryId: 2
    };
    const request = component.form;

    component.save();

    expect(products.create).toHaveBeenCalledWith(request);
    expect(component.successMessage).toBe('Product saved successfully.');
    expect(component.editingId).toBeNull();
    expect(component.form.productName).toBe('');
    expect(products.getAll).toHaveBeenCalledTimes(2);
  });

  it('loads product values into the form and updates the selected product', () => {
    component.edit(product);
    expect(component.editingId).toBe(product.productId);
    expect(component.form.productName).toBe(product.productName);

    component.form.productName = 'Updated mug';
    const request = component.form;
    component.save();

    expect(products.update).toHaveBeenCalledWith(product.productId, request);
  });

  it('reports load, save, and delete failures', () => {
    products.getAll.mockReturnValueOnce(throwError(() => new Error('offline')));
    component.loadProducts();
    expect(component.productsErrorMessage).toBe('Unable to load products.');

    products.create.mockReturnValueOnce(throwError(() => ({
      status: 400,
      error: { message: 'Invalid product' }
    })));
    component.save();
    expect(component.errorMessage).toBe('Invalid product');

    vi.stubGlobal('confirm', vi.fn(() => true));
    products.delete.mockReturnValueOnce(throwError(() => new Error('offline')));
    component.delete(7);
    expect(component.errorMessage).toBe('Unable to delete product.');
    vi.unstubAllGlobals();
  });

  it('does not delete when confirmation is declined', () => {
    vi.stubGlobal('confirm', vi.fn(() => false));
    component.delete(7);
    expect(products.delete).not.toHaveBeenCalled();
    vi.unstubAllGlobals();
  });

  it('confirms successful deletion and reloads products', () => {
    vi.stubGlobal('confirm', vi.fn(() => true));
    component.delete(product.productId);

    expect(products.delete).toHaveBeenCalledWith(product.productId);
    expect(component.successMessage).toBe('Product deleted.');
    expect(products.getAll).toHaveBeenCalledTimes(2);
    vi.unstubAllGlobals();
  });
});
