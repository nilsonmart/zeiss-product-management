import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { ApiError } from '../../../../core/models/api-error.model';
import { ErrorMessage } from '../../../../shared/components/error-message/error-message';
import { ProductForm } from '../../components/product-form/product-form';
import { CreateProductRequest } from '../../models/product.model';
import { ProductApiService } from '../../services/product-api.service';

@Component({
  selector: 'app-product-create',
  imports: [RouterLink, ProductForm, ErrorMessage],
  templateUrl: './product-create.html',
  styleUrl: './product-create.css',
})
export class ProductCreate {
  private readonly productApi = inject(ProductApiService);
  private readonly router = inject(Router);

  readonly submitting = signal(false);
  readonly error = signal<string | null>(null);

  onCreate(request: CreateProductRequest): void {
    if (this.submitting()) {
      return;
    }

    this.submitting.set(true);
    this.error.set(null);

    this.productApi.create(request).subscribe({
      next: (product) => {
        this.submitting.set(false);
        void this.router.navigate(['/products', product.id]);
      },
      error: (err: unknown) => {
        this.submitting.set(false);
        this.error.set(err instanceof ApiError ? err.message : 'Failed to create product.');
      },
    });
  }

  onCancel(): void {
    void this.router.navigate(['/products']);
  }

  clearError(): void {
    this.error.set(null);
  }
}
