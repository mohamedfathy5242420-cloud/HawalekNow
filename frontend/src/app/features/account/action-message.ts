import { Component, input } from '@angular/core';
import { ActionState } from './action-state';

@Component({
  selector: 'app-action-message',
  template: `
    @let a = action();
    @if (a.error()) {
      <p role="alert">
        {{ a.error() }}
        @if (a.remaining()) {
          {{ a.remaining() }} {{ a.locale.text().seconds }}
        }
      </p>
    }
  `,
})
export class ActionMessage {
  readonly action = input.required<ActionState>();
}
