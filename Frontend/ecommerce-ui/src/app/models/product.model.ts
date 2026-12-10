
export interface Product {
  productId: number;
  productName: string;
  description?: string | null;
  price: number;
  stockQuantity: number;
  isActive: boolean;
  categoryId: number;
  categoryName: string;
}

export interface ProductRequest {
  productName: string;
  description?: string | null;
  price: number;
  stockQuantity: number;
  isActive: boolean;
  categoryId: number;
}


export interface ProductSearchRequest {
  searchTerm?: string;
  categoryId?: number;
  minPrice?: number;
  maxPrice?: number;
  sortBy?: string;
  sortOrder?: string;
  pageNumber?: number;
  pageSize?: number;
}

export interface ProductSearchResponse {
  products: Product[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

