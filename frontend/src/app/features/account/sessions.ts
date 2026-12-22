import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { IdentityApi } from './identity-api';
import { AccountSession } from './models/AccountSession';
import { ActionMessage } from './action-message';
import { ActionState } from './action-state';
import { SessionView } from './private-routes';

@Component({
  selector: 'app-sessions',
  templateUrl: 'sessions.html',
  styleUrl: 'account.scss',
  imports: [ActionMessage, RouterLink],
})
export class Sessions extends ActionState {
  private api = inject(IdentityApi);
  readonly view = inject(SessionView);
  readonly list = signal<AccountSession[]>([]);
  readonly selection = signal('');
  readonly revoked = signal(false);
  constructor() {
    super();
    if (this.view.actor()) this.run(this.api.sessions(), (items) => this.list.set(items));
  }
  time(value: string) {
    return new Date(value).toLocaleString(this.locale.lang() === 'ar' ? 'ar-EG' : 'en-GB', {
      dateStyle: 'medium',
      timeStyle: 'medium',
    });
  }
  active(s: AccountSession) {
    return (
      !s.revokedAt &&
      Date.parse(s.expiresAt) > Date.now() &&
      Date.parse(s.absoluteExpiresAt) > Date.now()
    );
  }
  revoke(item: AccountSession) {
    const actor = this.view.actor();
    if (!actor || item.isCurrent || this.selection() !== item.id) return;
    this.run(this.api.revoke(actor, item.id), () => {
      this.list.update((list) => list.filter((s) => s.id !== item.id));
      this.selection.set('');
      this.revoked.set(true);
    });
  }
}
