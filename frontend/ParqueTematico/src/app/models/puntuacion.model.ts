export interface RegistroPuntuacion {
  fecha: string;
  puntos: number;
  origen: string;
  estrategiaActiva: string;
}

export interface HistorialPuntuacionResponse {
  historial: RegistroPuntuacion[];
}