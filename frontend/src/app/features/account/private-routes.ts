import { inject, Injectable, signal } from '@angular/core';
import { CanActivateFn, Router, Routes } from '@angular/router';
import { catchError, map, of } from 'rxjs';
import { ApiFailure } from '../../core/http/api-failure';
import { IdentityApi } from './identity-api';
import { SessionActor } from './models/SessionActor';

@Injectable({ providedIn: 'root' })
export class SessionView {
  readonly actor = signal<SessionActor | null>(null);
  readonly failure = signal<ApiFailure | null>(null);
}
export const signedIn: CanActivateFn = (route, state) => {
  const view = inject(SessionView);
  const router = inject(Router);
  const admin = !!route.data['admin'];
  const language = state.url.startsWith('/en/') ? 'en' : 'ar';
  view.failure.set(null);
  return inject(IdentityApi)
    .me()
    .pipe(
      map((actor) => {
        view.actor.set(actor);
        if (admin && actor.accountType !== 'Admin')
          return router.parseUrl('/' + language + '/account');
        if (!admin && actor.accountType === 'Admin')
          return router.parseUrl('/' + language + '/admin/account');
        return true;
      }),
      catchError((e: ApiFailure) => {
        view.actor.set(null);
        if (e.status === 401)
          return of(router.parseUrl('/' + language + (admin ? '/admin/login' : '/auth/login')));
        view.failure.set(e);
        return of(true);
      }),
    );
};
const account = () => import('./profile').then((m) => m.Profile);
export const privateRoutes: Routes = [
  { path: '', pathMatch: 'full', canActivate: [signedIn], loadComponent: account },
];
export const adminRoutes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    data: { admin: true },
    canActivate: [signedIn],
    loadComponent: account,
  },
];
