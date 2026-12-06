from pathlib import Path
from collections import Counter

ROOT = Path(__file__).resolve().parents[2]
groups = []
def group(title, prefix, scope, ref, table, test, owner, rows):
    data=[]
    for line in rows.strip().splitlines():
        req, state, evidence = line.split('|',2)
        data.append(dict(id=f'{prefix}-{len(data)+1:02}', req=req, state={'C':'COMPLETO','P':'PARCIAL','F':'NO IMPLEMENTADO','N':'NO VERIFICADO'}[state], evidence=evidence))
    groups.append((title,scope,ref,table,test,owner,data))

group('Mantenimiento de Servicios','SER','oficial',
 'Controllers/ServiciosController.cs: Index, Detalle, Crear, Editar, Guardar; WashLabs.Services/Implementations/ServicioService.cs: ListarAsync, ObtenerAsync, FormularioAsync, GuardarAsync; WashLabs.Data/Repositories/ServicioRepository.cs; Views/Servicios',
 'dbo.Servicios (falta ImagenUrl)', 'Lectura estática; lectura-servicios.txt (fallo SQL 207); sql-resultados.txt', 'Paula', '''
Listar todos los servicios|P|Consulta sin filtro Activo implementada; ListarAsync falla por ImagenUrl inexistente.
Consultar detalle completo|P|Detalle y mapper implementados; ObtenerAsync selecciona columna inexistente.
Crear servicio|P|Formulario, imagen obligatoria y SaveChangesAsync presentes; esquema impide persistencia con imagen. No se hizo POST.
Modificar servicio|P|Editar y GuardarAsync presentes; lectura previa falla por columna faltante.
Precargar correctamente valores al editar|P|ToFormulario copia campos e imagen; consulta previa no funciona en esta BD.
Nombre|C|Columna real; seis nombres leídos en SQL; Required y StringLength(120).
Descripción|C|Columna real y binding Razor; Required y StringLength(700); inspección de contrato.
Tarifa o precio|C|Seis tarifas reales mayores que cero; decimal y Range desde 0.01.
Duración en horas o minutos|C|DuracionMinutos real: 40,60,120,90,120,240; etiqueta en minutos.
Dos atributos adicionales|C|TipoLavado y NivelDetalle en BD, DTO, mapper, formulario y detalle.
Insertar imagen|P|ImagenService guarda archivo y retorna URL; Servicios.ImagenUrl no existe en BD.
Reemplazar imagen|P|nuevaImagen reemplaza actual; bloqueado por esquema y sin POST aislado.
Mostrar imagen persistida|P|Partial _ServicioImagen usa ImagenUrl; no puede leerse ni persistirse en esquema local.
Validación de nombre y descripción|P|Required, longitudes y nombre duplicado; no se ejecutó formulario autenticado.
Validación de precio|P|Range mayor que cero y hasta dos decimales en servicio; sin POST aislado.
Validación de duración|P|Range(1,int.MaxValue); sin prueba POST ni ejecución del servicio con guardado.
Validación de campos adicionales|P|Expresiones regulares TipoLavado y NivelDetalle; sin recorrido autenticado.
Validación de archivos de imagen|P|Tamaño 2MB, extensión, MIME y firmas PNG/JPEG/WEBP; no decodifica completamente el archivo.
Mensajes de errores comprensibles|P|Mensajes por campo en español; error SQL de lectura queda como excepción y genera 500.
Confirmación de operaciones|P|TempData Exito y redirección presentes; no se ejecutó operación de escritura.
Cambios visibles en listado|P|Redirect a Index y consulta real; listado actualmente bloqueado por esquema.
Cambios visibles en detalle|P|Detalle consulta BD; actualmente falla por esquema.
Más de tres servicios precargados|C|Consulta real: seis servicios. No confundir con diez del informe histórico de Paula.
Persistencia real en SQL Server|P|Repositorio SaveChangesAsync real; código y esquema están desalineados. Ningún guardado ejecutado.
''')
group('Mantenimiento de Productos','PRO','oficial',
 'Controllers/ProductosController.cs: Index, Detalle, Mantenimiento, DetalleMantenimiento, Crear, Editar, Guardar; WashLabs.Services/Implementations/ProductoService.cs; WashLabs.Data/Repositories/ProductoRepository.cs; WashLabs.Services/Mappers/ProductoMapper.cs; Views/Productos',
 'dbo.Productos, dbo.CategoriasProducto, dbo.CriteriosProducto, dbo.OpcionesCriterioProducto', 'lectura-servicios.txt; pruebas-lectura.txt; http.txt; inspección estática', 'Paula', '''
Listado completo|C|ListarTodosAsync devuelve siete productos reales, sin filtro Activo; comprobador ejecutado.
Detalle completo|C|ObtenerMantenimientoAsync de los siete ejecutado; detalle público ID1 HTTP200; Razor muestra categoría, marca, presentación y SKU.
Crear producto|P|Formulario y repositorio implementados; no se hizo POST en ausencia de entorno aislado y respaldo.
Editar producto|P|Mapper y actualización explícita implementados; no se hizo POST.
Precargar todos los campos|C|FormularioAsync ejecutado para siete productos; mapper incluye nombre, descripción, categoría, precio, marca, presentación, SKU, activo e imagen.
Nombre|C|Columna y siete valores reales; Required, binding y detalle implementados.
Descripción|C|Columna, DTO, formulario y detalle presentes; detalle público ejecutado.
Categoría desde BD|C|Siete categorías reales; precarga consulta ListarCategoriasMantenimientoAsync y valida ID seleccionado.
Precio|C|Decimal real de siete productos; contrato y detalle público consultados.
Dos atributos adicionales|C|Marca y Presentacion obligatorias, columnas reales y mostradas en detalle.
Carga de imagen|P|URL y archivos implementados; carga nueva no ejecutada.
Reemplazo de imagen|P|Guardar usa nuevaImagen sobre URL anterior; sin POST aislado.
Conservación de imagen existente|P|Controller descarta URL manipulada y servicio conserva actual si no hay archivo; no se ejecutó edición.
Validación de nombre|P|Required y máximo120; sin formulario administrativo autenticado.
Validación de precio|P|Range mayor que cero y precisión decimal en backend; sin POST aislado.
Validación de categoría|P|Range y CategoriaExisteAsync; consulta acepta categorías existentes incluso inactivas; contrastar política requerida.
Validación de SKU|P|Regex, longitud, consulta duplicado y manejo 2601/2627; sin prueba concurrente nueva.
Validación de imagen|P|Servicio compartido comprueba firma básica y tamaño; corrupción con firma válida no descartada por decodificador.
Mensajes de validación|P|Summary y spans por campo; no se comprobó interacción cliente.
Guardado real|P|SaveChangesAsync implementado; ningún alta o cambio ejecutado durante auditoría.
Actualización visible del listado|P|Redirect a Mantenimiento y lectura SQL; no se ejecutó actualización.
Actualización visible del detalle|P|Detalle lee SQL real; no se ejecutó actualización.
Más de tres productos precargados|C|Siete productos reales consultados.
Conservación catálogo público Avance3|C|GET Productos y Detalle/1 HTTP200; prueba de lectura confirma siete detalles y categorías.
Conservación kit personalizado y relaciones|P|Kit ID1 EsPersonalizable=true, cuatro criterios y ocho opciones reales; repositorio de edición no sobrescribe EsPersonalizable ni elimina criterios. Flujo de compra personalizado no probado.
''')
group('Mantenimiento de Sucursales','SUC','oficial',
 'Controllers/SucursalesController.cs: Index, Detalle, Crear, Editar, Guardar; WashLabs.Services/Implementations/SucursalAdministracionService.cs: FormularioAsync, CargarEncargadosAsync, GuardarAsync; WashLabs.Data/Repositories/SucursalAdministracionRepository.cs: EncargadosAsync, GuardarTransaccionAsync; Views/Sucursales',
 'dbo.Sucursales, dbo.Usuarios (SucursalId), dbo.Roles', 'lectura-servicios.txt; sql-resultados.txt; inspección estática', 'Sebastián', '''
Listar todas las sucursales|C|ListarAsync ejecutado: tres sucursales, incluye encargados reales.
Mostrar detalle completo|C|ObtenerAsync ejecutado para todas; DTO y vista incluyen cinco campos y encargados.
Crear sucursal|P|Alta y validación implementadas; no ejecutada con escritura.
Editar sucursal|P|Actualización implementada; no ejecutada con escritura.
Precargar datos existentes|C|FormularioAsync ejecutado para tres sucursales, nombres y número de encargados coinciden.
Nombre|C|Columna real y tres nombres SQL; contrato y mapper revisados.
Descripción|C|Columna real, DTO, mapper y binding revisados.
Teléfono|C|Columna real y contrato del formulario; no se prueba edición.
Dirección exacta|C|Columna Direccion, DTO y textarea; no se verifica exactitud geográfica externa.
Correo electrónico|C|Columna Correo, DTO y formulario; sin afirmar entregabilidad.
Asignación múltiple de encargados|P|Colección EncargadoIds y selección mediante checkboxes; BD actual tiene uno por sucursal; no se realizó asignación múltiple.
Mostrar solo encargados disponibles al crear|C|Consulta filtra rol Encargado activo y SucursalId null; FormularioAsync(null) ejecutado: cero disponibles, consistente con BD.
Editar muestra libres y asignados a esa sucursal|C|Predicado EncargadosAsync revisado; precarga ejecutada para tres sucursales y conserva asignados.
No asignar encargado a dos sucursales|P|Usuario tiene única FK SucursalId; elegibilidad dentro de Serializable y applock. Carrera real no ejecutada.
Permitir múltiples encargados en sucursal|P|FK de varios usuarios a misma sucursal y bucle de asignación; falta prueba de escritura aislada.
Validación de correo|P|EmailAddress y validación de objeto backend; sin envío de formulario.
Validación de teléfono|P|DataAnnotations y validación backend; sin envío de formulario.
Validación de campos|P|Required, longitudes, duplicados e IDs; sin prueba de escritura aislada.
Persistencia transaccional de asignaciones|P|Serializable, applock global y CommitAsync; no se ejecutó transacción de escritura.
Resultados visibles después de crear|P|TempData y RedirectToAction Index; alta no ejecutada.
Resultados visibles después de modificar|P|Consulta SQL y redirección; edición no ejecutada.
Más de tres sucursales precargadas|P|Solo tres: San José, Alajuela y Heredia. Falta al menos una para mínimo cuatro.
''')
group('Usuarios y roles','USR','oficial',
 'Controllers/CuentaController.cs: Registrarse, Entrar; Controllers/UsuariosController.cs: CambiarRol; WashLabs.Services/Implementations/CuentaService.cs; WashLabs.Data/Repositories/CuentaRepository.cs: RegistrarAsync; WashLabs.Data/Repositories/UsuarioRepository.cs: CambiarRolAsync; Program.cs: OnValidatePrincipal',
 'dbo.Usuarios, dbo.Roles, dbo.Sucursales', 'pruebas-unitarias.txt (20); pruebas-usuarios.txt (28); sql-resultados.txt; http.txt; lectura estática', 'Sebastián', '''
Registro de usuarios|P|GET Registrarse HTTP200; RegistrarAsync fuerza Cliente desde BD y hash Identity. No se registró usuario.
Roles Administrador Encargado Cliente|C|Tres roles reales, DTO de usuarios coincide con SQL en las28 comprobaciones.
Administrador funcional existente|P|Hay administrador activo; pruebas en memoria reconocen administrador. No se usaron credenciales reales ni sesión administrativa.
Cambio de rol autorizado|P|Controller Authorize Administrador, antiforgery y validación de actor en repository; no se ejecutó cambio.
Imposibilidad de escalar privilegios como Cliente|P|Registro fija Cliente; cambiar rol exige Administrador y revalida actor. Falta prueba HTTP con cliente real.
Encargados reales en BD|C|Tres sucursales con un encargado cada una; datos reales consultados.
Un encargado solo pertenece a una sucursal|C|Columna única Usuarios.SucursalId con FK; diseño permite cero o una asignación por usuario.
Sucursales obtienen encargados reales|C|Include Usuarios y consulta por Rol.Nombre; lecturas de detalle y precarga ejecutadas.
Autorización correcta de mantenimientos|P|Anónimos reciben302 en los cuatro módulos. Servicios/Sucursales/Horarios requieren Administrador; Productos permite también Encargado: confirmar si enunciado restringe a administrador.
''')
group('Mantenimiento de Horarios y Bloqueos','AGE','oficial',
 'Controllers/HorariosController.cs: Index, CrearHorario, CrearBloqueo, DetalleHorario, DetalleBloqueo, Guardar; WashLabs.Services/Implementations/AgendaAdministracionService.cs: GuardarAsync, ValidarConflictos; WashLabs.Data/Repositories/AgendaAdministracionRepository.cs: GuardarTransaccionAsync; Views/Horarios',
 'dbo.HorariosSucursal, dbo.BloqueosAgenda, dbo.Citas, dbo.Sucursales', 'lectura-servicios.txt (lecturas SQL y reglas puras); sql-resultados.txt; inspección estática', 'Sebastián', '''
Selector de sucursal|C|ListarAsync(null) devuelve tres sucursales reales; select Razor revisado.
Listado horarios por sucursal|C|Consulta ejecutada para tres sucursales: seis por sucursal,18 total.
Listado bloqueos por sucursal|C|Consulta ejecutada devuelve cero en las tres; estado vacío real, sin inventar registros.
Detalle completo horario|C|HorarioAsync ejecutado para18 horarios; DTO incluye sucursal, día, vigencia e intervalo.
Detalle completo bloqueo|P|Método y vista implementados; no existen bloqueos para comprobar detalle real.
Crear horario|P|Guarda vigencia desde=hasta=fecha con día semanal; no se hizo POST ni INSERT.
Crear bloqueo|P|Alta específica por fecha y actor implementada; no se hizo POST ni INSERT.
Fecha|C|DateOnly y columna date;18 vigencias reales consultadas; formulario de creación por fecha.
Hora inicial|C|TimeOnly y columna time; intervalos reales leídos; binding presente.
Hora final|C|TimeOnly y columna time; intervalos reales leídos; binding presente.
Sucursal|C|FK y filtro SQL por SucursalId; lecturas por sucursal ejecutadas.
Fecha igual o posterior a actual|P|Hoy usa Central America Standard Time y GuardarAsync rechaza fecha pasada; no se ejecutó POST.
Hora inicial menor que final|P|GuardarAsync y restricción SQL lo exigen; no se ejecutó alta inválida.
Impedir horario contra horario|C|ValidarConflictos ejecutado con cruce horario: rechazo. Prueba pura, no concurrente SQL.
Impedir bloqueo contra bloqueo|C|ValidarConflictos ejecutado con cruce bloqueo: rechazo. Prueba pura.
Impedir horario contra bloqueo|C|ValidarConflictos ejecutado, horario sobre bloqueo rechazado.
Impedir bloqueo contra horario|C|ValidarConflictos ejecutado, bloqueo sobre horario rechazado.
Mensaje específico sobreposición de horarios|C|Rama devuelve El horario seleccionado se superpone con otro horario registrado para esta sucursal; revisión literal.
Mensaje específico sobreposición de bloqueos|C|Rama devuelve El bloqueo seleccionado se superpone con otro bloqueo registrado para esta sucursal; revisión literal.
Mensaje específico conflicto horario y bloqueo|C|Mensajes distintos para cada dirección del conflicto; ramas ejecutadas en prueba pura.
Validación por sucursal|C|Queries filtran SucursalId; regla pura rechaza sucursal inactiva. Guardado SQL no probado.
Horarios contiguos sin traslape|C|Comparaciones estrictas menor que, no menor o igual; contiguos aceptados en ambas variantes puras.
Evitar registros concurrentes contradictorios|P|Serializable y sp_getapplock por sucursal; reservas usan otro flujo y trigger. No se ejecutó carrera SQL entre altas/reservas.
Guardado real en BD|P|SaveChangesAsync y CommitAsync implementados; guardado no ejecutado.
Información actualizada listados y detalles|P|Lecturas reales correctas para horarios existentes; no se realizó alta para comprobar actualización.
Más de tres horarios de prueba|C|18 horarios reales; todos recurrentes de lunes a sábado.
Más de tres bloqueos de prueba|F|Cero bloqueos reales; scripts proponen datos, no aplicados en esta auditoría.
''')
group('Vehículos y matrículas','VEH','propuesta',
 'Controllers/VehiculosController.cs: Index, Crear, ClienteActual; Controllers/ReservasController.cs; WashLabs.Services/Implementations/OperacionService.cs: VehiculosAsync, RegistrarVehiculoAsync; WashLabs.Data/Repositories/OperacionRepository.cs: VehiculosAsync, RegistrarVehiculoAsync, AsignarVehiculoAsync; WashLabs.Data/Repositories/ReservaRepository.cs',
 'dbo.Vehiculos, dbo.Usuarios, dbo.Citas', 'sql-resultados.txt; lectura-servicios.txt; inspección estática; sin alta ni sesión cliente', 'Sebastián', '''
Registrar vehículos de clientes|P|DTO, formulario, normalización y SaveChangesAsync; no se registró vehículo. Debió estar en Avance3.
Relación vehículo cliente|C|Vehiculos.ClienteId con FK real y navegación; cinco filas. Estructura Avance2, uso Avance3.
Matrícula o placa identificadora|C|Matricula varchar y UNIQUE UQ_Vehiculos_Matricula; normaliza mayúsculas. Avance3.
Asociación vehículo y citas|C|Citas.VehiculoId FK real,13 citas; consulta de vehículos ajenos devuelve cero. Avance3.
Diferenciar vehículos del mismo cliente|C|PK VehiculoId y UNIQUE matrícula independientes de ClienteId; contrato devuelve vehículos y marca/modelo. Avance3.
Persistencia real|C|Cinco vehículos y referencias de citas existentes verificadas en SQL; no acredita un alta nueva. Avance3.
Consultar vehículos|C|VehiculosAsync ejecutado mediante WashPointsAsync: dos vehículos activos de clientes activos. Avance3.
Consultar matrícula asociada a reserva|P|Reserva mapper incluye vehículo; consultas de reservas fallan por Servicios.ImagenUrl. Avance3.
Impedir acceso a vehículos ajenos|P|ClienteActual filtra y sobrescribe ClienteId al crear; repository comprueba propiedad al reservar/asignar. Falta sesión cliente y ataque IDOR ejecutado. Avance3.
''')
group('Acumulación WashPoints','WPA','propuesta',
 'WashLabs.Data/Repositories/OperacionRepository.cs: CompletarCitaAsync; WashLabs.Services/Implementations/OperacionService.cs: WashPointsAsync; SQL dbo.TR_Citas_WashPoints; docs/auditoria-evidencias/trigger-washpoints.txt',
 'dbo.Citas, dbo.EstadosCita, dbo.MovimientosWashPoints, dbo.TarjetasWashPoints, dbo.Vehiculos', 'sql-resultados.txt; trigger-washpoints.txt; lectura-servicios.txt; sin completar citas', 'Sebastián', '''
Acumulación independiente por matrícula|C|Tarjeta única por VehiculoId; movimientos con tarjeta/ciclo; dos tarjetas con saldos SQL3 y1. Avance3.
Un lavado por cita correctamente completada|P|Cuatro completadas y cuatro ACUMULA existentes; trigger y método implementados. No se completó cita nueva. Avance3.
No sumar citas pendientes|P|Trigger requiere estado4 y transición; cero movimientos en estado distinto de Completada. No se probó transición nueva. Avance3.
No sumar citas canceladas|P|Predicado de completado excluye Cancelada; no hay citas canceladas en datos actuales. Avance3.
No sumar citas no asistidas|P|Predicado excluye No asistió; no hay caso real de ese estado para ejecutar. Avance3.
No duplicar acumulación de misma cita|P|UNIQUE filtrado UX_MovimientosWP_CitaAcumula, NOT EXISTS y conteo duplicados vacío; no se repitió completado concurrente. Avance3.
Consultar cantidad de lavados|C|WashPointsAsync ejecutado: saldos visibles0 y1 para dos vehículos/clientes activos. SQL total incluye tarjeta de vehículo o cliente inactivo. Avance3.
Historial básico de lavados|C|DTO MovimientoLavadoDTO y details Razor; consulta real suma movimientos al saldo en vehículos activos. Avance3.
Relación movimientos con citas y vehículos|C|FK Movimiento a Cita y Tarjeta, Tarjeta a Vehiculo; cuatro movimientos reales. Estructuras Avance2, uso Avance3.
Persistencia de movimientos|C|Cuatro registros ACUMULA en SQL; no se generaron movimientos durante revisión. Avance3.
Validación de estados de cita|P|Repositorio usa nombres; trigger usa ID4 hardcodeado. Datos actuales coherentes pero portabilidad y transición requieren prueba aislada. Avance3.
''')
group('Tarjeta digital WashPoints','WPT','propuesta',
 'Views/WashPoints/Index.cshtml; Controllers/WashPointsController.cs: Index; WashLabs.Services/Implementations/OperacionService.cs: WashPointsAsync; WashLabs.Data/Repositories/OperacionRepository.cs: VehiculosAsync',
 'dbo.Vehiculos, dbo.TarjetasWashPoints, dbo.ConfiguracionWashPoints, dbo.MovimientosWashPoints', 'lectura-servicios.txt; inspección Razor; http.txt solo302 anónimo; sin sesión real ni revisión visual', 'Paula', '''
Mostrar matrícula|P|Razor puntos.Vehiculo.Matricula y DTO desde SQL; página autenticada no ejecutada. Funcional Avance4.
Mostrar lavados acumulados|P|Razor puntos.Lavados y DTO real verificado; página autenticada no ejecutada. Avance4.
Mostrar progreso sobre10|P|Meta SQL activa=10 y texto Lavados/Meta; no se renderizó sesión. Avance4.
Indicador visual de0 a10|P|Bucle wash-stamps hasta Meta y clase earned; no hay prueba visual de0,9,10. Avance4.
Mostrar lavados faltantes|P|Math.Max(0,Meta-Lavados); sin render autenticado ejecutado. Avance4.
Datos desde SQL Server|C|WashPointsAsync ejecutado contra BD real; meta y saldos consultados sin hardcode de progreso. Avance4.
Tarjeta vinculada al vehículo correcto|C|UNIQUE VehiculoId y navegación en DTO Map(v); consulta real pasa comprobación saldo/historial. Avance4.
Progreso independiente por matrícula|C|Cada tarjeta FK a un vehículo y movimientos propios; consulta real devuelve saldos separados. Avance4.
Diseño identidad WashLabs|P|Vista usa logo, loyalty-card y CSS del sitio; aspecto responsive y render con sesión no verificados. Avance4.
''')
group('Recompensas','WPR','propuesta',
 'SQL dbo.TR_Citas_WashPoints y dbo.sp_WashPoints_CanjearRecompensa; WashLabs.Data/Entities/RecompensaWashPoints.cs; WashLabs.Data/Context/WashLabsDbContext.cs; Views/WashPoints/Index.cshtml',
 'dbo.ConfiguracionWashPoints, dbo.TarjetasWashPoints, dbo.RecompensasWashPoints, dbo.MovimientosWashPoints', 'trigger-washpoints.txt; procedimiento-canje.txt; modulos-y-rutas.txt; sql-resultados.txt; inspección; ningún caso de10 ni canje ejecutado', 'Sebastián', '''
Detectar matrícula que alcanza10 lavados|P|Trigger compara saldo con MetaLavados activa; meta10 real. Ninguna tarjeta llega a10. Funcional Avance4.
Generar recompensa disponible|P|Trigger inserta DISPONIBLE con descripción configurada; tabla tiene cero filas; generación no ejecutada. Avance4.
Vincular recompensa a matrícula|P|FK TarjetaWashPointsId más vehículo/matrícula; estructura existe, sin recompensa real para comprobar. Avance2 estructura; Avance4 función.
Registrar estado de recompensa|P|Columna Estado y trigger DISPONIBLE; falta ciclo de estados operativo desde aplicación. Avance4.
Impedir duplicados en mismo ciclo|P|UNIQUE UQ_RecompensasWP_TarjetaCiclo y NOT EXISTS; sin prueba de límite/concurrencia. Avance4.
Permitir utilizar recompensa|P|Existe dbo.sp_WashPoints_CanjearRecompensa sin acción, servicio ni repositorio que lo invoque. No ejecutado; no disponible desde aplicación. Avance4.
Registrar utilización|P|Procedimiento actualiza FechaCanje/Estado e inserta CANJE; aplicación no lo invoca ni hay canjes reales. Avance4.
Reiniciar o iniciar ciclo tras uso|P|Procedimiento incrementa CicloActual y reinicia saldo/disponibilidad; no integrado ni ejecutado. Avance4.
Conservar trazabilidad del ciclo anterior|P|Columnas Ciclo y tabla histórica existen; no hay segundo ciclo ni flujo completo. Avance4.
Mostrar estado real de recompensa|F|DTO contiene RecompensaDisponible y descripción, pero vista de tarjeta no los muestra; no consulta estados de recompensas. Avance4.
''')
group('Asistente virtual guiado','ASI','propuesta',
 'Controllers/AsistenteController.cs: Index, Categorias, Consulta, Pregunta; WashLabs.Services/Implementations/OperacionService.cs: CategoriasAsistenteAsync, PreguntaAsync; WashLabs.Data/Repositories/OperacionRepository.cs; Views/Asistente; Views/Shared/_AsistenteWidget.cshtml; wwwroot/js/site.js: categories, question, read, failed',
 'dbo.CategoriasAsistente, dbo.PreguntasAsistente, dbo.OpcionesAsistente (RespuestaFinal, SiguientePreguntaId)', 'http.txt; asistente-categorias.json; lectura-servicios.txt; sql-resultados.txt; revisión JS/Razor sin clics de navegador', 'Paula', '''
Interfaz integrada|C|GET Asistente HTTP200 y partial widget en layout; interfaz en página completa verificable por HTTP. Funcional Avance4.
Categorías desde BD|C|Cinco categorías SQL, GET Categorias HTTP200 y JSON guardado. Estructura Avance2; función Avance4.
Preguntas desde BD|C|Cinco preguntas SQL; consulta inicial ID1 HTTP200 y comprobador recorre cinco. Avance4.
Respuestas desde BD|C|Nueve opciones con RespuestaFinal en SQL; comprobador valida salida en cada opción. Avance4.
Opciones seleccionables|P|details/summary y botones JS generados desde JSON; sin clic interactivo ejecutado. Avance4.
Navegación entre preguntas|P|SiguientePreguntaId y botón Continuar implementados; datos actuales solo cinco preguntas iniciales y sin enlaces efectivos a siguiente pregunta. Avance4.
Respuesta final correspondiente|C|PreguntaAsync mapea opción/respuesta de BD; cinco preguntas con salidas revisadas y API consultada. No acredita clic de widget. Avance4.
Regresar o reiniciar|P|Volver a temas en Razor y handler restart en JS; interacción no ejecutada. Avance4.
Manejo de rutas sin respuesta|P|404 para consulta inexistente ejecutado; JS muestra error/reintento y caso sin opciones. Opción sin texto ni siguiente no tiene aviso específico. Avance4.
Información sobre servicios|C|Categoría Servicios con tipos y duración; respuesta SQL real. Avance4.
Información sobre horarios|C|Categoría Horarios y sucursales real; respuesta orienta a consultas. Horarios exactos no se calculan por el asistente. Avance4.
Información sobre citas|C|Reservaciones tiene consultar y finalizar; respuestas en BD. Avance4.
Información sobre productos|C|Categoría Productos y respuesta persistida; comprobador ejecutado. Avance4.
Información sobre WashPoints|P|Tres respuestas persistidas; afirma recompensa al10 pero canje no implementado y estado no visible. Avance4.
Funciona sin API de inteligencia artificial|C|Flujo Controller-Service-Repository-SQL y fetch same-origin; no llamadas a proveedor IA en implementación revisada. Avance4.
No depende de respuestas hardcodeadas en JavaScript|C|Respuestas llegan de option.respuesta; solo mensajes de interfaz fijos. Avance4.
Diseño consistente con WashLabs|P|Widget, CSS y layout compartidos; no se verificó responsive ni interacción visual. Avance4.
Protección de datos personales|P|API devuelve contenido guiado sin datos de clientes, textContent y Razor codificado; endpoints públicos. Auditoría de acceso exhaustiva y revisión visual no ejecutadas. Avance4, endurecimiento final Avance5.
''')
group('Arquitectura, persistencia y seguridad','ARQ','general',
 'WashLabs.csproj; WashLabs.Data/WashLabs.Data.csproj; WashLabs.Data/Context/WashLabsDbContext.cs; Program.cs; DependencyInjection de Data/Services; Controllers; Services/ImagenService.cs',
 'Esquema dbo real; consultar sql-resultados.txt', 'Compilación Release; metadatos SQL; pruebas de lectura y revisión estática', 'Ambos', '''
Solución ASP.NET Core MVC .NET8|C|SDK Web, TargetFramework net8.0 y AddControllersWithViews; build Release aprobado.
SQL Server2019|N|Servidor real2022 16.0.1210.3 y compatibilidad BD160. UseCompatibilityLevel150 en EF no prueba ejecución en SQL2019.
Entity Framework Core8|C|Referencias EF8.0.31 y DbContext; compilación y consultas reales aprobadas parcialmente.
Configuración Database First|P|Entidades y FluentAPI reflejan esquema, sin migraciones EF; Servicios.ImagenUrl desalineada. No se ejecutó scaffold ni se reconstruyó BD desde cero.
Conexión funcional WashLabsDB|C|Conexión integrada desde User Secrets consultada sin imprimir cadena; DB_NAME=WashLabsDB.
Entidades y relaciones correctas|P|34 entidades EF y PK/FK SQL; columna Servicios.ImagenUrl ausente y reglas de ciclos incompletas.
Arquitectura por capas y flujo obligatorio|P|Mantenimientos siguen Controller-Service interface/implementation-Repository interface/implementation-DbContext-SQL; Data referencia DTO/ViewModels de Models y devuelve errores/callbacks de dominio, ImagenService web directo a filesystem. Trigger aporta reglas de negocio adicionales.
DTOs|C|DTOs de Producto, Servicio, Sucursal, Agenda y Operacion consumidos por servicios y vistas; lecturas reales.
Mappers|C|Mappers de administración y catálogo; precargas verificadas en productos y sucursales.
ViewModels|C|Formularios tipados y vistas Razor; build pasa.
Inyección de dependencias|C|Interfaces registradas AddScoped, AddDbContext; servidor inicia Development.
Consultas LINQ|C|Where Include OrderBy y proyecciones traducidas en lecturas reales; fallo específico por esquema en servicios/reservas.
Operaciones asíncronas|C|Task, await, ToListAsync, SaveChangesAsync y CancellationToken en capas revisadas.
Validaciones backend|P|DataAnnotations y reglas servicio/repository presentes; altas no ejecutadas en entorno aislado.
Validaciones frontend|P|ValidationScriptsPartial, spans, required/min/step y atributos no intrusivos; sin interacción real.
Antiforgery en POST|P|POST de cuenta, roles, catálogos, sucursales, agenda, vehículos y reservas tienen atributo; forms tag helpers. No se ejecutó petición negativa sin token.
Autorización administrativa|P|Anónimos302 ejecutado; controles por rol estáticos. Productos también habilita Encargado y no se contrastó el documento original.
Manejo correcto de errores|P|ExceptionHandler Production y validaciones; inicio Development500 muestra error de esquema. Falta prueba de Production y excepciones de filesystem no IOException.
Ausencia de datos de negocio hardcodeados|P|Catálogos y categorías desde BD; trigger usa EstadoCitaId4 y NombreCatalogo elimina prefijo específico A4 Paula. Auditar portabilidad.
Ausencia de credenciales en Git|N|Appsettings sin cadena y .gitignore protege secretos; no se encontró valor de conexión en archivos inspeccionados. No se realizó escaneo especializado completo de todos los blobs históricos; no certificar ausencia.
Compatibilidad con funcionalidades anteriores|P|Productos y facturas leídos; suite de regresión aborta al listar reservas por ImagenUrl faltante y Home500.
Integridad referencial|C|PK en todas tablas listadas; todas FK consultadas habilitadas y confiables; CitasVehiculoAjeno=0. No equivale a restauración íntegra comprobada.
Responsive|N|Existen CSS y capturas históricas390/768/1440 de Paula; ninguna prueba de navegador nueva ejecutada en este entorno.
Imágenes válidas y persistentes|P|Kit público servido HTTP200 y URLs reales en productos; cargas nuevas no probadas; Servicios falla por columna ausente.
''')
group('Git, documentos y entregables','EVI','general',
 'git status/branch/remote/log/fetch/diff; Evidencias/Avance4; BaseDatos; Database; docs/auditoria-evidencias/historial.txt',
 'No aplica salvo scripts SQL versionados', 'Comandos Git ejecutados; búsqueda local; consulta GitHub search_prs; inspección documentos Markdown históricos', 'Ambos', '''
Últimos cambios publicados de Paula identificados|C|Seis commits5530b64,41b6f3f,5879b7b,8e6b10b,07ae3fe,b280467; autora Paula y seis descendientes de68f50b2.
Integración segura de Paula|C|Rama auditoria creada desde68f50b2 y merge --ff-only a b280467;106 archivos; sin conflictos ni main modificado.
Preservar cambios locales y stash previo|C|Estado inicial limpio, no hubo nada que guardar. Stash previo3587ddb no aplicado ni borrado.
Pull Requests revisados|C|Conector get_pr_info confirma PR1 abierto, merged=false, base main ab84c4e y head Sebastián68f50b2. No se encontró PR de Paula en la búsqueda.
Mínimo10 commits reales equipo|C|HEAD contiene19 commits:10 Paula y9 Sebastián; tramo975823c..HEAD contiene12, con cambios funcionales y pruebas; sin contar stash ni inventar commits.
Scripts SQL de creación y carga|P|Hay scripts incrementales y semillas versionadas; consolidado Avance4 requiere esquema previo y backup. No se verificó restauración completa desde cero ni instalación SQL2019.
Documento propuesta corregida Avance1 PDF|N|No localizado en repositorio ni carpeta académica conocida consultada; se aplican criterios explícitos del usuario, sin contrastar PDF original.
Enunciado oficial Avance4 DOCX|N|No localizado en búsquedas locales realizadas; matrices derivadas de instrucción del usuario.
Documento entrega Avance4 DOCX|N|No localizado. REPORTE_FINAL_AVANCE4.md histórico no sustituye DOCX institucional ni firmas.
Entregable comprimido|N|No se encontró ZIP en árbol del repositorio inspeccionado; no se comprobó plataforma académica ni almacenamiento externo.
Evidencias Trello|N|Guia_Entrega.md indica capturas pendientes; no se accedió a tablero ni se generan evidencias.
Video|N|No localizado en repositorio; guía histórica lo marca pendiente. No se revisó enlace externo.
Autoevaluación|N|No se localizó documento verificable ni se contrastó entrega académica.
Firmas digitales|N|Sin DOCX/PDF de entrega ni certificados para verificar; guía histórica marca pendiente.
Estado documentación|P|Evidencias históricas afirman10 servicios/11 productos/4 sucursales/4 bloqueos; BD local actual6/7/3/0. Deben identificarse como resultados de otro entorno/fecha, no pruebas actuales.
''')

