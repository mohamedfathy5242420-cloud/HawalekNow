import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { catchError, firstValueFrom, from, switchMap, throwError } from 'rxjs';
import { ApiFailure } from '../../core/http/api-failure';

@Injectable({ providedIn: 'root' })
export class PrivateReads {
  private http = inject(HttpClient);
  private active?: Promise<void>;
  // Only a boolean marker, shared by tabs. It survives a lost response or a closed tab.
  private readonly uncertain = 'hn-refresh-pending';

  clearRotationMarker() {
    try {
      localStorage.removeItem(this.uncertain);
    } catch {
      // Login still works with cookies when browser storage is unavailable.
    }
  }

  private beginRotation() {
    try {
      if (localStorage.getItem(this.uncertain)) return false;
      localStorage.setItem(this.uncertain, '1');
      return true;
    } catch {
      // If we cannot safely record a rotation, ask the user to sign in again.
      return false;
    }
  }

  get<T>(url: string) {
    const read = () => this.http.get<T>(url);
    return read().pipe(
      catchError((failure: ApiFailure) => {
        if (failure.status !== 401) return throwError(() => failure);
        // Only the original read can be repeated. A rejection of either call terminates this chain.
        return from(this.recover()).pipe(switchMap(read));
      }),
    );
  }
  private recover() {
    if (!this.active) {
      const task = async () => {
        // A second tab may have already rotated the shared cookies while we waited for its lock.
        try {
          await firstValueFrom(this.http.get('/api/v1/identity/me'));
          return;
        } catch (e) {
          if (!(e instanceof ApiFailure && e.status === 401)) throw e;
          if (!this.beginRotation()) throw e;
        }
        try {
          await firstValueFrom(this.http.post<void>('/api/v1/identity/refresh', null));
          this.clearRotationMarker();
        } catch (error) {
          // A rate-limited request never reached the handler. All ambiguous outcomes
          // require a fresh login instead of replaying a possibly consumed credential.
          if (error instanceof ApiFailure && error.status === 429) this.clearRotationMarker();
          throw error;
        }
      };
      const locks = globalThis.navigator?.locks;
      this.active = (locks ? locks.request('hn-session-refresh', task) : task())
        .then(() => undefined)
        .finally(() => {
          this.active = undefined;
        });
    }
    return this.active;
  }
}
