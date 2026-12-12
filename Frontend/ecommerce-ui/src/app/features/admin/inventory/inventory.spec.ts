
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { of, throwError } from 'rxjs';

import { InventoryComponent } from './inventory';
import { InventoryService } from '../../../core/services/inventory.service';
import { ProductService } from '../../../core/services/product.service';

describe('InventoryComponent', () => {
  let component: InventoryComponent;
  let fixture: ComponentFixture<InventoryComponent>;

  const mockInventoryService = {
    getAllMovements: vi.fn(),
    getMovementsByProductId: vi.fn(),
    adjustStock: vi.fn()
  };

  const mockProductService = {
    getAll: vi.fn()
  };

  const mockProducts = [
    {
      productId: 1,
      productName: 'Laptop',
      description: 'Test laptop',
      price: 50000,
      stockQuantity: 20,
      categoryId: 1,
      categoryName: 'Electronics',
      isActive: true
    }
  ];

  const mockMovements = [
    {
      inventoryId: 1,
      productId: 1,
      productName: 'Laptop',
      quantityChanged: 10,
      stockAfter: 20,
      movementType: 'StockIn' as const,
      notes: 'Initial stock',
      createdAt: '2026-12-11T10:00:00Z'
    }
  ];

  beforeEach(async () => {
    vi.clearAllMocks();

    mockInventoryService.getAllMovements.mockReturnValue(
      of(mockMovements)
    );

    mockInventoryService.adjustStock.mockReturnValue(
      of(mockMovements[0])
    );

    mockProductService.getAll.mockReturnValue(
      of(mockProducts)
    );

    await TestBed.configureTestingModule({
      imports: [InventoryComponent],
      providers: [
        {
          provide: InventoryService,
          useValue: mockInventoryService
        },
        {
          provide: ProductService,
          useValue: mockProductService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(InventoryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load products on initialization', () => {
    expect(mockProductService.getAll).toHaveBeenCalled();
    expect(component.products()).toEqual(mockProducts);
  });

  it('should load inventory movements on initialization', () => {
    expect(mockInventoryService.getAllMovements).toHaveBeenCalled();
    expect(component.movements()).toEqual(mockMovements);
    expect(component.loading()).toBe(false);
  });

  it('should calculate total movements', () => {
    expect(component.totalMovements()).toBe(1);
  });

  it('should calculate stock in movements', () => {
    expect(component.stockInCount()).toBe(1);
  });

  it('should calculate stock out movements', () => {
    expect(component.stockOutCount()).toBe(0);
  });

  it('updates movement summaries when history changes', () => {
    component.movements.set([
      ...mockMovements,
      {
        ...mockMovements[0],
        inventoryId: 2,
        movementType: 'StockOut',
        quantityChanged: -2
      },
      {
        ...mockMovements[0],
        inventoryId: 3,
        movementType: 'Adjustment',
        quantityChanged: 1
      }
    ]);

    expect(component.totalMovements()).toBe(3);
    expect(component.stockInCount()).toBe(1);
    expect(component.stockOutCount()).toBe(1);
  });

  it('should reject stock adjustment without a product', () => {
    component.productId.set(null);

    component.adjustStock();

    expect(component.errorMessage()).toBe('Please select a product.');
    expect(mockInventoryService.adjustStock).not.toHaveBeenCalled();
  });

  it('should reject zero quantity for adjustment', () => {
    component.productId.set(1);
    component.movementType.set('Adjustment');
    component.quantity.set(0);

    component.adjustStock();

    expect(component.errorMessage()).toBe(
      'Adjustment quantity cannot be zero.'
    );

    expect(mockInventoryService.adjustStock).not.toHaveBeenCalled();
  });

  it('should reject fractional quantities and non-positive stock movements', () => {
    component.productId.set(1);
    component.quantity.set(1.5);
    component.adjustStock();
    expect(component.errorMessage()).toBe('Enter a valid whole number.');

    component.quantity.set(0);
    component.movementType.set('StockIn');
    component.adjustStock();
    expect(component.errorMessage()).toBe('Enter a positive quantity.');

    component.quantity.set(-2);
    component.movementType.set('StockOut');
    component.adjustStock();
    expect(component.errorMessage()).toBe('Enter a positive quantity.');
    expect(mockInventoryService.adjustStock).not.toHaveBeenCalled();
  });

  it('should send positive quantity for stock in', () => {
    component.productId.set(1);
    component.movementType.set('StockIn');
    component.quantity.set(10);

    component.adjustStock();

    expect(mockInventoryService.adjustStock).toHaveBeenCalledWith(
      expect.objectContaining({
        productId: 1,
        quantityChanged: 10,
        movementType: 'StockIn'
      })
    );
  });

  it('should send negative quantity for stock out', () => {
    component.productId.set(1);
    component.movementType.set('StockOut');
    component.quantity.set(5);

    component.adjustStock();

    expect(mockInventoryService.adjustStock).toHaveBeenCalledWith(
      expect.objectContaining({
        productId: 1,
        quantityChanged: -5,
        movementType: 'StockOut'
      })
    );
  });

  it('should preserve positive quantity for adjustment', () => {
    component.productId.set(1);
    component.movementType.set('Adjustment');
    component.quantity.set(8);

    component.adjustStock();

    expect(mockInventoryService.adjustStock).toHaveBeenCalledWith(
      expect.objectContaining({
        quantityChanged: 8,
        movementType: 'Adjustment'
      })
    );
  });

  it('should preserve negative quantity for adjustment', () => {
    component.productId.set(1);
    component.movementType.set('Adjustment');
    component.quantity.set(-3);

    component.adjustStock();

    expect(mockInventoryService.adjustStock).toHaveBeenCalledWith(
      expect.objectContaining({
        quantityChanged: -3,
        movementType: 'Adjustment'
      })
    );
  });

  it('should complete a stock adjustment and refresh movement history', () => {
    const callsBefore = mockInventoryService.getAllMovements.mock.calls.length;
    component.productId.set(1);
    component.quantity.set(4);
    component.notes.set('  Restock  ');

    component.adjustStock();

    expect(mockInventoryService.adjustStock).toHaveBeenCalledWith(
      expect.objectContaining({
        productId: 1,
        quantityChanged: 4,
        notes: 'Restock'
      })
    );
    expect(component.successMessage()).toBe('Inventory updated successfully.');
    expect(component.quantity()).toBe(1);
    expect(component.notes()).toBe('');
    expect(component.submitting()).toBe(false);
    expect(mockInventoryService.getAllMovements).toHaveBeenCalledTimes(
      callsBefore + 1
    );
  });

  it('should report stock adjustment failures and finish submitting', () => {
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    mockInventoryService.adjustStock.mockReturnValueOnce(
      throwError(() => ({
        status: 400,
        error: { message: 'Insufficient stock' }
      }))
    );
    component.productId.set(1);
    component.movementType.set('StockOut');
    component.quantity.set(3);

    component.adjustStock();

    expect(component.errorMessage()).toBe('Insufficient stock');
    expect(component.submitting()).toBe(false);
    errorSpy.mockRestore();
  });

  it('refreshes movement history on demand', () => {
    const callsBefore = mockInventoryService.getAllMovements.mock.calls.length;
    component.loadMovements();
    expect(mockInventoryService.getAllMovements).toHaveBeenCalledTimes(
      callsBefore + 1
    );
    expect(component.loading()).toBe(false);
  });

  it('should display an error when inventory loading fails', () => {
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    mockInventoryService.getAllMovements.mockReturnValue(
      throwError(() => ({
        status: 503,
        error: { message: 'Inventory API failed' }
      }))
    );

    component.loadMovements();

    expect(component.inventoryLoadError()).toBe(
      'The service encountered a problem. Please try again later.'
    );
    expect(component.loading()).toBe(false);
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain(
      'The service encountered a problem. Please try again later.'
    );
    expect(fixture.nativeElement.textContent)
      .not.toContain('No inventory movements found.');
    errorSpy.mockRestore();
  });

  it('should display an error when product loading fails', () => {
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    mockProductService.getAll.mockReturnValueOnce(
      throwError(() => new Error('offline'))
    );

    component.loadProducts();

    expect(component.errorMessage()).toBe('Unable to load products.');
    errorSpy.mockRestore();
  });
});
