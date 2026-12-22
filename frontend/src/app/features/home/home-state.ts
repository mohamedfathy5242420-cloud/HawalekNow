import { isPlatformServer } from '@angular/common';
import {
  afterNextRender,
  DestroyRef,
  inject,
  Injectable,
  makeStateKey,
  PLATFORM_ID,
  signal,
  TransferState,
} from '@angular/core';
import { Observable, of, tap } from 'rxjs';
import { ReferenceApi } from '../../core/http/reference-api';
import { Locale } from '../../core/locale';
import { Option } from '../../core/option';
import { emptyPlace, Place, Preferences } from './preferences';
import { OptionList } from './option-list';

@Injectable()
export class HomeState {
  private readonly api = inject(ReferenceApi);
  private readonly locale = inject(Locale);
  private readonly preferences = inject(Preferences);
  private readonly server = isPlatformServer(inject(PLATFORM_ID));
  private readonly transfer = inject(TransferState);
  private restored = false;
  private desired = emptyPlace();
  readonly place = signal(emptyPlace());
  readonly saved = signal(false);
  readonly activities = new OptionList();
  readonly governorate = new OptionList();
  readonly city = new OptionList();
  readonly area = new OptionList();
  readonly levels = ['governorate', 'city', 'area'] as const;

  constructor() {
    this.reload('activities');
    this.reload('governorate');
    afterNextRender(() => {
      this.desired = this.preferences.read();
      this.restored = true;
      if (!this.governorate.loading() && !this.governorate.error()) this.restore('governorate');
    });
    inject(DestroyRef).onDestroy(() => {
      for (const list of [this.activities, this.governorate, this.city, this.area]) list.clear();
    });
  }

  // Only projected public names and IDs cross hydration. No HTTP headers or user choices.
  private initial(key: 'activities' | 'governorate', request: Observable<Option[]>) {
    const stateKey = makeStateKey<Option[]>(key + '-' + this.locale.lang());
    if (this.transfer.hasKey(stateKey)) {
      const options = this.transfer.get(stateKey, []);
      this.transfer.remove(stateKey);
      return of(options);
    }
    return request.pipe(
      tap((items) => {
        if (this.server) this.transfer.set(stateKey, items);
      }),
    );
  }

  reload(level: keyof Place | 'activities') {
    const lang = this.locale.lang();
    const { governorate, city } = this.place();
    if (level === 'activities') {
      this.activities.load(this.initial(level, this.api.activities(lang)));
    } else if (level === 'governorate') {
      this.governorate.load(this.initial(level, this.api.governorates(lang)), () =>
        this.restore(level),
      );
    } else if (level === 'city' && governorate) {
      this.city.load(this.api.cities(lang, governorate), () => this.restore(level));
    } else if (level === 'area' && governorate && city) {
      this.area.load(this.api.areas(lang, governorate, city), () => this.restore(level));
    }
  }

  private restore(level: keyof Place) {
    if (!this.restored) return;
    const id = this.desired[level];
    if (!id) return;
    if (!this[level].items().some((option) => option.id === id)) {
      this.save();
      return;
    }
    this.place.update((current) => ({ ...current, [level]: id }));
    if (level === 'governorate') this.reload('city');
    else if (level === 'city') this.reload('area');
    else this.saved.set(true);
  }

  choose(level: keyof Place, id: string | null) {
    if (id !== null && !this[level].items().some((option) => option.id === id)) return;
    if (id === this.place()[level]) return;
    if (level === 'governorate') {
      this.city.clear();
      this.area.clear();
      this.place.set({ ...emptyPlace(), governorate: id });
    } else if (level === 'city') {
      this.area.clear();
      this.place.update((p) => ({ ...p, city: id, area: null }));
    } else {
      this.place.update((p) => ({ ...p, area: id }));
    }
    this.save();
    if (id && level === 'governorate') this.reload('city');
    if (id && level === 'city') this.reload('area');
  }

  private save() {
    this.desired = this.place();
    this.saved.set(this.preferences.write(this.desired));
  }
}
