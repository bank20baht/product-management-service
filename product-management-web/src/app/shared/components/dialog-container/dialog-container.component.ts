import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'pmw-dialog-container',
  imports: [CommonModule],
  templateUrl: './dialog-container.component.html',
  styleUrl: './dialog-container.component.scss',
})
export class DialogContainerComponent {
  @Input() isVisible = false;
  @Input() closeOnBackdrop = true;

  @Output() closed = new EventEmitter<void>();

  onBackdropClick() {
    if (this.closeOnBackdrop) {
      this.closed.emit();
    }
  }
}
