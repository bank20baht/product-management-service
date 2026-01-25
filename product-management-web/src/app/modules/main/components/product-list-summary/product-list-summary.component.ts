import { Product } from '@/shared';
import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'pmw-product-list-summary',
  imports: [CommonModule, TranslatePipe],
  templateUrl: './product-list-summary.component.html',
  styleUrl: './product-list-summary.component.scss',
})
export class ProductListSummaryComponent {
  @Input() items!: Product[];

  get totalValue(): number {
    if (!this.items || this.items.length === 0) {
      return 0;
    }

    return this.items.reduce((sum, item) => {
      return sum + item.stock * item.price;
    }, 0);
  }
}
