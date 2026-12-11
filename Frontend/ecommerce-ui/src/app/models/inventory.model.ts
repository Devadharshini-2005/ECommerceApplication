export type InventoryMovementType =
  | 'StockIn'
  | 'StockOut'
  | 'Adjustment';

export interface Inventory {
  inventoryId: number;
  productId: number;
  productName: string;
  quantityChanged: number;
  stockAfter: number;
  movementType: InventoryMovementType;
  notes?: string;
  createdAt: string;
}

export interface StockAdjustmentRequest {
  productId: number;
  quantityChanged: number;
  movementType: InventoryMovementType;
  notes?: string;
}