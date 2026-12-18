import { Component, inject, input, output } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-stock-actions',
  imports: [ReactiveFormsModule],
  templateUrl: './stock-actions.html',
  styleUrl: './stock-actions.css',
})
export class StockActions {
  private readonly fb = inject(FormBuilder);

  readonly busy = input(false);
  readonly addRequested = output<number>();
  readonly decrementRequested = output<number>();

  readonly form = this.fb.nonNullable.group({
    quantity: [1, [Validators.required, Validators.min(1)]],
  });

  onAdd(): void {
    if (this.busy()) {
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.addRequested.emit(this.form.controls.quantity.value);
  }

  onDecrement(): void {
    if (this.busy()) {
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.decrementRequested.emit(this.form.controls.quantity.value);
  }
}
