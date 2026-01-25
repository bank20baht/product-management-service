import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'pmw-button',
  imports: [CommonModule],
  templateUrl: './button.component.html',
  styleUrl: './button.component.scss',
})
export class ButtonComponent {
  @Input() type: 'submit' | 'error' | 'primary' = 'submit';
  @Input() onDisabled: boolean = false;
  @Output() onClick = new EventEmitter<void>();

  get buttonClass() {
    return {
      'btn-submit': this.type === 'submit',
      'btn-error': this.type === 'error',
      'btn-primary': this.type === 'primary',
    };
  }
}
