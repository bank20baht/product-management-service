import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./modules/main/main.component').then((m) => m.MainComponent),
  }
];
