import { TestBed } from '@angular/core/testing';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom, of } from 'rxjs';
import { it, expect, vi } from 'vitest';
import { IdentityApi } from './identity-api';
import { PrivateReads } from './private-reads';
const user = {
  userId: 'customer',
  sessionId: 'first',
  accountType: 'Customer' as const,
  emailConfirmed: true,
};
function setup(sessionId: string) {
  const remove = vi.fn(() => of(null));
  TestBed.configureTestingModule({
    providers: [
      { provide: HttpClient, useValue: { delete: remove } },
      { provide: PrivateReads, useValue: { get: () => of({ ...user, sessionId }) } },
    ],
  });
  return { api: TestBed.inject(IdentityApi), remove };
}
it('stops a destructive action if the signed-in session changed', async () => {
  const { api, remove } = setup('other');
  await expect(
    firstValueFrom(api.deleteAccount(user, { password: crypto.randomUUID() })),
  ).rejects.toMatchObject({ status: 409 });
  expect(remove).not.toHaveBeenCalled();
});
it('sends only the password body to delete the currently signed-in user', async () => {
  const { api, remove } = setup('first');
  const input = { password: crypto.randomUUID() };
  await firstValueFrom(api.deleteAccount(user, input));
  expect(remove).toHaveBeenCalledWith('/api/v1/identity/account', { body: input });
});