# Una operación implementada pero no ejecutada no equivale a una prueba parcial aprobada.
# El estado NO VERIFICADO conserva la evidencia estática sin declarar ausente el código.
sin_prueba_operativa = {
 'PRO': [3,4,11,12,13,14,15,16,17,19,20,21,22],
 'SUC': [3,4,11,14,15,16,17,18,19,20,21],
 'USR': [1,3,4,5,9],
 'AGE': [5,6,7,12,13,23,24,25],
 'VEH': [1,9],
 'WPT': [1,2,3,4,5,9],
 'ASI': [5,8,18],
}
nv_ids={f'{prefix}-{i:02}' for prefix,indices in sin_prueba_operativa.items() for i in indices}
for g in groups:
    for r in g[6]:
        if r['id'] in nv_ids:
            r['state']='NO VERIFICADO'
counts={scope:Counter(r['state'] for g in groups if g[1]==scope for r in g[6]) for scope in ('oficial','propuesta','general')}
def summary(scope):
    c=counts[scope];n=sum(c.values());pct=100*c['COMPLETO']/n
    return f"{pct:.2f}% ({c['COMPLETO']}/{n}); {c['PARCIAL']} parciales, {c['NO IMPLEMENTADO']} no implementados, {c['NO VERIFICADO']} no verificados"

