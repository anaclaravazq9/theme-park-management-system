import { Atraccion } from "./atraccion.model";

export interface Evento {
    id : number,
    nombre: string,
    fechaInicio: Date,
    fechaFin: Date,
    aforo: number,
    cuposDisponibles: number,
    costoAdicional: number,
    atraccionesIncluidas : Atraccion[]
}