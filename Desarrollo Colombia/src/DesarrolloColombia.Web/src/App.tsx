import { useCallback, useEffect, useMemo, useState } from 'react'
import { api } from './api'
import type {
  DashboardResumenDto,
  EstadoProyecto,
  EstadoTarea,
  PrioridadTarea,
  ProyectoDetalleDto,
  ProyectoDto,
  ResponsableDto,
  TareaDto,
} from './types'

type View = 'dashboard' | 'proyectos' | 'tareas' | 'responsables'

const ESTADOS_PROYECTO: EstadoProyecto[] = ['Planificado', 'EnCurso', 'EnRiesgo', 'Completado', 'Cancelado']
const ESTADOS_TAREA: EstadoTarea[] = ['PorHacer', 'EnProgreso', 'EnRevision', 'Bloqueada', 'Hecha']
const PRIORIDADES_TAREA: PrioridadTarea[] = ['Baja', 'Media', 'Alta', 'Critica']

function App() {
  const [view, setView] = useState<View>('dashboard')
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const [dashboard, setDashboard] = useState<DashboardResumenDto | null>(null)
  const [proyectos, setProyectos] = useState<ProyectoDto[]>([])
  const [tareas, setTareas] = useState<TareaDto[]>([])
  const [responsables, setResponsables] = useState<ResponsableDto[]>([])

  const [selectedProyectoId, setSelectedProyectoId] = useState('')
  const [proyectoDetalle, setProyectoDetalle] = useState<ProyectoDetalleDto | null>(null)

  const [projectEditId, setProjectEditId] = useState<string | null>(null)
  const [proyectoForm, setProyectoForm] = useState({
    nombre: '',
    descripcion: '',
    estado: 'Planificado' as EstadoProyecto,
    fechaInicio: '',
    fechaFin: '',
  })

  const [taskEditId, setTaskEditId] = useState<string | null>(null)
  const [tareaForm, setTareaForm] = useState({
    proyectoId: '',
    responsableId: '',
    titulo: '',
    descripcion: '',
    estado: 'PorHacer' as EstadoTarea,
    prioridad: 'Media' as PrioridadTarea,
    fechaVencimiento: '',
  })

  const [responsableEditId, setResponsableEditId] = useState<string | null>(null)
  const [responsableForm, setResponsableForm] = useState({
    nombreCompleto: '',
    correoElectronico: '',
    activo: true,
  })

  const [asignacionProyecto, setAsignacionProyecto] = useState({
    responsableId: '',
    rol: 'Colaborador',
  })

  const [asignacionTarea, setAsignacionTarea] = useState<Record<string, string>>({})

  const kanban = useMemo(() => {
    const seed: Record<EstadoTarea, TareaDto[]> = {
      PorHacer: [],
      EnProgreso: [],
      EnRevision: [],
      Bloqueada: [],
      Hecha: [],
    }

    for (const task of tareas) {
      seed[task.estado].push(task)
    }

    return seed
  }, [tareas])

  const cargarDetalleProyecto = useCallback(async (id: string) => {
    try {
      const detail = await api.obtenerProyectoPorId(id)
      setProyectoDetalle(detail)
    } catch {
      setProyectoDetalle(null)
    }
  }, [])

  const refrescarTodo = useCallback(async () => {
    setLoading(true)
    setError('')
    try {
      const [dash, proys, tasks, users] = await Promise.all([
        api.obtenerDashboard(),
        api.obtenerProyectos(),
        api.obtenerTareas(),
        api.obtenerResponsables(),
      ])

      setDashboard(dash)
      setProyectos(proys)
      setTareas(tasks)
      setResponsables(users)

      if (selectedProyectoId) {
        await cargarDetalleProyecto(selectedProyectoId)
      }
    } catch (e) {
      setError(obtenerMensajeError(e))
    } finally {
      setLoading(false)
    }
  }, [cargarDetalleProyecto, selectedProyectoId])

  useEffect(() => {
    void refrescarTodo()
  }, [refrescarTodo])

  useEffect(() => {
    if (!selectedProyectoId) {
      setProyectoDetalle(null)
      return
    }

    void cargarDetalleProyecto(selectedProyectoId)
  }, [cargarDetalleProyecto, selectedProyectoId])

  async function guardarProyecto(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError('')

    try {
      if (projectEditId) {
        await api.actualizarProyecto(projectEditId, {
          nombre: proyectoForm.nombre,
          descripcion: proyectoForm.descripcion || undefined,
          estado: proyectoForm.estado,
          fechaInicioUtc: toIso(proyectoForm.fechaInicio) ?? new Date().toISOString(),
          fechaFinUtc: toIso(proyectoForm.fechaFin),
        })
      } else {
        await api.crearProyecto({
          nombre: proyectoForm.nombre,
          descripcion: proyectoForm.descripcion || undefined,
          fechaInicioUtc: toIso(proyectoForm.fechaInicio) ?? new Date().toISOString(),
          fechaFinUtc: toIso(proyectoForm.fechaFin),
        })
      }

      limpiarProyectoForm()
      await refrescarTodo()
    } catch (e) {
      setError(obtenerMensajeError(e))
    }
  }

  function editarProyecto(proyecto: ProyectoDto) {
    setProjectEditId(proyecto.id)
    setProyectoForm({
      nombre: proyecto.nombre,
      descripcion: proyecto.descripcion ?? '',
      estado: proyecto.estado,
      fechaInicio: toInputDate(proyecto.fechaInicioUtc),
      fechaFin: toInputDate(proyecto.fechaFinUtc),
    })
    setView('proyectos')
  }

  async function eliminarProyecto(id: string) {
    if (!confirm('Se eliminara el proyecto y todas sus tareas. Continuar?')) {
      return
    }

    try {
      await api.eliminarProyecto(id)
      if (selectedProyectoId === id) {
        setSelectedProyectoId('')
      }
      await refrescarTodo()
    } catch (e) {
      setError(obtenerMensajeError(e))
    }
  }

  function limpiarProyectoForm() {
    setProjectEditId(null)
    setProyectoForm({
      nombre: '',
      descripcion: '',
      estado: 'Planificado',
      fechaInicio: '',
      fechaFin: '',
    })
  }

  async function guardarTarea(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError('')

    try {
      const payload = {
        proyectoId: tareaForm.proyectoId,
        responsableId: tareaForm.responsableId || undefined,
        titulo: tareaForm.titulo,
        descripcion: tareaForm.descripcion || undefined,
        estado: tareaForm.estado,
        prioridad: tareaForm.prioridad,
        fechaVencimientoUtc: toIso(tareaForm.fechaVencimiento),
      }

      if (taskEditId) {
        await api.actualizarTarea(taskEditId, payload)
      } else {
        await api.crearTarea(payload)
      }

      limpiarTareaForm()
      await refrescarTodo()
    } catch (e) {
      setError(obtenerMensajeError(e))
    }
  }

  function editarTarea(tarea: TareaDto) {
    setTaskEditId(tarea.id)
    setTareaForm({
      proyectoId: tarea.proyectoId,
      responsableId: tarea.responsableId ?? '',
      titulo: tarea.titulo,
      descripcion: tarea.descripcion ?? '',
      estado: tarea.estado,
      prioridad: tarea.prioridad,
      fechaVencimiento: toInputDate(tarea.fechaVencimientoUtc),
    })
    setView('tareas')
  }

  async function eliminarTarea(id: string) {
    if (!confirm('Se eliminara la tarea. Continuar?')) {
      return
    }

    try {
      await api.eliminarTarea(id)
      await refrescarTodo()
    } catch (e) {
      setError(obtenerMensajeError(e))
    }
  }

  function limpiarTareaForm() {
    setTaskEditId(null)
    setTareaForm({
      proyectoId: '',
      responsableId: '',
      titulo: '',
      descripcion: '',
      estado: 'PorHacer',
      prioridad: 'Media',
      fechaVencimiento: '',
    })
  }

  async function guardarResponsable(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError('')

    try {
      if (responsableEditId) {
        await api.actualizarResponsable(responsableEditId, responsableForm)
      } else {
        await api.crearResponsable(responsableForm)
      }

      limpiarResponsableForm()
      await refrescarTodo()
    } catch (e) {
      setError(obtenerMensajeError(e))
    }
  }

  function editarResponsable(item: ResponsableDto) {
    setResponsableEditId(item.id)
    setResponsableForm({
      nombreCompleto: item.nombreCompleto,
      correoElectronico: item.correoElectronico,
      activo: item.activo,
    })
    setView('responsables')
  }

  async function eliminarResponsable(id: string) {
    if (!confirm('Se eliminara el responsable. Continuar?')) {
      return
    }

    try {
      await api.eliminarResponsable(id)
      await refrescarTodo()
    } catch (e) {
      setError(obtenerMensajeError(e))
    }
  }

  function limpiarResponsableForm() {
    setResponsableEditId(null)
    setResponsableForm({
      nombreCompleto: '',
      correoElectronico: '',
      activo: true,
    })
  }

  async function asignarMiembroProyecto() {
    if (!selectedProyectoId || !asignacionProyecto.responsableId) {
      return
    }

    try {
      await api.asignarResponsableAProyecto(selectedProyectoId, asignacionProyecto.responsableId, asignacionProyecto.rol)
      setAsignacionProyecto({ responsableId: '', rol: 'Colaborador' })
      await refrescarTodo()
      await cargarDetalleProyecto(selectedProyectoId)
    } catch (e) {
      setError(obtenerMensajeError(e))
    }
  }

  async function removerMiembroProyecto(responsableId: string) {
    if (!selectedProyectoId) {
      return
    }

    try {
      await api.removerResponsableDeProyecto(selectedProyectoId, responsableId)
      await refrescarTodo()
      await cargarDetalleProyecto(selectedProyectoId)
    } catch (e) {
      setError(obtenerMensajeError(e))
    }
  }

  async function asignarResponsableTarea(tareaId: string) {
    const responsableId = asignacionTarea[tareaId]
    if (!responsableId) {
      return
    }

    try {
      await api.asignarResponsableATarea(tareaId, responsableId)
      await refrescarTodo()
    } catch (e) {
      setError(obtenerMensajeError(e))
    }
  }

  async function desasignarResponsableTarea(tareaId: string) {
    try {
      await api.desasignarResponsableDeTarea(tareaId)
      await refrescarTodo()
    } catch (e) {
      setError(obtenerMensajeError(e))
    }
  }

  return (
    <div className="shell">
      <header className="hero">
        <div>
          <p className="eyebrow">Desarrollo Colombia</p>
          <h1>Control total de proyectos y tareas</h1>
          <p className="subtitle">Flujo estilo Jira, backend .NET 8 + SQLite y tablero operativo en tiempo real.</p>
        </div>
        <button className="ghost-button" onClick={() => void refrescarTodo()}>
          Refrescar datos
        </button>
      </header>

      <nav className="tabs">
        {(['dashboard', 'proyectos', 'tareas', 'responsables'] as View[]).map((tab) => (
          <button key={tab} className={view === tab ? 'tab active' : 'tab'} onClick={() => setView(tab)}>
            {tab}
          </button>
        ))}
      </nav>

      {error && <div className="alert">{error}</div>}
      {loading && <div className="loading">Cargando informacion...</div>}

      {!loading && view === 'dashboard' && dashboard && (
        <section className="grid">
          <article className="panel metrics">
            <h2>Resumen operativo</h2>
            <div className="metric-grid">
              <div>
                <strong>{dashboard.totalProyectos}</strong>
                <span>Proyectos</span>
              </div>
              <div>
                <strong>{dashboard.proyectosActivos}</strong>
                <span>Activos</span>
              </div>
              <div>
                <strong>{dashboard.totalTareas}</strong>
                <span>Tareas</span>
              </div>
              <div>
                <strong>{dashboard.tareasAbiertas}</strong>
                <span>Abiertas</span>
              </div>
              <div>
                <strong>{dashboard.tareasVencidas}</strong>
                <span>Vencidas</span>
              </div>
            </div>
          </article>

          <article className="panel">
            <h2>Kanban por estado</h2>
            <div className="kanban-grid">
              {ESTADOS_TAREA.map((estado) => (
                <div key={estado} className="kanban-column">
                  <header>
                    <span>{estado}</span>
                    <strong>{kanban[estado].length}</strong>
                  </header>
                  <div className="kanban-cards">
                    {kanban[estado].slice(0, 4).map((task) => (
                      <article key={task.id} className="mini-task">
                        <h4>{task.titulo}</h4>
                        <p>{task.proyectoNombre}</p>
                      </article>
                    ))}
                  </div>
                </div>
              ))}
            </div>
          </article>

          <article className="panel">
            <h2>Carga por responsable</h2>
            <div className="list-stack">
              {dashboard.cargaResponsables.map((item) => (
                <div className="list-row" key={item.responsableId}>
                  <span>{item.nombreCompleto}</span>
                  <strong>{item.totalTareasAbiertas} tareas</strong>
                </div>
              ))}
            </div>
          </article>
        </section>
      )}

      {!loading && view === 'proyectos' && (
        <section className="grid split">
          <article className="panel">
            <h2>{projectEditId ? 'Editar proyecto' : 'Nuevo proyecto'}</h2>
            <form className="form" onSubmit={guardarProyecto}>
              <input
                placeholder="Nombre del proyecto"
                value={proyectoForm.nombre}
                onChange={(e) => setProyectoForm((prev) => ({ ...prev, nombre: e.target.value }))}
                required
              />
              <textarea
                placeholder="Descripcion"
                value={proyectoForm.descripcion}
                onChange={(e) => setProyectoForm((prev) => ({ ...prev, descripcion: e.target.value }))}
              />
              <div className="form-row">
                <select
                  value={proyectoForm.estado}
                  onChange={(e) => setProyectoForm((prev) => ({ ...prev, estado: e.target.value as EstadoProyecto }))}
                >
                  {ESTADOS_PROYECTO.map((estado) => (
                    <option key={estado} value={estado}>
                      {estado}
                    </option>
                  ))}
                </select>
                <input
                  type="date"
                  value={proyectoForm.fechaInicio}
                  onChange={(e) => setProyectoForm((prev) => ({ ...prev, fechaInicio: e.target.value }))}
                />
                <input
                  type="date"
                  value={proyectoForm.fechaFin}
                  onChange={(e) => setProyectoForm((prev) => ({ ...prev, fechaFin: e.target.value }))}
                />
              </div>
              <div className="actions">
                <button type="submit" className="primary-button">
                  {projectEditId ? 'Actualizar proyecto' : 'Crear proyecto'}
                </button>
                {projectEditId && (
                  <button type="button" className="ghost-button" onClick={limpiarProyectoForm}>
                    Cancelar
                  </button>
                )}
              </div>
            </form>
          </article>

          <article className="panel">
            <h2>Portafolio de proyectos</h2>
            <div className="list-stack">
              {proyectos.map((item) => (
                <div className="project-card" key={item.id}>
                  <div>
                    <p className="pill">{item.codigo}</p>
                    <h3>{item.nombre}</h3>
                    <p>{item.descripcion || 'Sin descripcion'}</p>
                  </div>
                  <div className="meta-row">
                    <span>{item.estado}</span>
                    <span>{item.totalTareas} tareas</span>
                    <span>{item.totalResponsables} responsables</span>
                  </div>
                  <div className="actions">
                    <button className="ghost-button" onClick={() => setSelectedProyectoId(item.id)}>
                      Ver detalle
                    </button>
                    <button className="ghost-button" onClick={() => editarProyecto(item)}>
                      Editar
                    </button>
                    <button className="danger-button" onClick={() => void eliminarProyecto(item.id)}>
                      Eliminar
                    </button>
                  </div>
                </div>
              ))}
            </div>
          </article>

          <article className="panel full-row">
            <h2>Detalle del proyecto</h2>
            {!proyectoDetalle && <p>Selecciona un proyecto para ver responsables y tareas.</p>}
            {proyectoDetalle && (
              <>
                <h3>{proyectoDetalle.nombre}</h3>
                <p>{proyectoDetalle.descripcion || 'Sin descripcion'}</p>
                <div className="form-row">
                  <select
                    value={asignacionProyecto.responsableId}
                    onChange={(e) => setAsignacionProyecto((prev) => ({ ...prev, responsableId: e.target.value }))}
                  >
                    <option value="">Selecciona responsable</option>
                    {responsables
                      .filter((r) => r.activo)
                      .map((r) => (
                        <option key={r.id} value={r.id}>
                          {r.nombreCompleto}
                        </option>
                      ))}
                  </select>
                  <input
                    value={asignacionProyecto.rol}
                    onChange={(e) => setAsignacionProyecto((prev) => ({ ...prev, rol: e.target.value }))}
                    placeholder="Rol en el proyecto"
                  />
                  <button className="primary-button" onClick={() => void asignarMiembroProyecto()}>
                    Asignar
                  </button>
                </div>
                <div className="list-stack compact">
                  {proyectoDetalle.responsables.map((r) => (
                    <div className="list-row" key={r.responsableId}>
                      <span>
                        {r.nombreCompleto} - {r.rol}
                      </span>
                      <button className="danger-button" onClick={() => void removerMiembroProyecto(r.responsableId)}>
                        Quitar
                      </button>
                    </div>
                  ))}
                </div>
              </>
            )}
          </article>
        </section>
      )}

      {!loading && view === 'tareas' && (
        <section className="grid split">
          <article className="panel">
            <h2>{taskEditId ? 'Editar tarea' : 'Nueva tarea'}</h2>
            <form className="form" onSubmit={guardarTarea}>
              <select
                value={tareaForm.proyectoId}
                onChange={(e) => setTareaForm((prev) => ({ ...prev, proyectoId: e.target.value }))}
                required
              >
                <option value="">Selecciona proyecto</option>
                {proyectos.map((p) => (
                  <option key={p.id} value={p.id}>
                    {p.nombre}
                  </option>
                ))}
              </select>
              <select
                value={tareaForm.responsableId}
                onChange={(e) => setTareaForm((prev) => ({ ...prev, responsableId: e.target.value }))}
              >
                <option value="">Sin responsable</option>
                {responsables
                  .filter((r) => r.activo)
                  .map((r) => (
                    <option key={r.id} value={r.id}>
                      {r.nombreCompleto}
                    </option>
                  ))}
              </select>
              <input
                placeholder="Titulo"
                value={tareaForm.titulo}
                onChange={(e) => setTareaForm((prev) => ({ ...prev, titulo: e.target.value }))}
                required
              />
              <textarea
                placeholder="Descripcion"
                value={tareaForm.descripcion}
                onChange={(e) => setTareaForm((prev) => ({ ...prev, descripcion: e.target.value }))}
              />
              <div className="form-row">
                <select
                  value={tareaForm.estado}
                  onChange={(e) => setTareaForm((prev) => ({ ...prev, estado: e.target.value as EstadoTarea }))}
                >
                  {ESTADOS_TAREA.map((estado) => (
                    <option key={estado} value={estado}>
                      {estado}
                    </option>
                  ))}
                </select>
                <select
                  value={tareaForm.prioridad}
                  onChange={(e) => setTareaForm((prev) => ({ ...prev, prioridad: e.target.value as PrioridadTarea }))}
                >
                  {PRIORIDADES_TAREA.map((prio) => (
                    <option key={prio} value={prio}>
                      {prio}
                    </option>
                  ))}
                </select>
                <input
                  type="date"
                  value={tareaForm.fechaVencimiento}
                  onChange={(e) => setTareaForm((prev) => ({ ...prev, fechaVencimiento: e.target.value }))}
                />
              </div>

              <div className="actions">
                <button type="submit" className="primary-button">
                  {taskEditId ? 'Actualizar tarea' : 'Crear tarea'}
                </button>
                {taskEditId && (
                  <button type="button" className="ghost-button" onClick={limpiarTareaForm}>
                    Cancelar
                  </button>
                )}
              </div>
            </form>
          </article>

          <article className="panel">
            <h2>Backlog operativo</h2>
            <div className="list-stack">
              {tareas.map((task) => (
                <div className="task-card" key={task.id}>
                  <div>
                    <h3>{task.titulo}</h3>
                    <p>{task.proyectoNombre}</p>
                    <p>{task.descripcion || 'Sin descripcion'}</p>
                  </div>
                  <div className="meta-row">
                    <span>{task.estado}</span>
                    <span>{task.prioridad}</span>
                    <span>{task.responsableNombre || 'Sin responsable'}</span>
                  </div>
                  <div className="form-row">
                    <select
                      value={asignacionTarea[task.id] ?? task.responsableId ?? ''}
                      onChange={(e) =>
                        setAsignacionTarea((prev) => ({
                          ...prev,
                          [task.id]: e.target.value,
                        }))
                      }
                    >
                      <option value="">Sin responsable</option>
                      {responsables
                        .filter((r) => r.activo)
                        .map((r) => (
                          <option key={r.id} value={r.id}>
                            {r.nombreCompleto}
                          </option>
                        ))}
                    </select>
                    <button className="primary-button" onClick={() => void asignarResponsableTarea(task.id)}>
                      Asignar
                    </button>
                    <button className="ghost-button" onClick={() => void desasignarResponsableTarea(task.id)}>
                      Limpiar
                    </button>
                  </div>
                  <div className="actions">
                    <button className="ghost-button" onClick={() => editarTarea(task)}>
                      Editar
                    </button>
                    <button className="danger-button" onClick={() => void eliminarTarea(task.id)}>
                      Eliminar
                    </button>
                  </div>
                </div>
              ))}
            </div>
          </article>
        </section>
      )}

      {!loading && view === 'responsables' && (
        <section className="grid split">
          <article className="panel">
            <h2>{responsableEditId ? 'Editar responsable' : 'Nuevo responsable'}</h2>
            <form className="form" onSubmit={guardarResponsable}>
              <input
                placeholder="Nombre completo"
                value={responsableForm.nombreCompleto}
                onChange={(e) => setResponsableForm((prev) => ({ ...prev, nombreCompleto: e.target.value }))}
                required
              />
              <input
                type="email"
                placeholder="Correo electronico"
                value={responsableForm.correoElectronico}
                onChange={(e) => setResponsableForm((prev) => ({ ...prev, correoElectronico: e.target.value }))}
                required
              />
              <label className="check-row">
                <input
                  type="checkbox"
                  checked={responsableForm.activo}
                  onChange={(e) => setResponsableForm((prev) => ({ ...prev, activo: e.target.checked }))}
                />
                Responsable activo
              </label>
              <div className="actions">
                <button type="submit" className="primary-button">
                  {responsableEditId ? 'Actualizar responsable' : 'Crear responsable'}
                </button>
                {responsableEditId && (
                  <button type="button" className="ghost-button" onClick={limpiarResponsableForm}>
                    Cancelar
                  </button>
                )}
              </div>
            </form>
          </article>

          <article className="panel">
            <h2>Equipo responsable</h2>
            <div className="list-stack">
              {responsables.map((item) => (
                <div className="project-card" key={item.id}>
                  <div>
                    <h3>{item.nombreCompleto}</h3>
                    <p>{item.correoElectronico}</p>
                  </div>
                  <div className="meta-row">
                    <span>{item.activo ? 'Activo' : 'Inactivo'}</span>
                    <span>{item.totalProyectosAsignados} proyectos</span>
                    <span>{item.totalTareasAsignadas} tareas</span>
                  </div>
                  <div className="actions">
                    <button className="ghost-button" onClick={() => editarResponsable(item)}>
                      Editar
                    </button>
                    <button className="danger-button" onClick={() => void eliminarResponsable(item.id)}>
                      Eliminar
                    </button>
                  </div>
                </div>
              ))}
            </div>
          </article>
        </section>
      )}
    </div>
  )
}

function toInputDate(value?: string | null): string {
  if (!value) {
    return ''
  }

  const date = new Date(value)
  if (Number.isNaN(date.getTime())) {
    return ''
  }

  return date.toISOString().slice(0, 10)
}

function toIso(value: string): string | undefined {
  if (!value) {
    return undefined
  }

  return new Date(`${value}T00:00:00Z`).toISOString()
}

function obtenerMensajeError(error: unknown): string {
  if (error instanceof Error) {
    return error.message
  }

  return 'Ocurrio un error inesperado.'
}

export default App
