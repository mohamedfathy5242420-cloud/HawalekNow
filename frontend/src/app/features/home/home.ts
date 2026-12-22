import { Component, inject } from '@angular/core';
import { Locale } from '../../core/locale';
import { Choice } from '../../shared/choice';
import { ActivityIcon } from './activity-icon';
import { ListStatus } from './list-status';
import { HomeState } from './home-state';

@Component({
  selector: 'app-home',
  templateUrl: './home.html',
  styleUrl: './home.scss',
  providers: [HomeState],
  imports: [Choice, ActivityIcon, ListStatus],
})
export class Home {
  readonly locale = inject(Locale);
  readonly state = inject(HomeState);
}
