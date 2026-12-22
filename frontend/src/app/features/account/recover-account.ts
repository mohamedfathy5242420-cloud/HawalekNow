import { Component, inject, signal } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { recoveryForm } from './account-forms';
import { IdentityApi } from './identity-api';
import { ActionMessage } from './action-message';
import { ActionState } from './action-state';
import { Field } from './field';
import { MailFields } from './mail-fields';
import { CodeWait } from './code-wait';

@Component({
  selector: 'app-recover-account',
  imports: [ReactiveFormsModule, RouterLink, Field, MailFields, ActionMessage],
  styleUrl: 'account.scss',
  templateUrl: 'recover-account.html',
})
export class RecoverAccount extends ActionState {
  private api = inject(IdentityApi);
  readonly wait = new CodeWait();
  readonly form = recoveryForm('Customer');
  readonly sent = signal(false);
  readonly complete = signal(false);
  readonly showCode = signal(false);
  request() {
    if (this.wait.seconds() || !this.valid(this.form.controls.email)) return;
    const { accountType, email } = this.form.getRawValue();
    this.form.controls.code.reset();
    this.sent.set(false);
    this.run(this.api.requestRecovery({ accountType, email }), () => {
      this.wait.start();
      this.showCode.set(true);
      this.sent.set(true);
    });
  }
  submit() {
    if (!this.showCode()) return this.request();
    if (!this.valid(this.form)) return;
    this.run(
      this.api.recover(this.form.getRawValue()),
      () => {
        this.form.reset();
        this.complete.set(true);
      },
      this.locale.text().invalidCode,
    );
  }
}
