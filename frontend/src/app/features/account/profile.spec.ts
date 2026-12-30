import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { expect, it, vi } from 'vitest';
import { IdentityApi } from './identity-api';
import { SessionView } from './private-routes';
import { Profile } from './profile';
import type { SessionActor } from './models/SessionActor';

function render(accountType: SessionActor['accountType']) {
  const details = {
    userId: 'customer-id',
    username: 'trial_customer',
    email: 'trial@example.test',
  };
  const customer = vi.fn(() => of(details));
  const merchant = vi.fn();
  TestBed.configureTestingModule({
    providers: [provideRouter([]), { provide: IdentityApi, useValue: { customer, merchant } }],
  });
  const actor: SessionActor = {
    userId: details.userId,
    sessionId: 'session-id',
    accountType,
    emailConfirmed: false,
  };
  TestBed.inject(SessionView).actor.set(actor);
  const fixture = TestBed.createComponent(Profile);
  fixture.detectChanges();
  const content: HTMLElement = fixture.nativeElement;
  return { actor, content, customer, details, merchant };
}

it('loads an active Customer profile from the API without changing the email claim', () => {
  const { actor, content, customer, details } = render('Customer');
  expect(customer).toHaveBeenCalledTimes(1);
  expect(actor.emailConfirmed).toBe(false);
  expect(content.querySelector('dd bdi[dir=ltr]')?.textContent).toContain(details.email);
  expect(content.querySelector('a[href$="/auth/confirm-email"]')).toBeNull();
  expect(content.querySelector('#unconfirmed')).toBeNull();
});

it('keeps the confirmation link for a Merchant with an unconfirmed email', () => {
  const { content, merchant } = render('Merchant');
  expect(merchant).not.toHaveBeenCalled();
  expect(content.querySelector('#unconfirmed')).not.toBeNull();
  expect(content.querySelector('a[href$="/auth/confirm-email"]')).not.toBeNull();
});
