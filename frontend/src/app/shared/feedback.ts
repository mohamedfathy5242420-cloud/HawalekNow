import { Component, input, output } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { Skeleton } from 'primeng/skeleton';

@Component({
  selector: 'app-feedback',
  imports: [ButtonModule, Skeleton],
  styles: `
    :host {
      display: block;
    }
    p {
      margin: 0.5rem 0;
      color: #415e54;
    }
    [role='alert'] {
      color: #872d22;
    }
    button {
      margin: 0.5rem;
    }
  `,
  template: ` @if (loading()) {
      <p role="status">{{ message() }}</p>
      <p-skeleton height="0.5rem" />
    } @else if (action()) {
      <p role="alert">
        {{ message() }}
        <button pButton type="button" size="small" [disabled]="disabled()" (click)="retry.emit()">
          {{ action() }}
        </button>
      </p>
    } @else {
      <p role="status">{{ message() }}</p>
    }`,
})
export class Feedback {
  readonly message = input.required<string>();
  readonly loading = input(false);
  readonly action = input('');
  readonly disabled = input(false);
  readonly retry = output<void>();
}
