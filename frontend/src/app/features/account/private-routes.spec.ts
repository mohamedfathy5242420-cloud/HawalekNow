import { HttpErrorResponse, provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { of, throwError } from 'rxjs';
import { expect, it, vi } from 'vitest';
import { config } from '../../app.config';
import { ApiFailure } from '../../core/http/api-failure';
import { IdentityApi } from './identity-api';
import type { SessionActor } from './models/SessionActor';

it('rechecks the session when the open account page is requested again', async () => {
  const actor: SessionActor = {
    userId: 'customer-id',
    sessionId: 'session-id',
    accountType: 'Customer',
    emailConfirmed: false,
  };
  const me = vi.fn(() => of(actor));
  const customer = () => of({ userId: actor.userId, username: 'trial', email: 't@example.test' });
  TestBed.configureTestingModule({
    providers: [
      ...config.providers,
      provideHttpClient(),
      { provide: IdentityApi, useValue: { me, customer } },
    ],
  });
  const harness = await RouterTestingHarness.create('/ar/account');
  const router = TestBed.inject(Router);
  expect(router.url).toBe('/ar/account');
  me.mockReturnValue(throwError(() => new ApiFailure(new HttpErrorResponse({ status: 401 }))));
  await harness.navigateByUrl('/ar/account');
  expect(router.url).toBe('/ar/auth/login');
});
