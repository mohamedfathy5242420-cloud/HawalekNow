import { isPlatformBrowser } from '@angular/common';
import { HttpInterceptorFn, HttpRequest, HttpResponse, HttpHeaders } from '@angular/common/http';
import { inject, PLATFORM_ID, InjectionToken, DOCUMENT } from '@angular/core';
import { catchError, filter, switchMap, throwError } from 'rxjs';
import { apiOrigin, csrfPath, publicReads, siteOrigin } from './api-paths';
import { ApiFailure } from './api-failure';
import { CsrfResponse } from './csrf-response';

export const browserOrigin = new InjectionToken<string>('browser origin', {
  providedIn: 'root',
  factory: () => inject(DOCUMENT).location.origin,
});

export const apiInterceptor: HttpInterceptorFn = (request, next) => {
  const browser = isPlatformBrowser(inject(PLATFORM_ID));
  const path = request.url;
  const read = request.method === 'GET';
  const mutation = ['POST', 'PUT', 'PATCH', 'DELETE'].includes(request.method);
  const denied = () => throwError(() => new ApiFailure(null));
  // Parameters must travel separately via HttpParams. Never resolve user input against an API base.
  if (
    !/^\/api\/v1\/[A-Za-z0-9_-]+(?:\/[A-Za-z0-9_-]+)*$/.test(path) ||
    (!read && !mutation) ||
    request.headers.has('Authorization') ||
    request.headers.has('X-CSRF-TOKEN') ||
    request.headers.has('Cookie')
  )
    return denied();
  if (browser ? inject(browserOrigin) !== siteOrigin : !read || !publicReads.has(path))
    return denied();

  const headers = new HttpHeaders({ 'X-Correlation-ID': crypto.randomUUID() });
  const options = {
    withCredentials: browser,
    credentials: browser ? ('same-origin' as const) : ('omit' as const),
    redirect: 'error' as const,
    transferCache: false,
    cache: 'no-store' as const,
    timeout: 12000,
  };
  const safe = request.clone({
    ...options,
    url: browser ? path : apiOrigin + path,
    headers: browser ? request.headers.set('X-Correlation-ID', crypto.randomUUID()) : headers,
  });
  const result = mutation
    ? next(new HttpRequest('GET', csrfPath, { ...options, headers })).pipe(
        filter((event): event is HttpResponse<CsrfResponse> => event instanceof HttpResponse),
        switchMap(({ body }) => {
          if (
            body?.headerName !== 'X-CSRF-TOKEN' ||
            typeof body.requestToken !== 'string' ||
            !body.requestToken.trim() ||
            /[\r\n]/.test(body.requestToken)
          )
            return denied();
          return next(safe.clone({ setHeaders: { [body.headerName]: body.requestToken } }));
        }),
      )
    : next(safe);
  return result.pipe(catchError((error) => throwError(() => new ApiFailure(error))));
};
