import { Component, Input, Output, EventEmitter } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-form-number',
  standalone: true,
  imports: [CommonModule, FormsModule, MatFormFieldModule, MatInputModule],
  templateUrl: './form-number.component.html',
  styleUrls: ['./form-number.component.css']
})

export class FormNumberComponent {
  @Input() label: string = '';
  @Input() name: string = '';
  @Input() value: number | null = null;
  @Input() required: boolean = false;
  @Input() min: number = -Infinity;
  @Input() max: number = Infinity;
  @Input() step: number = 1;

  @Output() valueChange = new EventEmitter<number|null>();

  onInput(event: Event) {
    const input = event.target as HTMLInputElement;
    const val = input.valueAsNumber;
    this.valueChange.emit(isNaN(val) ? null : val);
  }
}
