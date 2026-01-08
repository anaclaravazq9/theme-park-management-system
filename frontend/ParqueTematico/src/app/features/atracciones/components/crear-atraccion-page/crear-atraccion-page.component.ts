import { Component } from '@angular/core';
import { MatCard } from "@angular/material/card";
import { CrearAtraccionFormComponent } from "../crear-atraccion-form/crear-atraccion-form.component";
import { MatIcon } from "@angular/material/icon";

@Component({
  selector: 'app-crear-atraccion-page',
  imports: [MatCard, CrearAtraccionFormComponent, MatIcon],
  templateUrl: './crear-atraccion-page.component.html',
  styleUrl: './crear-atraccion-page.component.css'
})
export class CrearAtraccionPageComponent {

}
