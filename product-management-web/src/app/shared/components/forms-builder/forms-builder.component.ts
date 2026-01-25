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
  @Output() onFormValidStatusChange = new EventEmitter<boolean>();

  timestamp = Date.now();

  onFieldChange(key: string, value: any, type?: string): void {
    const field = this.fields.find((f) => f.key === key);
    if (!field) return;

    let nextValue = value;

    if (type === 'number') {
      nextValue = value === '' || value === null ? null : Number(value);
    }

    if (field.format) {
      nextValue = field.format(nextValue);
    }

    field.value = nextValue;

    this.formValueChange.emit(this.getFormData());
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
