import { Component, Input, Output, EventEmitter, inject, OnInit } from '@angular/core';
import { MatFormFieldModule } from "@angular/material/form-field";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { MatNativeDateModule } from '@angular/material/core';
import { MatIconModule } from '@angular/material/icon';
import { FechaHoraService } from '../../../core/services/fecha-hora.service';

@Component({
  selector: 'app-form-date',
  standalone: true,
  templateUrl: './form-date.component.html',
  styleUrls: ['./form-date.component.css'],
  imports: [
    CommonModule,
    FormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatIconModule
  ],
})
export class FormDateComponent implements OnInit {
  @Input() label: string = '';
  @Input() name: string = '';
  @Input() value: Date | null = null;
  @Input() required: boolean = false;
  @Input() readonly: boolean = true;
  @Input() conHora: boolean = false;

  @Output() valueChange = new EventEmitter<Date | null>();
  
  private servicioFechaHora = inject(FechaHoraService);

  get fechaHoraActual(): Date | null {
    const fechaStr = this.servicioFechaHora.fechaHoraActual();
    return fechaStr ? new Date(fechaStr) : null;
  }

  ngOnInit() {
    this.servicioFechaHora.consultarFechaHoraActual();
  }
}