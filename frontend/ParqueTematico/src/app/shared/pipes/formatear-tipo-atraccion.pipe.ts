import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'formatearTipoAtraccion',
  standalone: true
})
export class FormatearTipoAtraccionPipe implements PipeTransform {
  transform(tipo: string): string {
    const formatos: { [key: string]: string } = {
      'MontanaRusa': 'Montaña Rusa',
      'Espectaculo': 'Espectáculo',
      'ZonaInteractiva': 'Zona Interactiva',
      'Simulador': 'Simulador',
    };
    return formatos[tipo] || tipo;
  }
}
