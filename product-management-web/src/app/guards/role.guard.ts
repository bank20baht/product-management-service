import { AuthenticationService } from '@/services';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

export function RoleGuard(allowedRoles: string[]): CanActivateFn {
  return (route, state) => {
    const router = inject(Router);
    const authenService = inject(AuthenticationService);
    const user = authenService.userValue;

    const userRoles = user?.application_function ?? [];
    const isAllowed = allowedRoles.some((role) => userRoles.includes(role));
    return isAllowed ? true : router.createUrlTree(['/denied']);
  };
}

export const enum APPLICATE_LIST {
  SELL = 'sell_product',
  VIEW = 'view_data',
  ADD = 'add_product',
}
