import { Component, computed, effect, inject, input, output } from '@angular/core';
import { ReactiveFormsModule, FormControl } from '@angular/forms';
import { FilterService } from 'primeng/api';
import { Select } from 'primeng/select';
import { Locale } from '../core/locale';
import { Option } from '../core/option';
import { matchesPlaceName } from './place-search';
@Component({
  selector: 'app-choice',
  imports: [ReactiveFormsModule, Select],
  providers: [FilterService],
  styles: `
    :host {
      display: grid;
      min-width: 0;
      gap: 0.55rem;
    }
    label {
      font-weight: 750;
    }
    p-select {
      min-width: 0;
      width: 100%;
      align-items: center;
      min-height: 3.35rem;
      border-radius: 0.85rem;
    }
    .count {
      display: block;
      padding: 0.45rem 1rem;
      border-top: 1px solid var(--line);
      color: #395b50;
      font-size: 0.875rem;
      font-weight: 650;
    }
  `,
  template: `
    <label [for]="field()">{{ label() }}</label>
    <p-select
      #list
      [autofocus]="false"
      [filter]="true"
      filterBy="name"
      [filterPlaceholder]="searchLabel()"
      [ariaFilterLabel]="searchLabel()"
      [resetFilterOnHide]="true"
      scrollHeight="min(18rem, 32dvh)"
      [pt]="{ dropdown: { 'aria-label': placeholder() } }"
      [inputId]="field()"
      [ariaLabel]="label()"
      [options]="options()"
      optionLabel="name"
      optionValue="id"
      [placeholder]="placeholder()"
      [formControl]="control"
      (onChange)="choose.emit($event.value)"
    >
      <ng-template #footer>
        <span class="count">{{ matchCount(list.visibleOptions().length) }}</span>
      </ng-template>
    </p-select>
  `,
})
export class Choice {
  readonly control = new FormControl<string | null>(null);
  private readonly locale = inject(Locale);
  readonly searchLabel = computed(() => this.locale.text().search.replace('{0}', this.label()));

  matchCount(visible: number) {
    return this.locale
      .text()
      .matchCount.replace('{0}', String(visible))
      .replace('{1}', String(this.options().length));
  }

  constructor() {
    // This component owns its FilterService. Do not change other PrimeNG searches.
    inject(FilterService).register('contains', matchesPlaceName);
    effect(() => {
      const silent = { emitEvent: false };
      if (this.options().length) {
        this.control.enable(silent);
      } else {
        this.control.disable(silent);
      }
      this.control.setValue(this.value(), silent);
    });
  }
  readonly field = input.required<string>();
  readonly label = input.required<string>();
  readonly options = input.required<Option[]>();
  readonly value = input.required<string | null>();
  readonly placeholder = input.required<string>();
  readonly choose = output<string>();
}
