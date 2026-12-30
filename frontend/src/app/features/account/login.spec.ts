import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter } from '@angular/router';
import { it, expect, vi } from 'vitest';
import { Login } from './login';
import { IdentityApi } from './identity-api';
it('uses a fixed admin type and does not send invalid login data', () => {
  const login = vi.fn();
  TestBed.configureTestingModule({
    providers: [
      provideRouter([]),
      { provide: ActivatedRoute, useValue: { snapshot: { data: { admin: true } } } },
      { provide: IdentityApi, useValue: { login } },
    ],
  });
  const fixture = TestBed.createComponent(Login);
  expect(fixture.componentInstance.form.controls.accountType.value).toBe('Admin');
  fixture.componentInstance.submit();
  expect(login).not.toHaveBeenCalled();
});
