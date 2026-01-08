import { Component, Input, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-exito',
  standalone: true,
  imports: [CommonModule, MatIconModule, MatCardModule],
  templateUrl: './exito.component.html',
  styleUrls: ['./exito.component.css']
})
export class ExitoComponent {
  @Input() mensaje: string | null | undefined = null;
}
