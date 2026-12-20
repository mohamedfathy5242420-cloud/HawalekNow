import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Locale } from '../core/locale';
@Component({
  selector: 'app-not-found',
  imports: [RouterLink],
  styles: 'section{text-align:center;padding:10vh 1rem}strong{color:var(--green);font-size:4rem}',
  template:
    '<section><strong>404</strong><h1>{{locale.text().notFound}}</h1><a [routerLink]="[\'/\',locale.lang()]">{{locale.text().back}}</a></section>',
})
export class NotFound {
  readonly locale = inject(Locale);
}
