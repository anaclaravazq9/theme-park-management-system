import { Component } from '@angular/core';
import { CrearIncidenciaFormComponent } from "../crear-incidencia-form/crear-incidencia-form.component";
import { MatCard } from "@angular/material/card";
import { MatIcon } from "@angular/material/icon";

@Component({
  selector: 'app-crear-incidencia-page',
  imports: [CrearIncidenciaFormComponent, MatCard, MatIcon],
  templateUrl: './crear-incidencia-page.component.html',
  styleUrl: './crear-incidencia-page.component.css'
})
export class CrearIncidenciaPageComponent {

}
