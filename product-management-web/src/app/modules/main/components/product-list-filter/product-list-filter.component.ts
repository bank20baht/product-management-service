import { FormFieldConfig, FormsBuilderComponent } from '@/shared';
import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'pmw-product-list-filter',
  imports: [FormsBuilderComponent],
  templateUrl: './product-list-filter.component.html',
  styleUrl: './product-list-filter.component.scss',
})
export class ProductListFilterComponent {
  @Output() selectValueChange = new EventEmitter<string>();

  selectValue: string = '';

  formFields: FormFieldConfig[] = [
    {
      key: 'category',
      label: 'หมวดหมู่',
      type: 'select',
      placeholder: 'เลือกหมวดหมู่',
      value: null,
      selectOptions: ['ทั้งหมด', 'อาหาร', 'เครื่องดื่ม', 'ของใช้', 'เสื้อผ้า'],
    },
  ];

  onSelectValueChange(data: { category: string }) {
    console.log(data.category);
    this.selectValue = data.category;
    this.selectValueChange.emit(data.category);
  }
}
