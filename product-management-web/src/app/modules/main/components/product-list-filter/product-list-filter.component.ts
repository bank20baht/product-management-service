import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'pmw-product-list-filter',
  imports: [CommonModule, FormsModule],
  templateUrl: './product-list-filter.component.html',
  styleUrl: './product-list-filter.component.scss',
})
export class ProductListFilterComponent {
  @Output() selectValueChange = new EventEmitter<string>();

  selectValue: string = '';

  options: string[] = ['อาหาร', 'เครื่องดื่ม', 'ของใช้', 'เสื้อผ้า'];

  onSelectValueChange(category: string) {
    this.selectValue = category;
    this.selectValueChange.emit(category);
  }
}
