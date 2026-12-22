import { Locale } from './core/locale';
import { Component, afterNextRender, inject, DOCUMENT } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';

@Component({ selector: 'app-root', imports: [RouterOutlet, RouterLink], templateUrl: './app.html' })
export class App {
  readonly locale = inject(Locale);
  constructor() {
    const doc = inject(DOCUMENT);
    afterNextRender(() => (doc.documentElement.dataset['interactive'] = 'true'));
  }
}
