
import {
  Component,
  OnInit,
  inject,
  signal,
  computed
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { InventoryService } from '../../../core/services/inventory.service';
import { ProductService } from '../../../core/services/product.service';
import { getHttpErrorMessage } from '../../../core/utils/http-error-message';

import {
  Inventory,
  InventoryMovementType,
  StockAdjustmentRequest
} from '../../../models/inventory.model';

import { Product } from '../../../models/product.model';

@Component({
  selector: 'app-admin-inventory',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './inventory.html',
  styleUrl: './inventory.css'
})
export class InventoryComponent implements OnInit {

  private readonly inventoryService = inject(InventoryService);
  private readonly productService = inject(ProductService);

  // State
  movements = signal<Inventory[]>([]);
  products = signal<Product[]>([]);

  loading = signal<boolean>(true);
  productsLoading = signal<boolean>(true);
  submitting = signal<boolean>(false);

  errorMessage = signal<string | null>(null);
  inventoryLoadError = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  // Form fields
  productId = signal<number | null>(null);
  quantity = signal<number>(1);
  movementType = signal<InventoryMovementType>('StockIn');
  notes = signal<string>('');

  // Computed values
  totalMovements = computed(() => this.movements().length);

  stockInCount = computed(() =>
    this.movements().filter(x => x.movementType === 'StockIn').length
  );

  stockOutCount = computed(() =>
    this.movements().filter(x => x.movementType === 'StockOut').length
  );

  ngOnInit(): void {
    this.loadProducts();
    this.loadMovements();
  }

  loadProducts(): void {
    this.productsLoading.set(true);

    this.productService.getAll().subscribe({
      next: (data) => {
        this.products.set(data);
        this.productsLoading.set(false);
      },
      error: (error) => {
        console.error('Product loading failed:', error);
        this.errorMessage.set(getHttpErrorMessage(
          error,
          'Unable to load products.'
        ));
        this.productsLoading.set(false);
      }
    });
  }

  loadMovements(): void {
    this.loading.set(true);
    this.inventoryLoadError.set(null);

    this.inventoryService.getAllMovements().subscribe({
      next: (data) => {
        this.movements.set(data);
        this.loading.set(false);
      },
      error: (error) => {
        console.error('Inventory loading failed:', error);

        this.inventoryLoadError.set(getHttpErrorMessage(
          error,
          'Unable to load inventory history.'
        ));
        this.loading.set(false);
      }
    });
  }

 
adjustStock(): void {
  this.successMessage.set(null);
  this.errorMessage.set(null);

  const selectedProductId = this.productId();
  const selectedQuantity = this.quantity();
  const selectedType = this.movementType();

  if (!selectedProductId || selectedProductId <= 0) {
    this.errorMessage.set('Please select a product.');
    return;
  }

  if (!Number.isInteger(selectedQuantity)) {
    this.errorMessage.set('Enter a valid whole number.');
    return;
  }

  if (selectedType === 'Adjustment' && selectedQuantity === 0) {
    this.errorMessage.set('Adjustment quantity cannot be zero.');
    return;
  }

  if (
    (selectedType === 'StockIn' || selectedType === 'StockOut') &&
    selectedQuantity <= 0
  ) {
    this.errorMessage.set('Enter a positive quantity.');
    return;
  }

  const quantityChanged =
    selectedType === 'StockOut'
      ? -selectedQuantity
      : selectedQuantity;

  const request: StockAdjustmentRequest = {
    productId: selectedProductId,
    quantityChanged,
    movementType: selectedType,
    notes: this.notes().trim() || undefined
  };

  this.submitting.set(true);

  this.inventoryService.adjustStock(request).subscribe({
    next: () => {
      this.successMessage.set('Inventory updated successfully.');
      this.quantity.set(1);
      this.notes.set('');
      this.submitting.set(false);
      this.loadMovements();
    },
    error: (error) => {
      console.error('Stock adjustment failed:', error);

      this.errorMessage.set(getHttpErrorMessage(
        error,
        'Unable to update inventory.'
      ));

      this.submitting.set(false);
    }
  });
}


  onProductChange(value: string): void {
    this.productId.set(value ? Number(value) : null);
  }

  onQuantityChange(value: string): void {
    this.quantity.set(Number(value));
  }

  onMovementTypeChange(value: string): void {
    if (
      value === 'StockIn' ||
      value === 'StockOut' ||
      value === 'Adjustment'
    ) {
      this.movementType.set(value);
    }
  }

  onNotesChange(value: string): void {
    this.notes.set(value);
  }
}
