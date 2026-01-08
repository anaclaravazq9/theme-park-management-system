import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-no-encontrado-page',
  imports: [CommonModule, MatIconModule, RouterModule],
  templateUrl: './no-encontrado-page.component.html',
  styleUrls: ['./no-encontrado-page.component.css']
})
export class NoEncontradoPageComponent {
}
