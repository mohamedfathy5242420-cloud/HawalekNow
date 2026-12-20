import {Routes} from '@angular/router';
import {languages} from './core/language';
const missing=()=>import('./shared/not-found').then(m=>m.NotFound);
export const routes:Routes=[
 {path:'',pathMatch:'full',redirectTo:'ar'},
 ...languages.map(lang=>({path:lang, children:[
   {path:'',pathMatch:'full' as const,loadComponent:()=>import('./features/home/home').then(m=>m.Home)},
   {path:'404',loadComponent:missing},
   {path:'**',loadComponent:missing}
 ]})),
 {path:'**',loadComponent:missing}
];
