import { Component, Input, OnInit, TemplateRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';

export interface ColumnaTabla<T = Record<string, unknown>> {
  campo: keyof T | string;
  titulo: string;
  icono?: string;
  tipo?: 'texto' | 'fecha' | 'numero' | 'puntos' | 'personalizado';
  colorCondicional?: (valor: string | number | Date | boolean) => string;
  template?: TemplateRef<unknown>;
}

export interface ConfiguracionTabla<T = Record<string, unknown>> {
  columnas: ColumnaTabla<T>[];
  datos: T[];
  claseFilas?: string;
  mostrarHover?: boolean;
}

@Component({
  selector: 'app-tabla-generica',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatIconModule,
    MatCardModule
  ],
  templateUrl: './tabla-generica.component.html',
  styleUrls: ['./tabla-generica.component.css']
})
export class TablaGenericaComponent<T = Record<string, unknown>> implements OnInit {
  @Input() configuracion!: ConfiguracionTabla<T>;
  @Input() claseTabla: string = 'tabla-generica';

  columnasVisibles: string[] = [];

  ngOnInit(): void {
    this.columnasVisibles = this.configuracion.columnas.map(col => 
      typeof col.campo === 'string' ? col.campo : String(col.campo)
    );
  }

  obtenerCampoString(columna: ColumnaTabla<T>): string {
    return typeof columna.campo === 'string' ? columna.campo : String(columna.campo);
  }



  obtenerValor(objeto: T, campo: keyof T | string): unknown {
    if (typeof campo === 'string' && campo.includes('.')) {
      return campo.split('.').reduce((obj: unknown, key: string) => {
        return obj && typeof obj === 'object' && key in obj ? 
          (obj as Record<string, unknown>)[key] : undefined;
      }, objeto);
    }
    
    return objeto[campo as keyof T];
  }

  obtenerValorComoFecha(objeto: T, campo: keyof T | string): Date | null {
    const valor = this.obtenerValor(objeto, campo);
    if (valor instanceof Date) {
      return valor;
    }
    if (typeof valor === 'string') {
      return new Date(valor);
    }
    return null;
  }

  obtenerValorComoNumero(objeto: T, campo: keyof T | string): number {
    const valor = this.obtenerValor(objeto, campo);
    if (typeof valor === 'number') {
      return valor;
    }
    if (typeof valor === 'string') {
      return parseFloat(valor) || 0;
    }
    return 0;
  }

  obtenerIconoPuntos(objeto: T, campo: keyof T | string): string {
    const valor = this.obtenerValorComoNumero(objeto, campo);
    return valor > 0 ? 'add_circle' : 'remove_circle';
  }

  formatearPuntos(objeto: T, campo: keyof T | string): string {
    const valor = this.obtenerValorComoNumero(objeto, campo);
    return valor > 0 ? `+${valor}` : valor.toString();
  }



  obtenerClaseCelda(elemento: T, columna: ColumnaTabla<T>): string {
    if (columna.tipo === 'puntos') {
      return 'puntos-cell';
    }
    return '';
  }

  obtenerColorCondicional(elemento: T, columna: ColumnaTabla<T>): Record<string, boolean> {
    if (columna.colorCondicional) {
      const valor = this.obtenerValor(elemento, columna.campo);
      const color = columna.colorCondicional(valor as string | number | Date | boolean);
      return { [color]: true };
    }
    
    if (columna.tipo === 'puntos') {
      const valor = this.obtenerValor(elemento, columna.campo) as number;
      return {
        'positivos': valor > 0,
        'negativos': valor < 0
      };
    }
    
    return {};
  }
}