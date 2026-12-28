import { DeleteAccount } from './delete-account';
import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { ActionState } from './action-state';
import { ActionMessage } from './action-message';
import { IdentityApi } from './identity-api';
import { SessionView } from './private-routes';
import { CustomerProfile } from './models/CustomerProfile';
import { MerchantAccount } from './models/MerchantAccount';

@Component({
  selector: 'app-profile',
  imports: [DeleteAccount, RouterLink, ActionMessage],
  templateUrl: 'profile.html',
  styleUrl: 'account.scss',
})
export class Profile extends ActionState {
  readonly session = inject(SessionView);
  private api = inject(IdentityApi);
  readonly customer = signal<CustomerProfile | null>(null);
  readonly merchant = signal<MerchantAccount | null>(null);
  readonly deleted = signal(false);
  readonly admin = signal(false);
  private router = inject(Router);
  readonly confirmAll = signal(false);
  logout(all: boolean) {
    const actor = this.session.actor();
    if (!actor || (all && !this.confirmAll())) return;
    this.run(this.api.logout(actor, all), () => {
      this.session.actor.set(null);
      void this.router.navigate(
        ['/', this.locale.lang(), actor.accountType === 'Admin' ? 'admin' : 'auth', 'login'],
        { replaceUrl: true },
      );
    });
  }
  constructor() {
    super();
    const actor = this.session.actor();
    if (!actor) return;
    if (actor.accountType === 'Customer') {
      this.run(this.api.customer(), (p) => {
        if (p.userId === actor.userId) this.customer.set(p);
      });
      return;
    }
    if (!actor.emailConfirmed) return;
    if (actor.accountType === 'Merchant')
      this.run(this.api.merchant(), (p) => this.merchant.set(p));
    if (actor.accountType === 'Admin')
      this.run(this.api.admin(), (p) => this.admin.set(p.sessionId === actor.sessionId));
  }
}
