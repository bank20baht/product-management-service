import { Product } from '@/shared';
import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'pmw-product-list',
  imports: [CommonModule],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.scss',
})
export class ProductListComponent {
  @Input() items!: Product[];
  @Input() columnDisplayNames: { [key: string]: string } = {};
  @Input() clickRowCallBank!: (rowClicked: string) => void;

  @Output() clickAction = new EventEmitter<string>();

  columns: (keyof Product)[] = [];

  handleClickRow(rowClicked: string) {
    if (this.clickRowCallBank) {
      this.clickRowCallBank(rowClicked);
    }
  }

  handleKeyPress(event: KeyboardEvent, groupId: string) {
    if (event.key === 'Enter') {
      this.handleClickRow(groupId);
    }
  }

  ngOnInit() {
    this.extractColumns();
  }

  private extractColumns(): void {
    if (this.columnDisplayNames && Object.keys(this.columnDisplayNames).length > 0) {
      this.columns = Object.keys(this.columnDisplayNames) as (keyof Product)[];
    } else if (this.items && this.items.length > 0) {
      this.columns = Object.keys(this.items[0]) as (keyof Product)[];
    } else {
      this.columns = [];
    }
  }
}
