import { Component } from '@angular/core';
import { CrearEventoFormComponent } from "../crear-evento-form/crear-evento-form.component";
import { MatCard } from "@angular/material/card";
import { MatIcon } from "@angular/material/icon";

@Component({
  selector: 'app-crear-evento-page',
  imports: [CrearEventoFormComponent, MatCard, MatIcon],
  templateUrl: './crear-evento-page.component.html',
  styleUrl: './crear-evento-page.component.css'
})
export class CrearEventoPageComponent {

}