intro=f'''# Auditoría integral Avance 4 y propuesta corregida WashPoints

Equipo: EvoGroup — Sebastián Ortiz Jiménez y María Paula Murillo Rosales.
Fecha de sesión: 1 de noviembre de 2026 (Costa Rica; la ejecución puede cruzar medianoche).

## Versión exacta y alcance

Rama auditada: `auditoria/avance4-washpoints-20261101`.
SHA del código: `b280467debd2dcd1749958739bb242a90a3080c6`.
Base local de Sebastián: `feature/avance4-sebastian`, `68f50b2`. Rama fuente Paula: `origin/feature/avance4-paula`.
`main` y `origin/main` permanecieron en `ab84c4e`; no contienen los avances posteriores. No hubo push, commits nuevos de implementación, cambios de arquitectura ni escrituras SQL.
El informe y sus evidencias son archivos nuevos sin commit y no forman parte del SHA del código.

La propuesta vigente auditada es **WashPoints – Programa de fidelización y asistente virtual guiado**. Se excluyen WashPass, membresías, diagnóstico e inspecciones mecánicas. Los tres PDF/DOCX nombrados no se localizaron en el árbol del repositorio ni en la ruta académica conocida consultada. No se exploró todo el disco ni se accedió a una plataforma de entrega. Se utilizaron los requisitos explícitos del encargo; estos indicadores son de esa lista, no una nota oficial contrastada con la rúbrica original.

## Resumen ejecutivo e indicadores

La integración de código está completa y compila, pero el entorno SQL no está actualizado para ese código: **falta `dbo.Servicios.ImagenUrl`**. Se reprodujo error SQL207 en el listado de servicios, en reservas y HTTP500 en Inicio. No se aplicó el script corrector porque la auditoría prohíbe modificar SQL.

El catálogo de productos y el asistente público responden; sucursales y agenda devuelven datos mediante servicios. Hay acumulación WashPoints real, un trigger de generación y un procedimiento de canje/siguiente ciclo en SQL. **El canje no está conectado a la aplicación**, no se probó y su lectura previa a la transacción permite una carrera de doble uso. La tarjeta no muestra el estado real de la recompensa; su interfaz autenticada no se probó con sesión real.

| Indicador separado | Cumplimiento estricto |
|---|---|
| Avance4 oficial: Servicios + Productos + Sucursales + Usuarios/Roles + Agenda | {summary('oficial')} |
| WashPoints y asistente comprometidos hasta Avance4 | {summary('propuesta')} |
| Arquitectura, seguridad, Git y entregables (fuera de ambos denominadores) | {summary('general')} |

Fórmula: COMPLETO / total de requisitos del ámbito ×100. PARCIAL y NO VERIFICADO aportan cero al numerador y permanecen en el denominador; no se infiere éxito de suites interrumpidas ni de capturas antiguas. COMPLETO puede acreditar un contrato, consulta o regla pura efectivamente inspeccionada/ejecutada, según la evidencia de su fila; no acredita automáticamente un recorrido de UI ni una escritura. PARCIAL indica código existente con función incompleta, fallo reproducido o comprobación operativa incompleta. NO IMPLEMENTADO indica ausencia concreta de una función/dato exigido; NO VERIFICADO indica falta de evidencia suficiente, sin concluir ausencia.

## Git e integración de Paula

Se ejecutaron `git status --short` (limpio), `git branch -a`, `git remote -v`, `git log --all --graph --oneline --decorate -30` y después `git fetch origin --prune`. Fetch descubrió la rama nueva de Paula; no se asumió que main la contenía.
La comparación `HEAD...origin/feature/avance4-paula` mostró seis commits exclusivamente a la derecha y ninguno a la izquierda. Autora y contenido concuerdan con el trabajo de Paula; no se puede acreditar identidad criptográfica de quien escribió cada cambio solo con la autoría Git.

| Commit de Paula exclusivo frente a Sebastián | Cambio |
|---|---|
|5530b64|Mantenimiento de servicios|
|41b6f3f|Mantenimiento de productos|
|5879b7b|Pruebas de servicios y productos|
|8e6b10b|Mejoras visuales, catálogo, facturación y evidencias|
|07ae3fe|Menú de mantenimiento|
|b280467|Servicios, imágenes y validaciones|

Se creó la rama de auditoría y se hizo `git merge --ff-only origin/feature/avance4-paula`: avance rápido de68f50b2 a b280467,106 archivos,2090 inserciones y44 eliminaciones. Inventario completo: [archivos-paula.txt](auditoria-evidencias/archivos-paula.txt). Historial y autorías: [historial.txt](auditoria-evidencias/historial.txt). No se necesitó stash nuevo; se conservó el stash antiguo3587ddb del25 de octubre. No hubo conflictos ni se resolvió código automáticamente. La rama local de Sebastián no se movió.
Consulta GitHub mediante conector: [PR1 de Sebastián](https://github.com/ortizjimenez18/WashLabs/pull/1). Se consultó además get_pr_info: abierto, merged=false, mergeable=true; base main ab84c4e, head feature/avance4-sebastian68f50b2. No se encontró otro PR en la búsqueda. No se creó ni modificó ningún PR.

## Pruebas realmente ejecutadas

| Prueba | Resultado y límite |
|---|---|
|`dotnet build WashLabs.sln --configuration Release`|Aprobada:0 errores,0 advertencias;13.31s. Ejecutada después de integrar.|
|Inicio sin perfil en Production sin variable de conexión|Falló por falta de ConnectionStrings:WashLabsDB; User Secrets no se carga automáticamente en Production. No es prueba de caída con configuración productiva correcta.|
|Inicio Development, URL127.0.0.1:5188|Servidor inició usando User Secrets existentes; no se mostró la cadena.|
|`dotnet run --project tests/WashLabs.Verificacion --configuration Release -- --solo-unitarias`|20 aprobadas en memoria. No modifica SQL. [Registro](auditoria-evidencias/pruebas-unitarias.txt).|
|Misma suite con`--usuarios`|28 comprobaciones aprobadas,9 usuarios reales. No autentica por contraseña a cuentas reales. [Registro](auditoria-evidencias/pruebas-usuarios.txt).|
|Suite de verificación sin argumentos|Ejecutó comprobaciones de catálogo, asistente, facturación y permisos de facturas; **abortó** en ReservaRepository.ListarClienteAsync con SQL207 ImagenUrl. No se aprueba la suite ni las pruebas posteriores al aborto. [Registro](auditoria-evidencias/pruebas-lectura.txt).|
|Comprobador temporal de servicios y reglas puras|Seis bloques OK: productos, sucursales, agenda, WashPoints, asistente y cruces; servicios falló SQL207. Fuente conservada como texto, ejecutada fuera del proyecto en TEMP. No guarda datos. [Fuente](auditoria-evidencias/lectura.cs.txt), [registro](auditoria-evidencias/lectura-servicios.txt).|
|Solicitudes HTTP GET sin sesión|Inicio500; Productos/Detalle1/Asistente/Categorias/Consulta1/Entrar/Registrarse200; consulta inexistente404; mantenimientos, vehículos y WashPoints302 a login. Imagen kit200. [Registro](auditoria-evidencias/http.txt).|
|SQL solo lectura|Metadatos, datos agregados, relaciones, índices, restricciones y trigger consultados. [Consultas](auditoria-evidencias/consultas.sql), [resultados](auditoria-evidencias/sql-resultados.txt), [trigger completo](auditoria-evidencias/trigger-washpoints.txt).|

El comprobador temporal tuvo inicialmente un error de compilación por nombre de propiedad (`HorarioSucursalId` frente a `Id`); se corrigió solo el comprobador y se ejecutó de nuevo. No fue fallo de compilación del proyecto. El reinicio del servidor de herramientas interrumpió una llamada; se verificaron rama, SHA y estado limpio antes de continuar. Las pruebas registradas en archivos son las ejecuciones terminadas después de la recuperación.

**No ejecutadas:** altas, ediciones, cambios de rol, cargas/reemplazos de imágenes, completar/cancelar citas, canjes, carreras concurrentes SQL, autenticación de clientes/administrador reales, ataques IDOR con sesión, POST sin antiforgery, interacción de validaciones frontend, navegación con clics, responsive en navegador y restauración de backup. No se creó una base aislada ni un respaldo autorizado; las suites Paula/Avance4/Roles y los modos de integración escriben en SQL y se omitieron deliberadamente. Las capturas y logs anteriores en Evidencias/Avance4 no se atribuyen a esta auditoría.

## SQL Server: estado real

Servidor local: **SQL Server2022 16.0.1210.3**, BD WashLabsDB, compatibilidad160. EF usa compatibilidad150; esto no demuestra funcionamiento bajo motor2019.
Se inspeccionaron nombres reales mediante sys.tables/sys.columns antes de consultar datos específicos. Todas las FK consultadas están habilitadas y confiables; las tablas tienen PK. No se ejecutó DBCC con reparación, migración, INSERT, UPDATE, DELETE, ALTER ni scripts de carga. Las únicas escrituras fueron archivos de informe y evidencias.

| Datos reales | Cantidad |
|---|---:|
|Servicios / Productos / Categorías producto|6 /7 /7|
|Sucursales / Usuarios / Roles|3 /9 /3|
|Horarios / Bloqueos|18 /0|
|Vehículos / Citas / Citas completadas|5 /13 /4|
|Movimientos WashPoints / Tarjetas / Recompensas|4 /2 /0|
|Categorías asistente / Preguntas / Opciones|5 /5 /9|
|Criterios kit / Opciones criterios / Personalizaciones facturadas|4 /8 /0|

Los conteos totales incluyen inactivos. WashPointsAsync devuelve solo vehículos activos de clientes activos: dos, con saldos0 y1; por eso no equivale al total de tarjetas SQL, cuyos saldos son3 y1. No se expusieron nombres/correos de clientes, matrículas ni hashes en las evidencias del informe. El SQL de roles solo agrega cantidades y presencia del formato Identity.

Cuatro completadas tienen movimiento, cero ACUMULA asociado a estado incorrecto, cero citas con vehículo de otro cliente y cero citas repetidas en acumulación. La unicidad por vehículo y por cita/ciclo existe. El trigger usa estado numérico4 y la aplicación nombres; debe eliminarse esa dependencia al corregir, validando primero los estados reales. La generación de recompensa existe en SQL: meta10, beneficio configurado **Lavado Wash Express gratuito**. No es membresía ni descuento monetario asumido. Al no haber casos de10 no se aprueba ejecución de generación ni concurrencia.

`HorariosSucursal` representa **recurrencia semanal con rango de vigencia**, no una tabla exclusivamente de fechas puntuales. Los18 registros actuales son recurrentes con Hasta nulo. Las altas administrativas nuevas usan Desde=Hasta=fecha para representar fechas específicas sin cambiar las tablas. La validación incorpora tanto recurrentes como bloqueos. El filtro de reservas reutiliza día/vigencia y excluye bloqueos; la reserva existente falla actualmente al cargar Servicio.ImagenUrl. No se puede certificar regresión completa de reservas.

Scripts revisados: Database/Avance4/Paula/01_Esquema.sql añade ImagenUrl con backup previo;02_DatosPrueba.sql y scripts04–06 limpian nombres/cargan URLs; Database/Avance4/Sebastian/01_Esquema.sql ajusta restricciones; BaseDatos/WashLabs_Avance4_Completo.sql consolida pasos y datos pero depende de avances previos; Database/SeedAvance3.sql, CompletarAvance3.sql y SeedFacturacionReservasAvance3.sql conservan cargas/ajustes anteriores. Ninguno se ejecutó. El trigger completo se obtuvo del esquema real porque su existencia no puede inferirse solo de las entidades EF.

La consulta adicional de sys.sql_modules encontró **dbo.sp_WashPoints_CanjearRecompensa** y **dbo.vw_WashPointsCliente**, además del trigger. Se leyó OBJECT_DEFINITION del procedimiento, nunca se ejecutó: pasa recompensa a CANJEADA, fija FechaCanje, inserta CANJE con cantidad0 e incrementa/reinicia tarjeta. La búsqueda en código no encontró invocación. SELECT de DISPONIBLE ocurre antes de BEGIN TRANSACTION y UPDATE no vuelve a condicionar Estado: la posibilidad de doble canje es un hallazgo estático, no una carrera demostrada. [Procedimiento completo](auditoria-evidencias/procedimiento-canje.txt). Falta integración y prueba del flujo, no toda su implementación SQL. Se confirmaron cero opciones con siguiente pregunta y cero opciones activas sin salida: hay respuestas simples, sin recorrido de varias preguntas en los datos actuales. [Consulta](auditoria-evidencias/modulos-y-rutas.txt).

## Matrices requisito por requisito

Las columnas Archivo/método, BD y Prueba incluyen referencias concretas; el encabezado de cada matriz amplía el recorrido entre capas. Cuando una operación está implementada pero no se ejecutó, su estado es NO VERIFICADO; la evidencia conserva qué se vio en código. Un fallo reproducido o una carencia demostrada permite clasificar PARCIAL sin fingir un guardado exitoso. Prioridades: P0 bloqueo operativo; P1 función comprometida o verificación necesaria; P2 entrega/robustez. Responsables sugeridos, sin atribución de culpa.
'''

