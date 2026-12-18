import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiError } from '../../../../core/models/api-error.model';
import { ErrorMessage } from '../../../../shared/components/error-message/error-message';
import { LoadingSpinner } from '../../../../shared/components/loading-spinner/loading-spinner';
import {
  NameSearchFilter,
  ProductFilters,
  StockRangeFilter,
} from '../../components/product-filters/product-filters';
import { ProductDto } from '../../models/product.model';
import { ProductApiService } from '../../services/product-api.service';

@Component({
  selector: 'app-product-list',
  imports: [RouterLink, CurrencyPipe, DatePipe, ProductFilters, LoadingSpinner, ErrorMessage],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css',
})
export class ProductList implements OnInit {
  private readonly productApi = inject(ProductApiService);

  readonly products = signal<ProductDto[]>([]);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);
  readonly activeFilter = signal<string>('All products');
  private requestId = 0;

  ngOnInit(): void {
    this.loadAll();
  }

  loadAll(): void {
    this.activeFilter.set('All products');
    this.runListRequest(this.productApi.getAll());
  }

  onSearch(filter: NameSearchFilter): void {
    this.activeFilter.set(`Search: "${filter.name}"`);
    this.runListRequest(this.productApi.searchByName(filter.name));
  }

  onStockFilter(filter: StockRangeFilter): void {
    this.activeFilter.set(`Stock between ${filter.min} and ${filter.max}`);
    this.runListRequest(this.productApi.getByStockRange(filter.min, filter.max));
  }

  clearError(): void {
    this.error.set(null);
  }

  private runListRequest(request$: ReturnType<ProductApiService['getAll']>): void {
    const currentRequestId = ++this.requestId;
    this.loading.set(true);
    this.error.set(null);

    request$.subscribe({
      next: (products) => {
        if (currentRequestId !== this.requestId) {
          return;
        }

        this.products.set(products);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        if (currentRequestId !== this.requestId) {
          return;
        }

        this.products.set([]);
        this.loading.set(false);
        this.error.set(err instanceof ApiError ? err.message : 'Failed to load products.');
      },
    });
  }
}
