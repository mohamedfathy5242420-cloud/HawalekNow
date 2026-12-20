import { Component, input, output, effect } from '@angular/core';
import { ReactiveFormsModule, FormControl } from '@angular/forms';
import { Select } from 'primeng/select';
import { Option } from '../core/option';
@Component({
  selector: 'app-choice',
  imports: [ReactiveFormsModule, Select],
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
  `,
  template: `
    <label [for]="field()">{{ label() }}</label>
    <p-select
      [autofocus]="false"
      [pt]="{ dropdown: { 'aria-label': placeholder() } }"
      [inputId]="field()"
      [ariaLabel]="label()"
      [options]="options()"
      optionLabel="name"
      optionValue="id"
      [placeholder]="placeholder()"
      [formControl]="control"
      (onChange)="choose.emit($event.value)"
    />
  `,
})
export class Choice {
  readonly control = new FormControl<string | null>(null);
  constructor() {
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
