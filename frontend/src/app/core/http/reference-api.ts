import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { EMPTY, expand, map, reduce } from 'rxjs';
import { Language } from '../language';
import { Option } from '../option';
import { arabicPlaceLabel } from '../place-label';

interface Page {
  items: Option[];
  page: number;
  hasMore: boolean;
}

@Injectable({ providedIn: 'root' })
export class ReferenceApi {
  private readonly http = inject(HttpClient);
  activities(language: Language) {
    return this.list('catalog/activities', { language });
  }
  governorates(language: Language) {
    return this.list('locations/governorates', { language });
  }
  cities(language: Language, governorateId: string) {
    return this.list('locations/cities', { language, governorateId });
  }
  areas(language: Language, governorateId: string, cityId: string) {
    return this.list('locations/areas', { language, governorateId, cityId });
  }

  private list(path: string, params: Record<string, string>) {
    const spaceNames = path.startsWith('locations/') && params['language'] === 'ar';
    const fetchPage = (page: number) =>
      this.http.get<Page>('/api/v1/' + path, { params: { ...params, page, pageSize: 100 } }).pipe(
        map((data) => {
          if (
            data.page !== page ||
            !Array.isArray(data.items) ||
            typeof data.hasMore !== 'boolean' ||
            (data.hasMore && !data.items.length)
          )
            throw new Error('Invalid page');
          return data;
        }),
      );
    return fetchPage(1).pipe(
      expand((data) => (data.hasMore ? fetchPage(data.page + 1) : EMPTY)),
      reduce(
        (items, data) =>
          items.concat(
            data.items.map(({ id, name }) => {
              if (typeof id !== 'string' || typeof name !== 'string')
                throw new Error('Invalid option');
              return { id, name: spaceNames ? arabicPlaceLabel(name) : name };
            }),
          ),
        [] as Option[],
      ),
      map((items) => items.sort((a, b) => a.name.localeCompare(b.name, params['language']))),
    );
  }
}
