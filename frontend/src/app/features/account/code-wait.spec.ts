import { TestBed } from '@angular/core/testing';
import { it, expect, vi } from 'vitest';
import { CodeWait } from './code-wait';
import { MailStep } from './mail-step';

it('computes remaining time from the send time, not the first render', () => {
  vi.useFakeTimers();
  try {
    const clock = TestBed.runInInjectionContext(() => new CodeWait());
    clock.start(Date.now() - 10000);
    expect(clock.seconds()).toBe(50);
    vi.advanceTimersByTime(49000);
    expect(clock.seconds()).toBe(1);
    vi.advanceTimersByTime(1000);
    expect(clock.seconds()).toBe(0);
  } finally {
    vi.useRealTimers();
  }
});
it('consumes a mailbox handoff only once', () => {
  const step = new MailStep();
  step.set('qa@example.test', 'Merchant');
  expect(step.take()?.accountType).toBe('Merchant');
  expect(step.take()).toBeUndefined();
});
