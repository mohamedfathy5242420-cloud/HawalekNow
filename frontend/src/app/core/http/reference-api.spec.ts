import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { expect, it } from 'vitest';
import { ReferenceApi } from './reference-api';

it('formats only Arabic location labels, without changing IDs or adding options', async () => {
  TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
  const api = TestBed.inject(ReferenceApi);
  const backend = TestBed.inject(HttpTestingController);
  const response = { page: 1, hasMore: false, items: [{ id: 'original', name: 'شجرةمريم' }] };
  const read = firstValueFrom(api.areas('ar', 'g', 'd'));
  backend.expectOne((r) => r.url.endsWith('/areas')).flush(response);
  expect(await read).toEqual([{ id: 'original', name: 'شجرة مريم' }]);
  for (const query of [api.areas('en', 'g', 'd'), api.activities('ar')]) {
    const result = firstValueFrom(query);
    backend.expectOne(() => true).flush(response);
    expect(await result).toEqual([{ id: 'original', name: 'شجرةمريم' }]);
  }
  backend.verify();
});
