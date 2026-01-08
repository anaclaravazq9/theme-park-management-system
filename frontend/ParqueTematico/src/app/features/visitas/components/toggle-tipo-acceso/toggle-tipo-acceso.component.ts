import { Component, EventEmitter, Input, Output } from '@angular/core';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-toggle-tipo-acceso',
  standalone: true,
  imports: [MatButtonToggleModule, MatIconModule],
  templateUrl: './toggle-tipo-acceso.component.html',
  styleUrl: './toggle-tipo-acceso.component.css'
})
export class ToggleTipoAccesoComponent {
  @Input() esTicket: boolean = true;
  @Output() tipoAccesoChange = new EventEmitter<boolean>();

  onTipoAccesoChange(value: boolean) {
    this.tipoAccesoChange.emit(value);
  }
}
