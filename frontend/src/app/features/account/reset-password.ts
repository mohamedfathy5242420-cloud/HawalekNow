import { Component, inject, signal } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { resetForm } from './account-forms';
import { MailStep } from './mail-step';
import { IdentityApi } from './identity-api';
import { ActionMessage } from './action-message';
import { ActionState } from './action-state';
import { Field } from './field';
import { MailFields } from './mail-fields';
import { CodeWait } from './code-wait';

@Component({
  selector: 'app-reset-password',
  imports: [ReactiveFormsModule, RouterLink, Field, MailFields, ActionMessage],
  styleUrl: 'account.scss',
  templateUrl: 'reset-password.html',
})
export class ResetPassword extends ActionState {
  private api = inject(IdentityApi);
  private entry = inject(MailStep).take();
  readonly sent = signal(!!this.entry);
  readonly wait = new CodeWait();
  readonly form = resetForm(this.entry?.accountType ?? 'Customer');
  readonly complete = signal(false);
  constructor() {
    super();
    if (this.entry) {
      this.form.controls.email.setValue(this.entry.email);
      this.wait.start(this.entry.sentAt);
    }
  }
  submit() {
    if (!this.valid(this.form)) return;
    this.run(
      this.api.reset(this.form.getRawValue()),
      () => {
        this.form.reset({ accountType: this.form.controls.accountType.value });
        this.complete.set(true);
      },
      this.locale.text().invalidCode,
    );
  }
  resend() {
    if (this.wait.seconds() || !this.valid(this.form.controls.email)) return;
    const { accountType, email } = this.form.getRawValue();
    this.form.controls.code.reset();
    this.sent.set(false);
    this.run(this.api.requestPassword({ accountType, email }), () => {
      this.sent.set(true);
      this.wait.start();
    });
  }
}
