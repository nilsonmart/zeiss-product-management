import { Component, effect, inject, input, output } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  CreateProductRequest,
  ProductDto,
  UpdateProductRequest,
} from '../../models/product.model';

function notBlank(control: AbstractControl<string>): { required: true } | null {
  return control.value.trim().length === 0 ? { required: true } : null;
}

@Component({
  selector: 'app-product-form',
  imports: [ReactiveFormsModule],
  templateUrl: './product-form.html',
  styleUrl: './product-form.css',
})
export class ProductForm {
  private readonly fb = inject(FormBuilder);

  readonly mode = input<'create' | 'edit'>('create');
  readonly product = input<ProductDto | null>(null);
  readonly submitting = input(false);

  readonly createSubmitted = output<CreateProductRequest>();
  readonly updateSubmitted = output<UpdateProductRequest>();
  readonly cancelled = output<void>();

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, notBlank, Validators.maxLength(150)]],
    description: ['', [Validators.maxLength(500)]],
    price: [0, [Validators.required, Validators.min(0.01)]],
    stock: [0, [Validators.required, Validators.min(0)]],
  });

  constructor() {
    effect(() => {
      const product = this.product();
      if (!product) {
        return;
      }

      this.form.patchValue({
        name: product.name,
        description: product.description ?? '',
        price: product.price,
        stock: product.stock,
      });
    });
  }

  onSubmit(): void {
    if (this.submitting()) {
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const description = value.description.trim() || null;

    if (this.mode() === 'create') {
      this.createSubmitted.emit({
        name: value.name.trim(),
        description,
        price: value.price,
        stock: value.stock,
      });
      return;
    }

    this.updateSubmitted.emit({
      name: value.name.trim(),
      description,
      price: value.price,
    });
  }
}
