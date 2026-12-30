import { TestBed } from '@angular/core/testing';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { afterEach, expect, vi, it } from 'vitest';
import { firstValueFrom, of, throwError } from 'rxjs';
import { ApiFailure } from '../../core/http/api-failure';
import { PrivateReads } from './private-reads';

afterEach(() => localStorage.removeItem('hn-refresh-pending'));

function setup(status: number, ok = true) {
  let authorized = false;
  const fail = () => throwError(() => new ApiFailure(new HttpErrorResponse({ status })));
  const get = vi.fn(() => (authorized ? of('private') : fail()));
  const post = vi.fn(() => {
    authorized = ok;
    return ok ? of(null) : fail();
  });
  TestBed.configureTestingModule({ providers: [{ provide: HttpClient, useValue: { get, post } }] });
  const service = TestBed.inject(PrivateReads);
  return { get, post, read: () => firstValueFrom(service.get('/api/v1/identity/me')) };
}
it('joins simultaneous failed reads to a single rotation', async () => {
  const { post, read } = setup(401);
  expect(await Promise.all([read(), read(), read()])).toEqual(['private', 'private', 'private']);
  expect(post).toHaveBeenCalledTimes(1);
});
it('does not recurse after rejected rotation', async () => {
  const { post, read } = setup(401, false);
  await expect(read()).rejects.toMatchObject({ status: 401 });
  expect(post).toHaveBeenCalledTimes(1);
});
it('does not refresh authorization failures', async () => {
  const { post, read } = setup(403);
  await expect(read()).rejects.toMatchObject({ status: 403 });
  expect(post).not.toHaveBeenCalled();
});
it('requires fresh login after an uncertain rotation even on a later read', async () => {
  const { post, read } = setup(401, false);
  post.mockImplementationOnce(() => throwError(() => new ApiFailure(null)));
  await expect(read()).rejects.toMatchObject({ status: 0 });
  await expect(read()).rejects.toMatchObject({ status: 401 });
  expect(post).toHaveBeenCalledTimes(1);
  TestBed.inject(PrivateReads).clearRotationMarker();
  await expect(read()).rejects.toMatchObject({ status: 401 });
  expect(post).toHaveBeenCalledTimes(2);
});
