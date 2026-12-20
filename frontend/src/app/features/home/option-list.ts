import { signal } from '@angular/core';
import { Observable, Subscription } from 'rxjs';
import { ApiFailure } from '../../core/http/api-failure';
import { Option } from '../../core/option';

export class OptionList {
  readonly items = signal<Option[]>([]);
  readonly loading = signal(false);
  readonly error = signal<ApiFailure | null>(null);
  private current?: Subscription;

  clear() {
    this.current?.unsubscribe();
    this.items.set([]);
    this.error.set(null);
    this.loading.set(false);
  }

  load(source: Observable<Option[]>, ready?: (data: Option[]) => void) {
    if ((this.error()?.retryAt ?? 0) > Date.now()) return;
    this.clear();
    this.loading.set(true);
    this.current = source.subscribe({
      next: (options) => {
        this.items.set(options);
        this.loading.set(false);
        ready?.(options);
      },
      error: (problem) => {
        this.loading.set(false);
        this.error.set(problem instanceof ApiFailure ? problem : new ApiFailure(null));
      },
    });
  }
}
