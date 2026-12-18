import { Component, inject, input, output } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

export interface NameSearchFilter {
  name: string;
}

export interface StockRangeFilter {
  min: number;
  max: number;
}

function notBlank(control: AbstractControl<string>): { required: true } | null {
  return control.value.trim().length === 0 ? { required: true } : null;
}

@Component({
  selector: 'app-product-filters',
  imports: [ReactiveFormsModule],
  templateUrl: './product-filters.html',
  styleUrl: './product-filters.css',
})
export class ProductFilters {
  private readonly fb = inject(FormBuilder);

  readonly disabled = input(false);
  readonly searchRequested = output<NameSearchFilter>();
  readonly stockFilterRequested = output<StockRangeFilter>();
  readonly resetRequested = output<void>();

  readonly searchForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, notBlank, Validators.maxLength(150)]],
  });

  readonly stockForm = this.fb.nonNullable.group({
    min: [0, [Validators.required, Validators.min(0)]],
    max: [100, [Validators.required, Validators.min(0)]],
  });

  onSearch(): void {
    if (this.disabled()) {
      return;
    }

    if (this.searchForm.invalid) {
      this.searchForm.markAllAsTouched();
      return;
    }

    this.searchRequested.emit({ name: this.searchForm.controls.name.value.trim() });
  }

  onStockFilter(): void {
    if (this.disabled()) {
      return;
    }

    if (this.stockForm.invalid) {
      this.stockForm.markAllAsTouched();
      return;
    }

    const { min, max } = this.stockForm.getRawValue();
    if (min > max) {
      this.stockForm.controls.max.setErrors({ range: true });
      return;
    }

    this.stockFilterRequested.emit({ min, max });
  }

  onReset(): void {
    this.searchForm.reset({ name: '' });
    this.stockForm.reset({ min: 0, max: 100 });
    this.resetRequested.emit();
  }
}
