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
        if (!admin && actor.accountType === 'Admin' && state.url.endsWith('/sessions'))
          return router.parseUrl('/' + language + '/admin/account/sessions');
        if (!admin && actor.accountType === 'Admin')
          return router.parseUrl('/' + language + '/admin/account');
        return true;
      }),
      catchError((e: ApiFailure) => {
        view.actor.set(null);
        if (e.status === 401)
          return of(
            router.createUrlTree(['/', language, admin ? 'admin' : 'auth', 'login'], {
              queryParams: state.url.endsWith('/sessions') ? { returnTo: state.url } : {},
            }),
          );
        view.failure.set(e);
        return of(true);
      }),
    );
};
const sessions = () => import('./sessions').then((m) => m.Sessions);
const account = () => import('./profile').then((m) => m.Profile);
export const privateRoutes: Routes = [
  { path: 'sessions', canActivate: [signedIn], loadComponent: sessions },
  {
    path: '',
    pathMatch: 'full',
    canActivate: [signedIn],
    // The header link rechecks the session even when this page is already open.
    runGuardsAndResolvers: 'always',
    loadComponent: account,
  },
];
export const adminRoutes: Routes = [
  { path: 'sessions', data: { admin: true }, canActivate: [signedIn], loadComponent: sessions },
  {
    path: '',
    pathMatch: 'full',
    data: { admin: true },
    canActivate: [signedIn],
    runGuardsAndResolvers: 'always',
    loadComponent: account,
  },
];
