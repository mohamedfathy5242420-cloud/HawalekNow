import { DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl } from '@angular/forms';
import { finalize, Observable } from 'rxjs';
import { ApiFailure } from '../../core/http/api-failure';
import { Locale } from '../../core/locale';

export class ActionState {
  readonly locale = inject(Locale);
  readonly pending = signal(false);
  readonly remaining = signal(0);
  readonly error = signal('');
  private readonly destroy = inject(DestroyRef);

  constructor() {
    const timer = setInterval(() => {
      if (this.remaining() > 0) this.remaining.update((n) => n - 1);
    }, 1000);
    this.destroy.onDestroy(() => clearInterval(timer));
  }
  valid(form: AbstractControl) {
    if (this.pending() || this.remaining()) return false;
    form.markAllAsTouched();
    this.error.set('');
    return form.valid;
  }
  run<T>(source: Observable<T>, success: (value: T) => void, rejection?: string) {
    if (this.pending() || this.remaining()) return;
    this.pending.set(true);
    this.error.set('');
    source
      .pipe(
        takeUntilDestroyed(this.destroy),
        finalize(() => this.pending.set(false)),
      )
      .subscribe({
        next: success,
        error: (reason: unknown) => {
          const t = this.locale.text();
          const failure = reason instanceof ApiFailure ? reason : new ApiFailure(null);
          this.remaining.set(Math.max(0, Math.ceil((failure.retryAt - Date.now()) / 1000)));
          if (failure.status === 400 || failure.status === 401)
            this.error.set(rejection ?? t.failedSubmit);
          else if (failure.message === 'unavailable') this.error.set(t.networkIssue);
          else this.error.set(t[failure.message]);
        },
      });
  }
}
