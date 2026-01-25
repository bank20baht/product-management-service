import { Component, inject, signal } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { NavbarComponent } from './shared';
@Component({
  selector: 'pmw-root',
  imports: [RouterOutlet, NavbarComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  protected readonly title = signal('Product Management Web');
  router = inject(Router);
  private translate = inject(TranslateService);

  constructor(translate: TranslateService) {
    this.translate.addLangs(['th', 'en']);
    this.translate.setFallbackLang('en');
    this.translate.use('en');
  }
}
