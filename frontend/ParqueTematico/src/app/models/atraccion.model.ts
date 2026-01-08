import { Incidencia } from "./incidencia.model";

export interface Atraccion {
    id: number,
    nombre: string,
    tipoDeAtraccion: string,
    edadMinima: number,
    capacidadMaxima: number,
    capacidadLibre: number,
    descripcion: string,
    incidenciasActivas: Incidencia[]
}