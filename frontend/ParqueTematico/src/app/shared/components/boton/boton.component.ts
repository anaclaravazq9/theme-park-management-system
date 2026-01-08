import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIcon, MatIconModule } from "@angular/material/icon";

@Component({
  selector: 'app-boton',
  imports: [CommonModule, MatButtonModule, MatIconModule],
  templateUrl: './boton.component.html',
  styleUrls: ['./boton.component.css']
})

export class BotonComponent {
  @Input() label: string = '';
  @Input() icon?: string;
  @Input() color: 'primary' | 'warn' | 'accent' = 'primary';
  @Input() type: 'button' | 'submit' | 'reset' = 'button';
  @Input() disabled: boolean = false;
  @Output() click = new EventEmitter<void>();
}
