export type EstadoProyecto = "Planificado" | "EnCurso" | "EnRiesgo" | "Completado" | "Cancelado"
export type EstadoTarea = "PorHacer" | "EnProgreso" | "EnRevision" | "Hecha" | "Bloqueada"
export type PrioridadTarea = "Baja" | "Media" | "Alta" | "Critica"

export interface ProyectoDto {
  id: string
  codigo: string
  nombre: string
  descripcion?: string | null
  estado: EstadoProyecto
  fechaInicioUtc: string
  fechaFinUtc?: string | null
  totalTareas: number
  totalResponsables: number
}

export interface ProyectoResponsableDto {
  responsableId: string
  nombreCompleto: string
  correoElectronico: string
  rol: string
}

export interface TareaResumenDto {
  id: string
  titulo: string
  estado: EstadoTarea
  prioridad: PrioridadTarea
  responsableId?: string | null
}

export interface ProyectoDetalleDto {
  id: string
  codigo: string
  nombre: string
  descripcion?: string | null
  estado: EstadoProyecto
  fechaInicioUtc: string
  fechaFinUtc?: string | null
  creadoEnUtc: string
  actualizadoEnUtc?: string | null
  responsables: ProyectoResponsableDto[]
  tareas: TareaResumenDto[]
}

export interface TareaDto {
  id: string
  proyectoId: string
  proyectoNombre: string
  responsableId?: string | null
  responsableNombre?: string | null
  titulo: string
  descripcion?: string | null
  estado: EstadoTarea
  prioridad: PrioridadTarea
  fechaCreacionUtc: string
  fechaActualizacionUtc?: string | null
  fechaVencimientoUtc?: string | null
}

export interface ResponsableDto {
  id: string
  nombreCompleto: string
  correoElectronico: string
  activo: boolean
  totalTareasAsignadas: number
  totalProyectosAsignados: number
  creadoEnUtc: string
}

export interface DashboardEstadoTareaDto {
  estado: EstadoTarea
  total: number
}

export interface DashboardCargaResponsableDto {
  responsableId: string
  nombreCompleto: string
  totalTareasAbiertas: number
}

export interface DashboardResumenDto {
  totalProyectos: number
  proyectosActivos: number
  totalTareas: number
  tareasAbiertas: number
  tareasVencidas: number
  kanban: DashboardEstadoTareaDto[]
  cargaResponsables: DashboardCargaResponsableDto[]
  generadoEnUtc: string
}

export interface CreateProyectoRequest {
  nombre: string
  descripcion?: string
  fechaInicioUtc?: string
  fechaFinUtc?: string
}

export interface UpdateProyectoRequest {
  nombre: string
  descripcion?: string
  estado: EstadoProyecto
  fechaInicioUtc: string
  fechaFinUtc?: string
}

export interface CreateTareaRequest {
  proyectoId: string
  responsableId?: string
  titulo: string
  descripcion?: string
  estado: EstadoTarea
  prioridad: PrioridadTarea
  fechaVencimientoUtc?: string
}

export type UpdateTareaRequest = CreateTareaRequest

export interface CreateResponsableRequest {
  nombreCompleto: string
  correoElectronico: string
  activo: boolean
}

export type UpdateResponsableRequest = CreateResponsableRequest
