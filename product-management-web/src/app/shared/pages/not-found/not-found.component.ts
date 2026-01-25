import { AuthenticationService } from '@/services';
import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { Location } from '@angular/common';

@Component({
  selector: 'pmw-not-found',
  imports: [],
  templateUrl: './not-found.component.html',
  styleUrl: './not-found.component.scss',
})
export class NotFoundComponent {
  LocationService = inject(Location);
  Router = inject(Router);
  AuthenticationService = inject(AuthenticationService);

  handleClickBackButton() {
    this.LocationService.back();
  }

  public checkToken(): boolean {
    const local = this.AuthenticationService.userValue;
    if (local) {
      return true;
    }
    return false;
  }

  handleClickLoginButton() {
    this.Router.navigate(['/login'], {});
  }
}
