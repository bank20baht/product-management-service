import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';

@Component({
  selector: 'pmw-product-list',
  imports: [CommonModule],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.scss',
})
export class ProductListComponent {
  @Input() items!: any[];
  @Input() columnDisplayNames: { [key: string]: string } = {};
  @Input() clickRowCallBank!: (rowClicked: string) => void;
  @Input() currentPage: number = 1;
  @Input() totalPages: number = 1;
  @Input() onPageChange!: (page: number) => void;

  columns: string[] = [];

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
      this.columns = Object.keys(this.columnDisplayNames);
    } else if (this.items && this.items.length > 0) {
      this.columns = Object.keys(this.items[0]);
    } else {
      this.columns = [];
    }
  }
}
