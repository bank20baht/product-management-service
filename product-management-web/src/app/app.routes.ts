import { Routes } from '@angular/router';
import { NavbarComponent } from './shared';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./modules/main/main.component').then((m) => m.MainComponent),
  },
];
