import { Routes } from '@angular/router';
import { NavbarComponent } from './shared';
import { APPLICATE_LIST, RoleGuard } from './guards';

export const routes: Routes = [
  {
    path: '',
    component: NavbarComponent,
    children: [
      {
        path: '',
        canActivate: [RoleGuard([APPLICATE_LIST.VIEW])],
        loadComponent: () => import('./modules/main/main.component').then((m) => m.MainComponent),
      },
    ],
  },
  {
    path: 'login',
    loadComponent: () => import('./modules/login/login.component').then((m) => m.LoginComponent),
  },
  {
    path: '**',
    loadComponent: () =>
      import('./shared/pages/not-found/not-found.component').then((m) => m.NotFoundComponent),
  },
];
