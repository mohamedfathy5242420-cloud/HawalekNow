import { Component, inject } from '@angular/core';
import { Locale } from '../../core/locale';
@Component({
  selector: 'app-confirm',
  styleUrl: 'account.scss',
  template: `<section class="panel">
    <h1>{{ locale.text().confirmTitle }}</h1>
    <p>{{ locale.text().sentMaybe }}</p>
  </section>`,
})
export class Confirm {
  readonly locale = inject(Locale);
}
