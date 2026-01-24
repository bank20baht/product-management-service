import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'pmw-forms-builder',
  imports: [CommonModule, FormsModule],
  templateUrl: './forms-builder.component.html',
  styleUrl: './forms-builder.component.scss',
})
export class FormsBuilderComponent {
  @Input() fields: FormFieldConfig[] = [];

  @Output() formValueChange = new EventEmitter<any>();
  @Output() optionSelected = new EventEmitter<{ key: string; option: any }>();
  @Output() fieldFocus = new EventEmitter<{ key: string; fieldType: string }>();
  @Output() fieldBlur = new EventEmitter<{ key: string; fieldType: string; value: any }>();
  @Output() onFormValidStatusChange = new EventEmitter<boolean>();

  timestamp = Date.now();

  onFieldChange(
    key: string,
    value: any,
    type?: string,
    event?: any,
    inputElem?: HTMLInputElement,
  ): void {
    const field = this.fields.find((f) => f.key === key);
    if (!field) return;

    const nextValue = field.format ? field.format(value) : value;

    field.value = nextValue;

    const formData = this.getFormData();
    this.formValueChange.emit(formData);
    this.isFormValid();
  }

  getFormData(): any {
    const formData: any = {};
    this.fields.forEach((field) => {
      formData[field.key] = field.value;
    });
    return formData;
  }

  onOptionSelected(key: string, option: any): void {
    this.optionSelected.emit({ key, option });
  }

  onFieldFocus(key: string, fieldType: string): void {
    this.fieldFocus.emit({ key, fieldType });
  }

  onFieldBlur(key: string, fieldType: string, value: any): void {
    this.fieldBlur.emit({ key, fieldType, value });
  }

  isFieldValid(field: FormFieldConfig): boolean {
    if (field.validation) {
      return field.validation(field.value, this.fields);
    }
    return true;
  }

  isFormValid(): boolean {
    const valid = this.fields.every((field) => this.isFieldValid(field));
    this.onFormValidStatusChange.emit(valid);
    return valid;
  }

  updateField(key: string, updates: Partial<FormFieldConfig>): void {
    const field = this.fields.find((f) => f.key === key);
    if (field) {
      Object.assign(field, updates);
    }
  }

  markFieldAsTouched(field: FormFieldConfig): void {
    if (field) {
      field.touched = true;
    }
  }
}

export interface FormFieldConfig {
  key: string;
  label: string;
  type: 'text' | 'select' | 'number';
  placeholder?: string;
  disabled?: boolean;
  errorDesc?: string;
  touched?: boolean;
  displayKey?: string;
  selectOptions?: any[];
  value?: any;
  validation?: (value: any, fields: FormFieldConfig[]) => boolean;
  format?: (value: any) => any;
}