parts=[intro]
for title,scope,ref,table,test,owner,rows in groups:
    parts += [f'\n### {title}\n',f'Archivo/método de referencia: `{ref}`.\n\nBD de referencia: `{table}`.\n\nPrueba de referencia: {test}.\n',
      '|ID|Requisito|Estado|Archivo y método|Tabla BD|Evidencia concreta|Prueba|Resultado|Problema|Corrección necesaria|Prioridad|Responsable|',
      '|---|---|---|---|---|---|---|---|---|---|---|---|---|']
    for r in rows:
        s=r['state']; ev=r['evidence']
        if s=='COMPLETO': problem='Sin defecto acreditado dentro del alcance indicado';correction='Conservar; incluir en regresión aislada según límite de evidencia';pri='—';result='Acreditado solo en el alcance descrito'
        elif s=='PARCIAL':problem=ev;correction='Completar función o ejecutar prueba aislada indicada; no aprobar solo por inspección';pri='P1';result='Implementación o evidencia operativa incompleta'
        elif s=='NO IMPLEMENTADO':problem=ev;correction='Implementar función/datos faltantes y probar con respaldo en entorno aislado';pri='P1';result='Falta función/dato comprometido'
        else:problem=ev;correction='Obtener documento/entorno/evidencia y ejecutar comprobación pendiente';pri='P2';result='No acreditado; no se concluye ausencia'
        if s=='NO VERIFICADO' and scope in ('oficial','propuesta'):
            correction='Ejecutar el recorrido pendiente en copia aislada respaldada con usuario y datos reales; conservar evidencia de resultado'
            pri='P1'
        if r['id'].startswith('SER-') and s!='COMPLETO':pri='P0';correction='Preparar y validar actualización ImagenUrl en copia respaldada; después probar lectura, edición y carga. No aplicar durante esta auditoría'
        if r['id']=='SUC-22':correction='Agregar cuarta sucursal con datos válidos y encargados, en fase de corrección autorizada'
        if r['id']=='AGE-27':correction='Preparar al menos cuatro bloqueos futuros sin traslapes; aplicar y probar después de autorizar correcciones'
        if r['id'].startswith('WPR-') and s=='NO IMPLEMENTADO':correction='Crear canje autorizado e idempotente con estado/FechaCanje, trazabilidad, siguiente ciclo y UI real; probar aislado'
        cells=[r['id'],r['req'],s,ref.split(';')[0],table,ev,test,result,problem,correction,pri,owner]
        parts.append('|'+ '|'.join(x.replace('|','/').replace('\n',' ') for x in cells)+'|')

