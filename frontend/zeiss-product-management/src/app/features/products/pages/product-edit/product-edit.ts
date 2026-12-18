import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ApiError } from '../../../../core/models/api-error.model';
import { ErrorMessage } from '../../../../shared/components/error-message/error-message';
import { LoadingSpinner } from '../../../../shared/components/loading-spinner/loading-spinner';
import { ProductForm } from '../../components/product-form/product-form';
import { ProductDto, UpdateProductRequest } from '../../models/product.model';
import { ProductApiService } from '../../services/product-api.service';

@Component({
  selector: 'app-product-edit',
  imports: [RouterLink, ProductForm, LoadingSpinner, ErrorMessage],
  templateUrl: './product-edit.html',
  styleUrl: './product-edit.css',
})
export class ProductEdit implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly productApi = inject(ProductApiService);

  readonly product = signal<ProductDto | null>(null);
  readonly loading = signal(true);
  readonly submitting = signal(false);
  readonly error = signal<string | null>(null);

  private productId = 0;

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!Number.isInteger(id) || id <= 0) {
      this.loading.set(false);
      this.error.set('Invalid product id.');
      return;
    }

    this.productId = id;
    this.productApi.getById(id).subscribe({
      next: (product) => {
        this.product.set(product);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        this.loading.set(false);
        this.error.set(err instanceof ApiError ? err.message : 'Failed to load product.');
      },
    });
  }

  onUpdate(request: UpdateProductRequest): void {
    if (this.submitting()) {
      return;
    }

    this.submitting.set(true);
    this.error.set(null);

    this.productApi.update(this.productId, request).subscribe({
      next: () => {
        this.submitting.set(false);
        void this.router.navigate(['/products', this.productId]);
      },
      error: (err: unknown) => {
        this.submitting.set(false);
        this.error.set(err instanceof ApiError ? err.message : 'Failed to update product.');
      },
    });
  }

  onCancel(): void {
    void this.router.navigate(['/products', this.productId]);
  }

  clearError(): void {
    this.error.set(null);
  }
}
