import { AuthenticationService } from '@/services';
import { Component, inject } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ButtonComponent } from '../button/button.component';

@Component({
  selector: 'pmw-navbar',
  imports: [TranslatePipe, RouterModule, ButtonComponent],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss',
})
export class NavbarComponent {
  currentLang: 'th' | 'en' = 'en';
  translateService = inject(TranslateService);
  authenticationService = inject(AuthenticationService);
  router = inject(Router);

  switchLang(lang: 'th' | 'en') {
    this.translateService.use(lang);
    this.currentLang = lang;
  }

  handleClickLogout() {
    console.log('hello');
    this.authenticationService.logout().subscribe({
      next: () => {
        this.router.navigate(['/login']);
      },
      error: (err) => {
        console.error(err);
      },
    });
  }
}
