export interface Canje {
    id: number;
    recompensaId: number;
    recompensaNombre: string;
    recompensaDescripcion: string;
    costoPuntos: number;
    cantidadDisponible: number;
    nivelMembresiaRequerido: string | null;
    fechaCanje: string;
    visitanteId: number;
}
