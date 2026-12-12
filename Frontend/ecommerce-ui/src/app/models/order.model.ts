
export interface CheckoutRequest {
  shippingFullName: string;
  phoneNumber: string;
  addressLine1: string;
  addressLine2?: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
  paymentMethod: 'UPI' | 'Card' | 'CashOnDelivery';
}

export interface OrderItem {
  orderItemId: number;
  productId: number;
  productName: string;
  unitPrice: number;
  quantity: number;
  subtotal: number;
}

export interface Order {
  orderId: number;
  orderDate: string;
  status: string;

  shippingFullName: string;
  phoneNumber: string;
  addressLine1: string;
  addressLine2?: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;

  subtotal: number;
  shippingFee: number;
  totalAmount: number;

  items: OrderItem[];

  paymentMethod: string;
  paymentStatus: string;
  transactionReference?: string;
}

export type OrderStatus =
  | 'Pending'
  | 'Confirmed'
  | 'Processing'
  | 'Shipped'
  | 'Delivered'
  | 'Cancelled';

export interface AdminOrder extends Order {
  customerName: string;
  customerEmail: string;
}
