import { TestBed } from '@angular/core/testing';
import { of, Subject, throwError } from 'rxjs';
import { it, expect, vi } from 'vitest';
import { ReferenceApi } from '../../core/http/reference-api';
import { Option } from '../../core/option';
import { HomeState } from './home-state';
import { Preferences, emptyPlace } from './preferences';

const first = { id: 'g1', name: 'Cairo' };
const other = { id: 'g2', name: 'Giza' };
const city = { id: 'c', name: 'Maadi' };
const area = { id: 'a', name: 'Area' };
const selection = { governorate: first.id, city: city.id, area: area.id };

function setup(saved = emptyPlace()) {
  const api = {
    activities: () => of([]),
    governorates: () => of([first, other]),
    cities: vi.fn(() => of([city])),
    areas: vi.fn(() => of([area])),
  };
  const prefs = { read: () => saved, write: vi.fn(() => true) };
  TestBed.configureTestingModule({
    providers: [
      HomeState,
      { provide: ReferenceApi, useValue: api },
      { provide: Preferences, useValue: prefs },
    ],
  });
  const state = TestBed.inject(HomeState);
  return { state, api, prefs };
}
it('cancels outstanding children before changing a parent', () => {
  const { state, api, prefs } = setup();
  TestBed.tick();
  const pending = new Subject<Option[]>();
  api.areas.mockReturnValueOnce(pending);
  state.choose('governorate', first.id);
  state.choose('city', city.id);
  expect(state.area.loading()).toBe(true);
  state.choose('governorate', other.id);
  pending.next([area]);
  expect(state.area.items()).toEqual([]);
  expect(state.area.loading()).toBe(false);
  expect(prefs.write).toHaveBeenLastCalledWith({ governorate: other.id, city: null, area: null });
  state.choose('area', area.id);
  expect(state.place().area).toBeNull();
});
it('preserves a valid selection during an outage and restores it after retry', () => {
  const { state, prefs, api } = setup(selection);
  api.cities.mockReturnValueOnce(throwError(() => new Error('private')));
  TestBed.tick();
  expect(state.city.error()?.message).toBe('unavailable');
  expect(prefs.write).not.toHaveBeenCalled();
  state.reload('city');
  expect(state.place()).toEqual(selection);
  expect(state.city.error()).toBeNull();
});
it('drops obsolete children only after an authoritative empty response', () => {
  const { state, api, prefs } = setup(selection);
  api.cities.mockReturnValueOnce(of([]));
  TestBed.tick();
  expect(state.place()).toEqual({ ...emptyPlace(), governorate: first.id });
  expect(prefs.write).toHaveBeenCalledWith(state.place());
  expect(api.areas).not.toHaveBeenCalled();
});
it('degrades gracefully if browser storage is blocked or contains wrong values', () => {
  const prefs = new Preferences();
  vi.spyOn(Storage.prototype, 'getItem')
    .mockReturnValueOnce('not JSON')
    .mockReturnValueOnce('{"area":42}');
  expect(prefs.read()).toEqual(emptyPlace());
  expect(prefs.read()).toEqual(emptyPlace());
  vi.spyOn(Storage.prototype, 'setItem').mockImplementationOnce(() => {
    throw new Error('disabled');
  });
  expect(prefs.write(selection)).toBe(false);
  vi.restoreAllMocks();
});
