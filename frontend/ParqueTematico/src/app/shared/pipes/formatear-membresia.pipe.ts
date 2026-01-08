import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'formatearMembresia',
  standalone: true
})
export class FormatearMembresiaPipe implements PipeTransform {
  transform(valor: string | undefined | null): string {
    if (!valor) return '—';
    
    switch (valor.toUpperCase()) {
      case 'ESTANDAR':
        return 'Estándar';
      case 'PREMIUM':
        return 'Premium';
      case 'VIP':
        return 'VIP';
      default:
        return valor;
    }
  }
}
