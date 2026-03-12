import type {
  CreateProyectoRequest,
  CreateResponsableRequest,
  CreateTareaRequest,
  DashboardResumenDto,
  ProyectoDetalleDto,
  ProyectoDto,
  ResponsableDto,
  TareaDto,
  UpdateProyectoRequest,
  UpdateResponsableRequest,
  UpdateTareaRequest,
} from './types'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? '/api'

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...init,
    headers: {
      'Content-Type': 'application/json',
      ...(init?.headers ?? {}),
    },
  })

  if (!response.ok) {
    let message = `Error ${response.status}`
    try {
      const errorBody = (await response.json()) as { message?: string }
      if (errorBody.message) {
        message = errorBody.message
      }
    } catch {
      message = response.statusText || message
    }

    throw new Error(message)
  }

  if (response.status === 204) {
    return undefined as T
  }

  return (await response.json()) as T
}

export const api = {
  obtenerDashboard: () => request<DashboardResumenDto>('/dashboard/resumen'),

  obtenerProyectos: (termino?: string) =>
    request<ProyectoDto[]>(`/proyectos${termino ? `?termino=${encodeURIComponent(termino)}` : ''}`),
  obtenerProyectoPorId: (id: string) => request<ProyectoDetalleDto>(`/proyectos/${id}`),
  crearProyecto: (payload: CreateProyectoRequest) =>
    request<ProyectoDto>('/proyectos', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  actualizarProyecto: (id: string, payload: UpdateProyectoRequest) =>
    request<ProyectoDto>(`/proyectos/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    }),
  eliminarProyecto: (id: string) =>
    request<void>(`/proyectos/${id}`, {
      method: 'DELETE',
    }),

  obtenerTareas: (query?: URLSearchParams) => request<TareaDto[]>(`/tareas${query ? `?${query.toString()}` : ''}`),
  obtenerTareaPorId: (id: string) => request<TareaDto>(`/tareas/${id}`),
  crearTarea: (payload: CreateTareaRequest) =>
    request<TareaDto>('/tareas', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  actualizarTarea: (id: string, payload: UpdateTareaRequest) =>
    request<TareaDto>(`/tareas/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    }),
  eliminarTarea: (id: string) =>
    request<void>(`/tareas/${id}`, {
      method: 'DELETE',
    }),

  obtenerResponsables: (termino?: string) =>
    request<ResponsableDto[]>(`/responsables${termino ? `?termino=${encodeURIComponent(termino)}` : ''}`),
  crearResponsable: (payload: CreateResponsableRequest) =>
    request<ResponsableDto>('/responsables', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  actualizarResponsable: (id: string, payload: UpdateResponsableRequest) =>
    request<ResponsableDto>(`/responsables/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    }),
  eliminarResponsable: (id: string) =>
    request<void>(`/responsables/${id}`, {
      method: 'DELETE',
    }),

  asignarResponsableAProyecto: (proyectoId: string, responsableId: string, rol: string) =>
    request<void>(`/asignaciones/proyectos/${proyectoId}/responsables/${responsableId}`, {
      method: 'POST',
      body: JSON.stringify({ rol }),
    }),
  removerResponsableDeProyecto: (proyectoId: string, responsableId: string) =>
    request<void>(`/asignaciones/proyectos/${proyectoId}/responsables/${responsableId}`, {
      method: 'DELETE',
    }),
  asignarResponsableATarea: (tareaId: string, responsableId: string) =>
    request<void>(`/asignaciones/tareas/${tareaId}/responsables/${responsableId}`, {
      method: 'POST',
    }),
  desasignarResponsableDeTarea: (tareaId: string) =>
    request<void>(`/asignaciones/tareas/${tareaId}/responsables`, {
      method: 'DELETE',
    }),
}
