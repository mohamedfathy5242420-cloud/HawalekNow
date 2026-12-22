import { HttpErrorResponse } from '@angular/common/http';

export class ApiFailure {
  readonly message: 'unauthorized' | 'forbidden' | 'conflict' | 'limited' | 'unavailable';
  readonly status: number;
  readonly retryAt: number;
  readonly correlationId?: string;

  constructor(error: unknown) {
    const http = error instanceof HttpErrorResponse ? error : null;
    this.status = http?.status ?? 0;
    const id = http?.headers.get('X-Correlation-ID') ?? http?.error?.correlationId;
    if (typeof id === 'string' && /^[a-zA-Z0-9_-]{1,64}$/.test(id)) this.correlationId = id;
    this.message =
      http?.status === 401
        ? 'unauthorized'
        : http?.status === 403
          ? 'forbidden'
          : http?.status === 409
            ? 'conflict'
            : http?.status === 429
              ? 'limited'
              : 'unavailable';
    const retry = http?.headers.get('Retry-After');
    const until =
      retry && /^\d+$/.test(retry) ? Date.now() + Number(retry) * 1000 : Date.parse(retry ?? '');
    this.retryAt = Number.isSafeInteger(until) && until > Date.now() ? until : 0;
  }
}
