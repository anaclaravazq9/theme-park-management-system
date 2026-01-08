import { Component, EventEmitter, Input, Output } from '@angular/core';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { FormsModule } from '@angular/forms';
import { MatDatepickerModule } from "@angular/material/datepicker";
import { MatNativeDateModule } from '@angular/material/core';
import { DatePipe } from '@angular/common';
import { FormDateComponent } from "../form-date/form-date.component";

@Component({
  selector: 'app-fecha-editable',
  standalone: true,
  imports: [MatIconModule, MatInputModule, MatButtonModule, FormsModule, MatDatepickerModule, MatNativeDateModule, DatePipe, FormDateComponent],
  templateUrl: './fecha-editable.component.html',
  styleUrl: './fecha-editable.component.css'
})
export class FechaEditableComponent {
  @Input() label!: string;
  @Input() value: Date | undefined | null = null;
  @Input() editable = false;
  @Output() valueChange = new EventEmitter<Date | null>();

  editando = false;
  valorTemporal: Date | null = null;

  editar() {
    if (this.editable) {
      this.editando = !this.editando;
      this.valorTemporal = this.value ? this.value : null;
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
