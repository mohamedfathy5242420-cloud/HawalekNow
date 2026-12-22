import { Locale } from './core/locale';
import { Component, afterNextRender, inject, DOCUMENT } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';

@Component({ selector: 'app-root', imports: [RouterOutlet, RouterLink], templateUrl: './app.html' })
export class App {
  readonly locale = inject(Locale);
  private router = inject(Router);
  alternatePath() {
    const path = this.router.url.split(/[?#]/)[0] ?? '';
    return /^\/(ar|en)(\/|$)/.test(path)
      ? '/' + this.locale.alternate() + path.slice(3)
      : '/' + this.locale.alternate();
  }
  constructor() {
    const doc = inject(DOCUMENT);
    afterNextRender(() => (doc.documentElement.dataset['interactive'] = 'true'));
  }
}
