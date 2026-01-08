import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AutoregistroFormComponent } from '../../components/autoregistro-form/autoregistro-form.component';
import { Router } from '@angular/router';

@Component({
  selector: 'app-autoregistro-page',
  standalone: true,
  imports: [CommonModule, AutoregistroFormComponent],
  templateUrl: './autoregistro-page.component.html',
  styleUrls: ['./autoregistro-page.component.css']
})
export class AutoregistroPageComponent implements OnInit {
  private router = inject(Router);

  ngOnInit() {
    // Si ya hay usuario logueado, redirige a /inicio
    if (localStorage.getItem('token') != null) {
      this.router.navigate(['/inicio']);
    }
  }
}
