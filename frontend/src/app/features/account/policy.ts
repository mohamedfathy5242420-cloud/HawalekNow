import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Locale } from '../../core/locale';

@Component({
  selector: 'app-policy',
  imports: [RouterLink],
  styleUrl: 'account.scss',
  template: ` @let t = locale.text();
    <article class="panel">
      <span class="eyebrow">{{ t.localOnly }}</span>
      <h1>{{ terms ? t.terms : t.privacy }}</h1>
      <p>{{ terms ? t.termsBody : t.privacyBody }}</p>
      <a [routerLink]="['/', locale.lang(), terms ? 'privacy' : 'terms']">{{
        terms ? t.privacy : t.terms
      }}</a>
    </article>`,
})
export class Policy {
  readonly locale = inject(Locale);
  readonly terms = inject(ActivatedRoute).snapshot.data['policy'] === 'terms';
}
