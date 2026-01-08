export interface Incidencia {
    id: number,
    nombre: string,
    descripcion: string,
    fecha: Date | null,
    fechaFin?: Date | null
}