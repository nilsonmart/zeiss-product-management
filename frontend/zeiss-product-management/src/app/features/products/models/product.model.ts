export interface ProductDto {
  id: number;
  name: string;
  description: string | null;
  price: number;
  stock: number;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface CreateProductRequest {
  name: string;
  description?: string | null;
  price: number;
  stock: number;
}

export interface UpdateProductRequest {
  name: string;
  description?: string | null;
  price: number;
}
