import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'pmw-navbar',
  imports: [TranslatePipe],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss',
})
export class NavbarComponent {
  currentLang: 'th' | 'en' = 'en';
  constructor(private translate: TranslateService) {}

  switchLang(lang: 'th' | 'en') {
    this.translate.use(lang);
    this.currentLang = lang;
  }
}
