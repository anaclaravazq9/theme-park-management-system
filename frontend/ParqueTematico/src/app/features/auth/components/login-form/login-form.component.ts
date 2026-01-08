import { Component, effect, inject, OnInit } from '@angular/core'; 
import { CommonModule } from '@angular/common'; 
import { FormsModule } from '@angular/forms'; 
import { MatFormFieldModule } from '@angular/material/form-field'; 
import { MatInputModule } from '@angular/material/input'; 
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { Router, RouterModule } from '@angular/router';
import { ServicioAuthService } from '../../../../core/services/servicio-auth.service';
import { BotonComponent } from "../../../../shared/components/boton/boton.component";
import { FormTextComponent } from "../../../../shared/components/form-text/form-text.component";

@Component({ 
  selector: 'app-login', 
  standalone: true, 
  imports: [CommonModule, FormsModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatProgressSpinnerModule, MatCardModule, MatIconModule, ErrorComponent, CargandoComponent, RouterModule, BotonComponent, FormTextComponent], 
  templateUrl: './login-form.component.html', 
  styleUrls: ['./login-form.component.css'] }) 
  
  export class LoginComponent implements OnInit { 
    private servicioAuth = inject(ServicioAuthService); 
    private router = inject(Router);
    
    email = ''; 
    contrasena = ''; 

    estaCargando = this.servicioAuth.estaCargando; 
    error = this.servicioAuth.error; 

    mostrarContrasena = false;

    constructor() {
      effect(() => {
        if (this.servicioAuth.hayUsuarioLogueado()) {
        this.router.navigate(['/inicio']);
      }
    });
    }

    ngOnInit(): void {
      if(this.servicioAuth.error()){
        this.servicioAuth.error.set('');
      }
    }

    login() { 
      this.servicioAuth.login(this.email, this.contrasena); 
    }

    toggleMostrarContrasena() {
      this.mostrarContrasena = !this.mostrarContrasena;
    }
  }