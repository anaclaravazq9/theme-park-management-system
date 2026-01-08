import { Component, EventEmitter, Input, Output } from '@angular/core';
import { MatOption } from "@angular/material/core";
import { MatSelect, MatLabel, MatFormField } from "@angular/material/select";

@Component({
  selector: 'app-membresia-select',
  standalone: true,
  imports: [MatOption, MatSelect, MatLabel, MatFormField],
  templateUrl: './membresia-select.component.html',
  styleUrl: './membresia-select.component.css'
})
export class MembresiaSelectComponent {
  @Input() valor: string | undefined;
  @Input() admiteNingunaOpcion: boolean = false;
  @Input() label: string = 'Membresía';
  @Output() valorChange = new EventEmitter<string | undefined>();
}
