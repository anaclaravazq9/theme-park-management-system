export interface RecompensaCreacion {
    nombre: string;
    descripcion: string;
    costoPuntos: number;
    cantidadDisponible: number;
    nivelMembresiaRequerido?: string | null;
}
