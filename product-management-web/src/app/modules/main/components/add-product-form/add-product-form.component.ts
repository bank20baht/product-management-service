import {
  AddNewProductRequestBodyDtoType,
  ButtonComponent,
  FormFieldConfig,
  FormsBuilderComponent,
} from '@/shared';
import { Component, EventEmitter, Output, signal, ViewChild } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { single } from 'rxjs';

@Component({
  selector: 'pmw-add-product-form',
  imports: [FormsBuilderComponent, ButtonComponent, TranslatePipe],
  templateUrl: './add-product-form.component.html',
  styleUrl: './add-product-form.component.scss',
})
export class AddProductFormComponent {
  @ViewChild(FormsBuilderComponent) formsBuilder!: FormsBuilderComponent;
  isOverrideFormsValid = signal<boolean>(false);

  @Output() formValueChange = new EventEmitter<AddNewProductRequestBodyDtoType>();
  @Output() clickAddProductButton = new EventEmitter<void>();

  onFormValueChange(formData: AddNewProductRequestBodyDtoType): void {
    this.formValueChange.emit(formData);
  }

  handleOnClick() {
    this.clickAddProductButton.emit();
    this.formsBuilder.clearForm();
  }

  formFields: FormFieldConfig[] = [
    {
      key: 'name',
      label: 'add-new-product.forms.name',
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
      label: 'add-new-product.forms.sku',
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
      label: 'add-new-product.forms.price',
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
      label: 'add-new-product.forms.stock',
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
      label: 'add-new-product.forms.category',
      type: 'select',
      placeholder: 'เลือกหมวดหมู่',
      value: null,
      selectOptions: ['', 'อาหาร', 'เครื่องดื่ม', 'ของใช้', 'เสื้อผ้า'],
      validation: (value: string | null) => {
        if (value === null) return 'กรุณาเลือกหมวดหมู่';
        return null;
      },
    },
  ];
}
