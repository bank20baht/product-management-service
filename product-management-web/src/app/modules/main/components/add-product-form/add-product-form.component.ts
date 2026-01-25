import { AddNewProductRequestBodyDtoType, ButtonComponent, FormsBuilderComponent } from '@/shared';
import { Component, EventEmitter, Output, signal } from '@angular/core';
import { formFields } from '../../main.component';

@Component({
  selector: 'pmw-add-product-form',
  imports: [FormsBuilderComponent, ButtonComponent],
  templateUrl: './add-product-form.component.html',
  styleUrl: './add-product-form.component.scss',
})
export class AddProductFormComponent {
  formFields = formFields;
  isOverrideFormsValid = signal<boolean>(false);

  @Output() formValueChange = new EventEmitter<AddNewProductRequestBodyDtoType>();
  @Output() clickAddProductButton = new EventEmitter<void>();

  onFormValueChange(formData: AddNewProductRequestBodyDtoType): void {
    this.formValueChange.emit(formData);
  }
}
