import { Component } from '@angular/core';
import { CrearRecompensaFormComponent } from "../crear-recompensa-form/crear-recompensa-form.component";
import { MatCard } from "@angular/material/card";
import { MatIcon } from "@angular/material/icon";

@Component({
  selector: 'app-crear-recompensa-page',
  standalone: true,
  imports: [CrearRecompensaFormComponent, MatCard, MatIcon],
  templateUrl: './crear-recompensa-page.component.html',
  styleUrl: './crear-recompensa-page.component.css'
})
export class CrearRecompensaPageComponent {

}
