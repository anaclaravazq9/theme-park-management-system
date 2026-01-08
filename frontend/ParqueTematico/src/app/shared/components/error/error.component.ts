import { Component, effect, Input, WritableSignal, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-error',
  standalone: true,
  imports: [CommonModule, MatIconModule, MatCardModule],
  templateUrl: './error.component.html',
  styleUrls: ['./error.component.css']
})
export class ErrorComponent {
  @Input({ required: true }) mensaje!: WritableSignal<string | null>;
  visible = signal(false);

  constructor() {
    effect(() => {
      const msg = this.mensaje();  
      this.visible.set(!!msg);
    });
  }

  cerrar() {
    this.visible.set(false);
    this.mensaje.set(null);
  }
}