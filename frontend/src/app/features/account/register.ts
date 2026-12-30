import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { registrationForm } from './account-forms';
import { ActionState } from './action-state';
import { ActionMessage } from './action-message';
import { Field } from './field';
import { IdentityApi } from './identity-api';
import { MailStep } from './mail-step';
import { PublicType } from './models/account-type';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink, Field, ActionMessage],
  styleUrl: 'account.scss',
  templateUrl: 'register.html',
})
export class Register extends ActionState {
  private api = inject(IdentityApi);
  private router = inject(Router);
  private mail = inject(MailStep);
  readonly type: PublicType = inject(ActivatedRoute).snapshot.data['type'];
  readonly form = registrationForm();
  submit() {
    if (!this.valid(this.form)) return;
    const data = this.form.getRawValue();
    this.run(
      this.type === 'Customer' ? this.api.registerCustomer(data) : this.api.registerMerchant(data),
      () => {
        this.form.reset();
        if (this.type === 'Customer') {
          void this.router.navigate(['/', this.locale.lang(), 'auth', 'login'], {
            queryParams: { registration: 'received' },
          });
          return;
        }
        this.mail.set(data.email, this.type);
        void this.router.navigate(['/', this.locale.lang(), 'auth', 'confirm-email']);
      },
    );
  }
}
