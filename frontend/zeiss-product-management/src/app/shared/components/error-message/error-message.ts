import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-error-message',
  templateUrl: './error-message.html',
  styleUrl: './error-message.css',
})
export class ErrorMessage {
  readonly message = input.required<string>();
  readonly dismissible = input(false);
  readonly dismissed = output<void>();
}
