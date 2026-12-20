import { Injectable } from '@angular/core';

export type Place = { governorate: string | null; city: string | null; area: string | null };
export function emptyPlace(): Place {
  return { governorate: null, city: null, area: null };
}
@Injectable({ providedIn: 'root' })
export class Preferences {
  private readonly key = 'hn-place';
  read(): Place {
    try {
      const saved = JSON.parse(localStorage.getItem(this.key) ?? 'null');
      const id = (value: unknown) =>
        typeof value === 'string' && /^[0-9a-f-]{36}$/i.test(value) ? value : null;
      return { governorate: id(saved?.governorate), city: id(saved?.city), area: id(saved?.area) };
    } catch {
      return emptyPlace();
    }
  }
  write(place: Place): boolean {
    try {
      if (place.governorate) localStorage.setItem(this.key, JSON.stringify(place));
      else localStorage.removeItem(this.key);
      return true;
    } catch {
      return false;
    }
  }
}
