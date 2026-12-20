import {Locale} from '../../core/locale';
import {Component,inject} from '@angular/core';
@Component({selector:'app-home',templateUrl:'./home.html',styleUrl:'./home.scss'})
export class Home {readonly locale=inject(Locale);}
