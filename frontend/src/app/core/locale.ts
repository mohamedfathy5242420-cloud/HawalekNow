import { isPlatformBrowser } from '@angular/common';
import { computed, DOCUMENT, inject, Injectable, PLATFORM_ID, signal } from '@angular/core';
import { PrimeNG } from 'primeng/config';
import ar from './ar.json';
import en from './en.json';
import { Language } from './language';

@Injectable({ providedIn: 'root' })
export class Locale {
  private readonly doc = inject(DOCUMENT);
  private readonly browser = isPlatformBrowser(inject(PLATFORM_ID));
  private readonly prime = inject(PrimeNG);
  private readonly current = signal<Language>('ar');
  readonly lang = this.current.asReadonly();
  readonly text = computed(() => (this.current() === 'ar' ? ar : en));
  readonly alternate = computed(() => (this.current() === 'ar' ? 'en' : 'ar'));

  apply(language: Language) {
    this.current.set(language);
    const t = this.text();
    this.doc.documentElement.lang = language;
    this.doc.documentElement.dir = language === 'ar' ? 'rtl' : 'ltr';
    this.doc.title = t.name;
    this.prime.setTranslation({
      emptyMessage: t.empty,
      emptyFilterMessage: t.noMatches,
      emptySearchMessage: t.noMatches,
      selectionMessage: t.selection,
      emptySelectionMessage: t.noSelection,
      searchMessage: t.results,
      clear: t.clear,
      choose: t.select,
      aria: { ...this.prime.translation.aria, listLabel: t.options },
    });
    if (this.browser) {
      try {
        this.doc.cookie =
          'hn-lang=' + language + '; Path=/; Max-Age=31536000; Secure; SameSite=Strict';
      } catch {
        /* URL still determines language. */
      }
    }
  }
}
