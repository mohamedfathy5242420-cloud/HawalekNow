import { Component, input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { InputText } from 'primeng/inputtext';

@Component({
  selector: 'app-field',
  imports: [ReactiveFormsModule, InputText],
  template: `
    @let invalid = control().invalid && control().touched;
    <label [for]="name()">{{ label() }}</label>
    <input
      pInputText
      [id]="name()"
      [type]="kind()"
      [attr.autocomplete]="complete()"
      [formControl]="control()"
      dir="ltr"
      [attr.inputmode]="name() === 'code' ? 'numeric' : null"
      [attr.aria-invalid]="invalid"
      [attr.aria-describedby]="invalid || hint() ? name() + '-help' : null"
      required
    />
    @if (invalid || hint()) {
      <small [class.field-error]="invalid" [id]="name() + '-help'">{{ message() }}</small>
    }
  `,
})
export class Field {
  readonly control = input.required<FormControl<string>>();
  readonly name = input.required<string>();
  readonly label = input.required<string>();
  readonly complete = input('off');
  readonly kind = input('text');
  readonly message = input.required<string>();
  readonly hint = input(false);
}
