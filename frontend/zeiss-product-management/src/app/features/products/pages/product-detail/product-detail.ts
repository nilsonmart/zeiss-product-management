import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ApiError } from '../../../../core/models/api-error.model';
import { ErrorMessage } from '../../../../shared/components/error-message/error-message';
import { LoadingSpinner } from '../../../../shared/components/loading-spinner/loading-spinner';
import { StockActions } from '../../components/stock-actions/stock-actions';
import { ProductDto } from '../../models/product.model';
import { ProductApiService } from '../../services/product-api.service';

@Component({
  selector: 'app-product-detail',
  imports: [RouterLink, CurrencyPipe, DatePipe, StockActions, LoadingSpinner, ErrorMessage],
  templateUrl: './product-detail.html',
  styleUrl: './product-detail.css',
})
export class ProductDetail implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly productApi = inject(ProductApiService);

  readonly product = signal<ProductDto | null>(null);
  readonly loading = signal(true);
  readonly stockBusy = signal(false);
  readonly deleting = signal(false);
  readonly error = signal<string | null>(null);
  readonly success = signal<string | null>(null);

  private productId = 0;

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!Number.isInteger(id) || id <= 0) {
      this.loading.set(false);
      this.error.set('Invalid product id.');
      return;
    }

    this.productId = id;
    this.loadProduct();
  }

  loadProduct(): void {
    this.loading.set(true);
    this.error.set(null);

    this.productApi.getById(this.productId).subscribe({
      next: (product) => {
        this.product.set(product);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        this.product.set(null);
        this.loading.set(false);
        this.error.set(err instanceof ApiError ? err.message : 'Failed to load product.');
      },
    });
  }

  onAddStock(quantity: number): void {
    this.adjustStock(
      () => this.productApi.addToStock(this.productId, quantity),
      'Stock increased successfully.',
    );
  }

  onDecrementStock(quantity: number): void {
    this.adjustStock(
      () => this.productApi.decrementStock(this.productId, quantity),
      'Stock decreased successfully.',
    );
  }

  onDelete(): void {
    if (this.deleting()) {
      return;
    }

    const confirmed = window.confirm('Delete this product? This action cannot be undone.');
    if (!confirmed) {
      return;
    }

    this.deleting.set(true);
    this.error.set(null);
    this.success.set(null);

    this.productApi.delete(this.productId).subscribe({
      next: () => {
        this.deleting.set(false);
        void this.router.navigate(['/products']);
      },
      error: (err: unknown) => {
        this.deleting.set(false);
        this.error.set(err instanceof ApiError ? err.message : 'Failed to delete product.');
      },
    });
  }

  clearError(): void {
    this.error.set(null);
  }

  private adjustStock(
    requestFactory: () => ReturnType<ProductApiService['addToStock']>,
    successMessage: string,
  ): void {
    if (this.stockBusy()) {
      return;
    }

    this.stockBusy.set(true);
    this.error.set(null);
    this.success.set(null);

    requestFactory().subscribe({
      next: (product) => {
        this.product.set(product);
        this.stockBusy.set(false);
        this.success.set(successMessage);
      },
      error: (err: unknown) => {
        this.stockBusy.set(false);
        this.error.set(err instanceof ApiError ? err.message : 'Stock adjustment failed.');
      },
    });
  }
}
