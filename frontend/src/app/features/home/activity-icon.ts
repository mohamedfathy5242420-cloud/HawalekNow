import { Component, computed, input } from '@angular/core';

// Only decoration depends on a display name. New or renamed activities use a shop.
@Component({
  selector: 'app-activity-icon',
  styles: `
    :host {
      display: grid;
      place-items: center;
      width: 4rem;
      height: 4rem;
      color: #007854;
      background: #e3f8eb;
      border-radius: 1.35rem;
      flex-shrink: 0;
    }
  `,
  template: ` <svg
    viewBox="0 0 40 40"
    width="38"
    height="38"
    fill="none"
    stroke="currentColor"
    stroke-linecap="round"
    stroke-linejoin="round"
    stroke-width="2.2"
    aria-hidden="true"
  >
    @switch (kind()) {
      @case ('shirt') {
        <path d="M14 5 4 10l4 9 4-2v17h16V17l4 2 4-9-10-5a6 6 0 0 1-12 0Z" />
        <path d="M13 29h14" />
      }
      @case ('phone') {
        <rect x="10" y="4" width="20" height="32" rx="4" />
        <path d="M17 8h6m-5 23h4m-7-11 6-6m-3 11 6-6" />
      }
      @case ('sofa') {
        <path
          d="M7 30a4 4 0 0 1-4-4v-7a4 4 0 0 1 8 0v4h18v-4a4 4 0 0 1 8 0v7a4 4 0 0 1-4 4ZM7 15v-3a5 5 0 0 1 5-5h16a5 5 0 0 1 5 5v3M9 30v4m22-4v4M20 8v14"
        />
      }
      @case ('car') {
        <path
          d="M4 28V18l4-3 3-7h18l3 7 4 3v10ZM8 15h24M4 28v4h6v-4m20 0v4h6v-4M9 21h4m14 0h4m-14 3h6"
        />
      }
      @default {
        <path
          d="M4 16 9 6h22l5 10a5 5 0 0 1-10 0 6 6 0 0 1-12 0 5 5 0 0 1-10 0ZM8 22v12h24V22M16 34v-8h8v8"
        />
      }
    }
  </svg>`,
})
export class ActivityIcon {
  readonly name = input.required<string>();
  readonly kind = computed(() => {
    const label = this.name();
    if (/ملابس|clothing/i.test(label)) return 'shirt';
    if (/إلكترونيات|electronics/i.test(label)) return 'phone';
    if (/أثاث|furniture/i.test(label)) return 'sofa';
    if (/سيارات|car spare/i.test(label)) return 'car';
    return 'shop';
  });
}
