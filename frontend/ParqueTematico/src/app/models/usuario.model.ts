export interface Usuario {
    id: number;
    nombre: string;
    apellido: string;
    email: string;
    roles: string[];
    pulsera?: string;
    fechaNacimiento: Date | null;
    membresia?: string;
    puntos: number;
}