parts.append('''
## Separación Avance4 y Avance5

| Compromiso | Avance que corresponde | Resultado y frontera |
|---|---|---|
|Entidades vehículos, tarjetas, movimientos, recompensas y árbol del asistente|Avance2|Existen estructuras, PK/FK e índices en esquema real; no se acredita autoría/fecha de su despliegue solo con existencia actual.|
|Registrar/consultar vehículos, asociar matrícula a cita y acumular por completada sin duplicar|Avance3|Código y datos existentes; faltan recorridos nuevos aislados y reservas afectadas por ImagenUrl.|
|Tarjeta digital, progreso y faltantes|Avance4|Vista y datos presentes; sesión y render visual no verificados.|
|Generación de recompensa, disponibilidad y canje funcional|Avance4|Trigger y procedimiento de canje existen; falta invocar canje/uso/siguiente ciclo desde aplicación y mostrar estado. Son funciones principales, no se difieren a Avance5.|
|Asistente Categorías → Preguntas → Opciones → Respuestas|Avance4|BD y API funcionales; faltan datos con continuidad efectiva y prueba interactiva del widget.|
|Integración final, regresión integral, pruebas de estrés, accesibilidad y estabilización|Avance5|No se cuentan como funciones faltantes del Avance4. El acceso, persistencia y funcionamiento básicos siguen siendo exigibles ahora.|

Las filas de la propuesta indican explícitamente el avance de origen. El indicador incluye los compromisos acumulados hasta Avance4 y no añade tareas exclusivamente finales de Avance5. Los pendientes de prueba se distinguen de una función ausente; la falta de integración del canje no es solo estabilización.

## Seguridad y limitaciones

Autenticación por cookie HttpOnly/SameSite Lax; Secure Always en Production; rate limit de acceso y revalidación de rol, hash y sucursal por solicitud. Registro público fija Cliente en repository y cambio de rol requiere administrador. No se usaron claves de usuarios reales ni se ejecutó login, porque un rehash de Identity puede escribir en SQL. Los tests de contraseña se ejecutaron en memoria.
Todos los POST revisados de los módulos tienen antiforgery. La prueba anónima demuestra redirección a login, no separación completa de permisos entre usuarios reales. Productos admite Encargado y Administrador; hasta contar con el enunciado original no se declara correcta una posible exigencia de administración exclusiva.
Imágenes: rutas nuevas GUID, límite2MB, whitelist de formato y MIME, firmas básicas; sin decodificación completa se conserva riesgo de aceptar un archivo inválido que imite la firma. No se subió archivo ni se reemplazaron imágenes. Al editar producto, EsPersonalizable no se sobrescribe en el repositorio, preservando el kit; no se probó una compra con personalización.
No se certifica ausencia absoluta de secretos en historial. La configuración inspeccionada no tiene credenciales y usa User Secrets; evitar publicar datos personales contenidos en semillas o documentos. Evidencias históricas de terceros no equivalen a pruebas actuales ni a confirmación de firma digital.

## Evidencias y entregables

Evidencias nuevas: consultas SQL y resultados sin datos personales de clientes, definición del trigger, registros HTTP, pruebas unitarias, usuarios, regresión abortada, comprobador de lectura, inventario de Paula e historial. Están en `docs/auditoria-evidencias/`. Las evidencias de compilación son el resultado de comando observado durante la sesión; no se sustituyó por el log antiguo de Paula.
En `Evidencias/Avance4/` hay capturas y logs previos y una guía que aún marca Trello, video, formato institucional y firmas como pendientes. El informe anterior afirma cantidades10/11/4/4 que **no coinciden con esta base local**. Eso puede corresponder a otro entorno; no prueba engaño ni autoriza replicar el dato. Debe identificarse entorno, SHA, fecha y BD en cada evidencia.
Los documentos PDF/DOCX, ZIP de entrega, video, autoevaluación y firmas no quedaron verificados. No se crearon entregables académicos ficticios ni se marcó su ausencia global como demostrada.

## Cinco problemas más graves

1. **P0: código/BD desalineados.** Servicios.ImagenUrl falta; se reprodujeron Home500, listado de servicios fallido y regresión de reservas. Impide demostrar el conjunto integrado.
2. **P1: recompensa sin canje integrado.** SQL tiene sp_WashPoints_CanjearRecompensa que registra uso e incrementa ciclo, pero no hay invocación desde aplicación ni estado visible en tarjeta. Lee DISPONIBLE antes de BEGIN TRANSACTION y actualiza después sin predicado de disponibilidad: dos llamadas concurrentes podrían registrar dos CANJE e incrementar dos veces. Riesgo por inspección, no carrera ejecutada.
3. **P1: mínimos de datos incumplidos.** Tres sucursales y cero bloqueos; no se alcanza mínimo cuatro para esas entidades ni caso de asignación múltiple real actual.
4. **P1: recorridos autenticados y escrituras sin validación actual aislada.** No hay evidencia nueva de CRUD, antiforgery negativo, exclusión por cliente o concurrencia end-to-end; suites de escritura omitidas por falta de entorno aislado respaldado.
5. **P1/P2: evidencia académica y entorno no reproducibles aún.** Falta contraste con originales, pruebas SQL2019 y entregables verificables; documentación antigua difiere de la BD local.

## Plan priorizado y responsables sugeridos

|Orden|Prioridad|Corrección propuesta (no ejecutada)|Responsable sugerido|Criterio de cierre verificable|
|---|---|---|---|---|
|1|P0|Crear copia de prueba respaldada identificada por servidor/BD; validar script versionado para ImagenUrl y despliegue coordinado código/esquema|Paula + Sebastián|Restauración comprobada; build Release; Inicio/Servicios/Reservas leen sin SQL207; no tocar la base original durante preparación.|
|2|P1|Integrar procedimiento de canje con autorización por matrícula y corregir concurrencia/idempotencia: lectura bloqueada y transición condicional dentro de transacción, conservando historial|Sebastián|Caso9→10 genera una, doble completado no duplica, dos canjes simultáneos producen uno solo, ciclo2 en cero y trazabilidad del1.|
|3|P1|Mostrar beneficio configurado y estado de recompensa en tarjeta; verificar10 sellos, faltantes y saldos por vehículo|Paula|Capturas reales de0/9/10, disponible/canjeada y dos matrículas de mismo cliente.|
|4|P1|Completar datos de cuarta sucursal, cuatro bloqueos futuros y encargados disponibles/múltiples en copia de prueba; scripts revisables e idempotentes|Sebastián|Conteos >=4; múltiples encargados y ninguno compartido; cruces por sucursal y contiguos comprobados.|
|5|P1|Ejecutar suites de CRUD/roles/agenda/imagenes sobre copia respaldada; comprobar autorización y POST sin token sin afectar original|Ambos|Logs con SHA/BD, errores inválidos, precarga, conservar/reemplazar archivo, SQL antes/después y resultados completos.|
|6|P1|Configurar ruta real entre preguntas y salidas incompletas del asistente; comprobar reinicio y errores HTTP/red|Paula|Recorrido con al menos dos preguntas, respuesta correcta, atrás/temas y recuperación sin datos privados ni API IA.|
|7|P1|Revisar dependencia de estado4 en trigger y coordinación concurrente reserva/bloqueo; conservar lógica recurrente|Sebastián|Pruebas paralelas en copia SQL: una sola acumulación por cita y ninguna agenda contradictoria; motor2019 validado.|
|8|P2|Contrastar matrices con PDF/DOCX originales y conciliar evidencias antiguas con entorno actual|Ambos|Documentos identificados, discrepancias resueltas y cada log con SHA/fecha/BD.|
|9|P2|Preparar ZIP reproducible, scripts de instalación/datos, autoevaluación, Trello, video y firmas digitales reales|Ambos|Entrega revisada por ambos; restauración en SQL2019 y firmas verificadas sin evidencias simuladas.|
|10|Avance5|Regresión integral, estrés, accesibilidad y estabilización final después de completar funciones Avance4|Ambos|Plan final ejecutado y defectos de integración cerrados; no se usa para postergar canje o persistencia básica.|

## Cierre

Auditoría de código integrado concluida con fallos y límites documentados; no equivale a aprobar funcionalmente el Avance4. No se realizó ninguna corrección de aplicación/SQL, commit de implementación, push ni cambio de main. Permanecen nuevos únicamente el informe y evidencias de auditoría; los binarios y comprobadores temporales están ignorados o fuera del repositorio.
''')

out=ROOT/'docs/Auditoria_Integral_Avance4_WashPoints.md'
out.write_text('\n'.join(parts),encoding='utf-8')
allcounts=Counter(r['state'] for g in groups for r in g[6])
console='\n'.join([
 'Rama: auditoria/avance4-washpoints-20261101',
 'SHA: b280467debd2dcd1749958739bb242a90a3080c6',
 'Paula: 6 commits integrados por fast-forward; main intacto; sin push',
 'Avance4 oficial: '+summary('oficial'),
 'WashPoints y asistente: '+summary('propuesta'),
 'Totales todas las matrices: '+str(dict(allcounts)),
 'Cinco problemas: ImagenUrl ausente; canje SQL no integrado y vulnerable a carrera; sucursales/bloqueos insuficientes; CRUD/autorizacion/concurrencia sin prueba aislada; documentos/entorno2019/entrega sin acreditar.',
 'Siguiente: copia respaldada, validar esquema, canje y ciclo, datos minimos, pruebas aisladas, documentos reales.',
 'Informe: '+str(out)])
(ROOT/'docs/auditoria-evidencias/resumen-consola.txt').write_text(console,encoding='utf-8')
print(console)
