import {Component,afterNextRender,inject,DOCUMENT} from '@angular/core';
import {RouterOutlet} from '@angular/router';

@Component({selector:'app-root',imports:[RouterOutlet],template:'<router-outlet />'})
export class App {
 constructor(){
 const doc=inject(DOCUMENT);
 afterNextRender(()=>doc.documentElement.dataset['interactive']='true');
 }
}
