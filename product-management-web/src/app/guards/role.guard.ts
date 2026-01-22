import { inject } from "@angular/core";
import { CanActivateFn, Router } from "@angular/router";

export function RoleGuard(allowedRoles: string[]): CanActivateFn {
    return (route, state) => {
        const router = inject(Router);
        // const employeeService = inject(EmployeeWrappperService);
        // const user = employeeService.userValue;

        // สมมติ user.application_function: string[] | undefined
        // const userRoles = user?.application_function ?? [];

        // const userRoles = [];

        // const isAllowed = allowedRoles.some((role) => userRoles.includes(role));

        // return isAllowed ? true : router.createUrlTree(['/denied']);
        return true;
    };
}

export const enum ROLE_LIST {
    SELLER = 'SELLER',
    BUYER = 'BUYER',
}
