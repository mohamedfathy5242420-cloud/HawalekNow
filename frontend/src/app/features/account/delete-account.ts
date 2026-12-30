import { Component, inject, input, output } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { deletionForm } from './account-forms';
import { IdentityApi } from './identity-api';
import { ActionMessage } from './action-message';
import { ActionState } from './action-state';
import { Field } from './field';
import { SessionActor } from './models/SessionActor';

@Component({
  selector: 'app-delete-account',
  imports: [ReactiveFormsModule, Field, ActionMessage],
  styleUrl: 'account.scss',
  styles: ':host{padding:0;background:none}',
  template: ` @let t = locale.text();
    @let c = form.controls;
    <details>
      <summary>{{ t.deleteAccount }}</summary>
      <p>{{ t.deleteWarning }}</p>
      <form [formGroup]="form" (ngSubmit)="submit()">
        <app-field
          name="password"
          kind="password"
          complete="current-password"
          [label]="t.currentPassword"
          [message]="t.badSecret"
          [control]="c.password"
        />
        <label class="opt-in"
          ><input type="checkbox" id="acknowledge" formControlName="acknowledge" />
          {{ t.acknowledge }}</label
        >
        @if (c.acknowledge.touched && c.acknowledge.invalid) {
          <small class="field-error">{{ t.badConsent }}</small>
        }
        <app-action-message [action]="this" />
        <button
          id="delete-account"
          type="submit"
          class="danger"
          [disabled]="pending() || remaining() > 0"
        >
          {{ t.deleteAccount }}
        </button>
      </form>
    </details>`,
})
export class DeleteAccount extends ActionState {
  private api = inject(IdentityApi);
  readonly form = deletionForm();
  readonly actor = input.required<SessionActor>();
  readonly removed = output<void>();
  submit() {
    if (this.actor().accountType === 'Admin' || !this.valid(this.form)) return;
    this.run(
      this.api.deleteAccount(this.actor(), { password: this.form.controls.password.value }),
      () => {
        this.form.reset();
        this.removed.emit();
      },
      this.locale.text().deleteError,
    );
  }
}
