export interface Recompensa {
    id : number,
    nombre: string,
    descripcion: string,
    costoPuntos: number,
    cantidadDisponible: number,
    nivelMembresiaRequerido?: string | null;
}