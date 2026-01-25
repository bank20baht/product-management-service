import { ButtonComponent, FormFieldConfig, Product } from '@/shared';
import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'pmw-product-list',
  imports: [CommonModule, ButtonComponent, TranslatePipe],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.scss',
})
export class ProductListComponent {
  @Input() items!: Product[];
  @Input() columnDisplayNames: { [key: string]: string } = {};

  @Output() clickAction = new EventEmitter<string>();

  columns: (keyof Product)[] = [];

  formFields: FormFieldConfig[] = [
    {
      key: 'name',
      label: 'ชื่อสินค้า',
      type: 'text',
      placeholder: 'กรอกชื่อสินค้า',
      value: '',
      validation: (value) => {
        if (!value) return 'กรุณากรอกชื่อสินค้า';
        return null;
      },
    },
    {
      key: 'sku',
      label: 'SKU',
      type: 'text',
      placeholder: 'กรอก SKU',
      value: '',
      validation: (value: string) => {
        if (value.length < 3) return 'SKU ต้องยาวอย่างน้อย 3 ตัวอักษร';
        return null;
      },
    },
    {
      key: 'price',
      label: 'ราคา',
      type: 'number',
      placeholder: 'กรอกราคา',
      value: 0,
      validation: (value) => {
        if (value === null) return 'กรุณากรอกจำนวนสต๊อก';
        if (value < 0) return 'ราคาต้องมากกว่าหรือเท่ากับ 0';
        return null;
      },
    },
    {
      key: 'stock',
      label: 'สต๊อก',
      type: 'number',
      placeholder: 'กรอกสต๊อก',
      value: 0,
      validation: (value) => {
        if (value === null) return 'กรุณากรอกจำนวนสต๊อก';
        if (value < 0) return 'สต๊อกต้องมากกว่าหรือเท่ากับ 0';
        return null;
      },
    },
    {
      key: 'category',
      label: 'หมวดหมู่',
      type: 'select',
      placeholder: 'เลือกหมวดหมู่',
      value: null,
      selectOptions: ['ทั้งหมด', 'อาหาร', 'เครื่องดื่ม', 'ของใช้', 'เสื้อผ้า'],
      validation: (value: string | null) => {
        if (value === null) return 'กรุณาเลือกหมวดหมู่';
        return null;
      },
    },
  ];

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
