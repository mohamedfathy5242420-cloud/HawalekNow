import { DestroyRef, inject, signal } from '@angular/core';

export class CodeWait {
  private until = 0;
  readonly seconds = signal(0);
  constructor() {
    const timer = setInterval(() => this.tick(), 1000);
    inject(DestroyRef).onDestroy(() => clearInterval(timer));
  }
  start(at = Date.now()) {
    this.until = at + 60000;
    this.tick();
  }
  private tick() {
    this.seconds.set(Math.max(0, Math.ceil((this.until - Date.now()) / 1000)));
  }
}
