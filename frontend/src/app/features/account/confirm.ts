import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ReactiveFormsModule } from '@angular/forms';
import { confirmForm } from './account-forms';
import { IdentityApi } from './identity-api';
import { CodeWait } from './code-wait';
import { MailStep } from './mail-step';
import { Field } from './field';
import { ActionState } from './action-state';
import { ActionMessage } from './action-message';

@Component({
  selector: 'app-confirm',
  imports: [RouterLink, ReactiveFormsModule, Field, ActionMessage],
  styleUrl: 'account.scss',
  templateUrl: 'confirm.html',
})
export class Confirm extends ActionState {
  private api = inject(IdentityApi);
  private entry = inject(MailStep).take();
  readonly wait = new CodeWait();
  readonly form = confirmForm();
  readonly sent = signal(this.entry?.accountType === 'Merchant');
  readonly verified = signal(false);
  constructor() {
    super();
    if (this.entry?.accountType === 'Merchant') {
      this.form.controls.email.setValue(this.entry.email);
      this.wait.start(this.entry.sentAt);
    }
  }
  resend() {
    if (this.wait.seconds() || !this.valid(this.form.controls.email)) return;
    const { accountType, email } = this.form.getRawValue();
    this.form.controls.code.reset();
    this.sent.set(false);
    this.run(this.api.requestEmail({ accountType, email }), () => {
      this.wait.start();
      this.sent.set(true);
    });
  }
  submit() {
    if (!this.valid(this.form)) return;
    this.run(
      this.api.verifyEmail(this.form.getRawValue()),
      () => {
        this.form.reset();
        this.verified.set(true);
      },
      this.locale.text().invalidCode,
    );
  }
}
