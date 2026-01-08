import { Component, EventEmitter, Input, Output } from '@angular/core';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { FormsModule } from '@angular/forms';
import { MatDatepickerModule } from "@angular/material/datepicker";
import { MatNativeDateModule } from '@angular/material/core';

@Component({
  selector: 'app-item-editable',
  standalone: true,
  imports: [MatIconModule, MatInputModule, MatButtonModule, FormsModule,  MatDatepickerModule, MatNativeDateModule],
  templateUrl: './item-editable.component.html',
  styleUrl: './item-editable.component.css'
})
export class ItemEditableComponent {
  @Input() label!: string;
  @Input() value: string | undefined | null = '';
  @Input() editable = false;
  @Output() valueChange = new EventEmitter<string>();

  editando = false;
  valorTemporal = '';

  editar() {
    if (this.editable) {
      this.editando = !this.editando;
      this.valorTemporal = this.value ? this.value : '';
    }
  }

  guardar() {
    this.valueChange.emit(this.valorTemporal);
    this.editando = false;
  }

  cancelar() {
    this.editando = false;
  }
}
