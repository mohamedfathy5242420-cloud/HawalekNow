import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { requestForm } from './account-forms';
import { MailStep } from './mail-step';
import { IdentityApi } from './identity-api';
import { ActionMessage } from './action-message';
import { ActionState } from './action-state';
import { MailFields } from './mail-fields';

@Component({
  selector: 'app-forgot-password',
  imports: [ReactiveFormsModule, RouterLink, MailFields, ActionMessage],
  styleUrl: 'account.scss',
  template: ` @let t = locale.text();
    <section class="panel">
      <h1>{{ t.forgot }}</h1>
      <p>{{ t.resetHelp }}</p>
      <form [formGroup]="form" (ngSubmit)="submit()">
        <app-mail-fields
          [role]="form.controls.accountType"
          [email]="form.controls.email"
          [admin]="true"
        />
        <app-action-message [action]="this" />
        <button type="submit" [disabled]="pending() || remaining() > 0">{{ t.sendCode }}</button>
      </form>
      <div class="links">
        <a [routerLink]="['/', locale.lang(), 'auth', 'reset-password']">{{ t.haveCode }}</a>
      </div>
    </section>`,
})
export class ForgotPassword extends ActionState {
  private router = inject(Router);
  private mail = inject(MailStep);
  private api = inject(IdentityApi);
  readonly form = requestForm(
    inject(ActivatedRoute).snapshot.queryParamMap.get('admin') === '1' ? 'Admin' : 'Customer',
  );
  submit() {
    if (!this.valid(this.form)) return;
    const data = this.form.getRawValue();
    this.run(this.api.requestPassword(data), () => {
      this.mail.set(data.email, data.accountType);
      void this.router.navigate(['/', this.locale.lang(), 'auth', 'reset-password']);
    });
  }
}
