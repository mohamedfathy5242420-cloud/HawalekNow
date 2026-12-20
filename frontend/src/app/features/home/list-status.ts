import { isPlatformBrowser } from '@angular/common';
import { Component, PLATFORM_ID, inject, input, output, computed } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { of, switchMap, timer, map, takeWhile } from 'rxjs';
import { Locale } from '../../core/locale';
import { Feedback } from '../../shared/feedback';
import { OptionList } from './option-list';

@Component({
  selector: 'app-list-status',
  imports: [Feedback],
  template: `
    @let t = locale.text();
    @if (list().loading()) {
      <app-feedback [message]="t.loading" [loading]="true" />
    } @else if (list().error(); as failure) {
      <app-feedback
        [message]="t[failure.message]"
        [action]="seconds() ? t.retry + ' (' + seconds() + ' ' + t.seconds + ')' : t.retry"
        [disabled]="seconds() > 0"
        (retry)="retry.emit()"
      />
    } @else if (!list().items().length) {
      <app-feedback [message]="empty() || t.empty" />
    }
  `,
})
export class ListStatus {
  readonly locale = inject(Locale);
  readonly list = input.required<OptionList>();
  readonly empty = input('');
  readonly retry = output<void>();
  private readonly browser = isPlatformBrowser(inject(PLATFORM_ID));
  private readonly retryAt = computed(() => this.list().error()?.retryAt ?? 0);
  readonly seconds = toSignal(
    toObservable(this.retryAt).pipe(
      switchMap((until) =>
        this.browser && until > Date.now()
          ? timer(0, 1000).pipe(
              map(() => Math.max(0, Math.ceil((until - Date.now()) / 1000))),
              takeWhile((n) => n > 0, true),
            )
          : of(0),
      ),
    ),
    { initialValue: 0 },
  );
}
