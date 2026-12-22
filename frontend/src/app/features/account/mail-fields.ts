import { Component, inject, input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Locale } from '../../core/locale';
import { Field } from './field';
import { AccountType, PublicType } from './models/account-type';

@Component({
  selector: 'app-mail-fields',
  styleUrl: 'fields.scss',
  imports: [ReactiveFormsModule, Field],
  template: ` @let t = locale.text();
    <label for="accountType">{{ t.accountType }}</label>
    <select id="accountType" [formControl]="role()">
      <option value="Customer">{{ t.Customer }}</option>
      <option value="Merchant">{{ t.Merchant }}</option>
      @if (admin()) {
        <option value="Admin">{{ t.Admin }}</option>
      }
    </select>
    <app-field
      name="email"
      complete="email"
      kind="email"
      [control]="email()"
      [label]="t.email"
      [message]="t.badEmail"
    />`,
})
export class MailFields {
  readonly locale = inject(Locale);
  readonly role = input.required<FormControl<AccountType> | FormControl<PublicType>>();
  readonly email = input.required<FormControl<string>>();
  readonly admin = input(false);
}
