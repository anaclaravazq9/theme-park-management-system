import { Component, Input, Output, EventEmitter, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatOptionModule } from '@angular/material/core';
import { ServicioAtraccionesService } from '../../../atracciones/services/servicio-atracciones.service';
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";
import { ErrorComponent } from "../../../../shared/components/error/error.component";

@Component({
  selector: 'app-selector-atracciones',
  standalone: true,
  imports: [CommonModule, FormsModule, MatSelectModule, MatFormFieldModule, MatOptionModule, CargandoComponent, ErrorComponent],
  templateUrl: './selector-atracciones.component.html',
  styleUrls: ['./selector-atracciones.component.css']
})
export class SelectorAtraccionesComponent implements OnInit {
  private servicioAtracciones = inject(ServicioAtraccionesService);
  
  atracciones = this.servicioAtracciones.atracciones;
  estaCargando = this.servicioAtracciones.estaCargando;
  error = this.servicioAtracciones.error;

   @Input() seleccionadas: number[] = [];
   @Input() label: string = 'Atracciones';
   @Input() multiple: boolean = false;
   @Output() seleccionadasChange = new EventEmitter<number[]>();

  ngOnInit() {
    this.servicioAtracciones.cargarAtracciones();
  }
}
