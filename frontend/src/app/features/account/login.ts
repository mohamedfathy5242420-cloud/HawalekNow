import { destination } from './destination';
import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { loginForm } from './account-forms';
import { Field } from './field';
import { ActionMessage } from './action-message';
import { ActionState } from './action-state';
import { IdentityApi } from './identity-api';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink, Field, ActionMessage],
  templateUrl: 'login.html',
  styleUrl: 'account.scss',
})
export class Login extends ActionState {
  private api = inject(IdentityApi);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  readonly admin = !!this.route.snapshot.data['admin'];
  readonly registrationReceived =
    !this.admin && this.route.snapshot.queryParamMap.get('registration') === 'received';
  readonly form = loginForm(this.admin ? 'Admin' : 'Customer');
  submit() {
    if (!this.valid(this.form)) return;
    this.run(
      this.api.login(this.form.getRawValue()),
      () => {
        this.form.reset();
        void this.router.navigateByUrl(
          destination(
            this.locale.lang(),
            this.admin,
            this.route.snapshot.queryParamMap.get('returnTo'),
          ),
          { replaceUrl: true },
        );
      },
      this.locale.text().loginRefused,
    );
  }
}
