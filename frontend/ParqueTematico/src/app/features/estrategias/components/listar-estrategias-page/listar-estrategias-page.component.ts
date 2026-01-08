import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { ServicioEstrategiasService } from '../../services/servicio-estrategias.service';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { ExitoComponent } from '../../../../shared/components/exito/exito.component';
import { VacioMensajeComponent } from '../../../../shared/components/vacio-mensaje/vacio-mensaje.component';
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";

@Component({
  selector: 'app-listar-estrategias-page',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatIconModule,
    MatButtonModule,
    CargandoComponent,
    ErrorComponent,
    ExitoComponent,
    VacioMensajeComponent,
    TituloPageComponent
],
  templateUrl: './listar-estrategias-page.component.html',
  styleUrl: './listar-estrategias-page.component.css'
})
export class ListarEstrategiasPageComponent implements OnInit {
  private servicioEstrategias = inject(ServicioEstrategiasService);

  estrategias = this.servicioEstrategias.estrategias;
  estrategiaActiva = this.servicioEstrategias.estrategiaActiva;
  estaCargando = this.servicioEstrategias.estaCargando;
  error = this.servicioEstrategias.error;
  cambioExitoso = this.servicioEstrategias.cambioExitoso;

  ngOnInit() {
    this.resetearEstados();
    this.cargarDatos();
  }

  resetearEstados() {
    this.cambioExitoso.set(false);
    this.error.set(null);
  }

  cargarDatos() {
    this.servicioEstrategias.obtenerEstrategiaActiva();
    this.servicioEstrategias.cargarEstrategias();
  }

  cambiarEstrategia(nombreEstrategia: string) {
    this.servicioEstrategias.cambiarEstrategiaActiva(nombreEstrategia);
    
    setTimeout(() => {
      this.cambioExitoso.set(false);
    }, 3000);
  }

  esEstrategiaActiva(estrategia: string): boolean {
    return this.estrategiaActiva() === estrategia;
  }
}
