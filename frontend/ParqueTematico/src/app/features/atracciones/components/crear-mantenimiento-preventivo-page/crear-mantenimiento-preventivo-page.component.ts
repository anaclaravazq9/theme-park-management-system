import { Component } from '@angular/core';
import { MatCard } from "@angular/material/card";
import { MatIcon } from "@angular/material/icon";
import { CrearMantenimientoPreventivoFormComponent } from "../crear-mantenimiento-preventivo-form/crear-mantenimiento-preventivo-form.component";

@Component({
  selector: 'app-crear-mantenimiento-preventivo-page',
  imports: [MatCard, MatIcon, CrearMantenimientoPreventivoFormComponent],
  templateUrl: './crear-mantenimiento-preventivo-page.component.html',
  styleUrl: './crear-mantenimiento-preventivo-page.component.css'
})
export class CrearMantenimientoPreventivoPageComponent {

}
