using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using WashLabs.Data.Context;
using WashLabs.Data.Entities;
using WashLabs.Data.Repositories;
using WashLabs.Models.DTOs;
using WashLabs.Services.Implementations;

internal static class PruebasIntegracionFacturacion
{
    public static async Task EjecutarAsync()
    {
        var cadena = Environment.GetEnvironmentVariable("WASHLABS_TEST_CONNECTION")
            ?? throw new InvalidOperationException("Configura WASHLABS_TEST_CONNECTION.");
        if (new SqlConnectionStringBuilder(cadena).InitialCatalog is not ("WashLabs_Pruebas_Avance3" or "WashLabs_AvanceFinal_Demo"))
            throw new InvalidOperationException("Solo se permiten las bases demo WashLabs_Pruebas_Avance3 o WashLabs_AvanceFinal_Demo.");
        DbContextOptionsBuilder<WashLabsDbContext> Opciones() => new DbContextOptionsBuilder<WashLabsDbContext>()
            .UseSqlServer(cadena, s => s.UseCompatibilityLevel(150));
        WashLabsDbContext Contexto() => new(Opciones().Options);
        var total = 0;
        void Verificar(bool condicion, string nombre)
        {
            if (!condicion) throw new InvalidOperationException("FALLÓ: " + nombre);
            total++;
            Console.WriteLine("APROBADA: " + nombre);
        }
        await using var db = Contexto();
        var cliente = await db.Usuarios.AsNoTracking().FirstAsync(u => u.Activo && u.Rol.Nombre == "Cliente");
        var encargado = await db.Usuarios.AsNoTracking().FirstAsync(u => u.Activo && u.Rol.Nombre == "Encargado" && u.Sucursal!.Activa);
        var admin = await db.Usuarios.AsNoTracking().FirstAsync(u => u.Activo && u.Rol.Nombre == "Administrador");
        var estados = await db.EstadosFactura.ToListAsync();
        foreach (var nombre in new[] { "Proforma", "Pendiente", "Completada", "Anulada" })
            if (estados.All(e => e.Nombre != nombre))
            {
                var estado = new EstadoFactura { EstadoFacturaId = (byte)(estados.Select(e => (int)e.EstadoFacturaId).DefaultIfEmpty().Max() + 1), Nombre = nombre };
                estados.Add(estado);
                db.EstadosFactura.Add(estado);
            }
        var marca = Guid.NewGuid().ToString("N")[..8];
        var fecha = DateOnly.FromDateTime(DateTime.Today.AddDays(2000 + Random.Shared.Next(2000)));
        var servicio = new Servicio { Nombre = "TST integración " + marca, Descripcion = "Servicio de prueba", TarifaBase = 1000m,
            DuracionMinutos = 60, TipoLavado = "EXTERIOR", NivelDetalle = "BASICO", Activo = true };
        var tarifa = new SucursalServicio { SucursalId = encargado.SucursalId!.Value, Servicio = servicio, PrecioSucursal = 1234.56m, Activo = true };
        var complemento = new Servicio { Nombre = "TST complemento " + marca, Descripcion = "Servicio adicional",
            TarifaBase = 125m, DuracionMinutos = 15, TipoLavado = "EXTERIOR", NivelDetalle = "BASICO", Activo = true };
        var vehiculo = new Vehiculo { ClienteId = cliente.UsuarioId, Matricula = "TST" + marca.ToUpperInvariant(),
            Marca = "Pruebas", Modelo = "Integración", CategoriaTamano = "MEDIANO", Activo = true };
        var categoria = new CategoriaProducto { Nombre = "TST " + marca, Activa = true };
        var productoA = new Producto { CategoriaProducto = categoria, Nombre = "TST producto A " + marca,
            Descripcion = "Prueba", Precio = 50.25m, Activo = true };
        var productoB = new Producto { CategoriaProducto = categoria, Nombre = "TST producto B " + marca,
            Descripcion = "Prueba", Precio = 79.99m, Activo = true };
        db.SucursalServicios.Add(tarifa);
        db.SucursalServicios.Add(new SucursalServicio { SucursalId = tarifa.SucursalId, Servicio = complemento, PrecioSucursal = 140m, Activo = true });
        db.Vehiculos.Add(vehiculo);
        db.Productos.AddRange(productoA, productoB);
        for (byte dia = 1; dia <= 7; dia++)
            db.HorariosSucursal.Add(new HorarioSucursal { SucursalId = tarifa.SucursalId, DiaSemana = dia,
                HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(18, 0), Activo = true,
                FechaVigenciaDesde = fecha, FechaVigenciaHasta = fecha.AddDays(20) });
        await db.SaveChangesAsync();
        var preguntas = await db.PreguntasReserva.Where(p => p.Activa).Select(p => p.PreguntaReservaId).ToListAsync();
        CrearReservaDTO Solicitud(int dia) => new() { ClienteId = cliente.UsuarioId, VehiculoId = vehiculo.VehiculoId,
            SucursalId = tarifa.SucursalId, ServicioId = servicio.ServicioId, Fecha = fecha.AddDays(dia), HoraInicio = new TimeOnly(9, 0),
            Observaciones = "TST integración " + marca, Respuestas = preguntas.Select(p => new CrearRespuestaReservaDTO { PreguntaId = p, Respuesta = "Prueba" }).ToList() };
        async Task<ResultadoCrearReservaDTO> Crear(CrearReservaDTO solicitud, int? actor = null)
        {
            await using var ctx = Contexto();
            return await new ReservaService(new ReservaRepository(ctx)).CrearAsync(solicitud, actor ?? cliente.UsuarioId);
        }
        async Task<Factura> Documento(long citaId) => await db.Facturas.AsNoTracking().Include(f => f.DetallesFactura)
            .Include(f => f.EstadoFactura).Include(f => f.CanjeSeleccionado).SingleAsync(f => f.CitaId == citaId);
        async Task<bool> Completar(long id, int? actor = null)
        {
            await using var ctx = Contexto();
            return await new OperacionRepository(ctx).CompletarCitaAsync(id, actor ?? encargado.UsuarioId, default);
        }
        async Task<bool> Producto(long id, int productoId, decimal cantidad, int? actor = null)
        {
            await using var ctx = Contexto();
            return await new FacturaRepository(ctx).AgregarProductoAsync(id, productoId, cantidad, actor ?? encargado.UsuarioId, default);
        }
        async Task<int> Movimientos(long id) => await db.MovimientosWashPoints.CountAsync(m => m.CitaId == id && m.TipoMovimiento == "ACUMULA");
        var solicitud = Solicitud(0);
        var creada = await Crear(solicitud);
        Verificar(creada.Exito && creada.CitaId.HasValue, "Crear reserva mediante servicio real");
        var citaId = creada.CitaId!.Value;
        var proforma = await Documento(citaId);
        Verificar(proforma.TipoDocumento == "PROFORMA" && proforma.EstadoFactura.Nombre == "Proforma", "Reserva genera proforma");
        Verificar(proforma.ClienteId == cliente.UsuarioId && proforma.SucursalId == tarifa.SucursalId && proforma.CitaId == citaId, "Relaciones cliente, cita y sucursal");
        Verificar(proforma.DetallesFactura.Single().ServicioId == servicio.ServicioId && proforma.DetallesFactura.Single().PrecioUnitario == 1234.56m,
            "Servicio correcto y prioridad del precio de sucursal");
        Verificar(proforma.Subtotal == 1234.56m && proforma.Impuesto == 160.49m && proforma.Total == 1395.05m, "Totales de proforma e IVA 13%");
        await using (var ctx = Contexto())
        {
            var facturas = new FacturaRepository(ctx);
            Verificar(await facturas.AgregarServicioAsync(proforma.FacturaId, complemento.ServicioId, 2, encargado.UsuarioId, default),
                "La proforma admite otro servicio de la sucursal");
            var linea = (await Documento(citaId)).DetallesFactura.Single(d => d.ServicioId == complemento.ServicioId);
            Verificar(linea.PrecioUnitario == 140m && linea.Subtotal == 280m && linea.Impuesto == 36.40m,
                "El servicio adicional usa tarifa de sucursal y calcula IVA");
            Verificar(await facturas.CambiarCantidadAsync(proforma.FacturaId, linea.DetalleFacturaId, 0, encargado.UsuarioId, default),
                "El servicio adicional se puede quitar sin tocar el servicio reservado");
        }
        var repetida = await Crear(solicitud);
        Verificar(repetida.CitaId == citaId && await db.Facturas.CountAsync(f => f.CitaId == citaId) == 1, "Repetir reserva conserva un documento");
        var invalidada = Solicitud(1);
        invalidada.VehiculoId = int.MaxValue;
        Verificar(!(await Crear(invalidada)).Exito, "Vehículo ajeno o inexistente rechazado");
        invalidada = Solicitud(1); invalidada.SucursalId = int.MaxValue;
        Verificar(!(await Crear(invalidada)).Exito, "Sucursal inexistente rechazada");
        invalidada = Solicitud(1); invalidada.ServicioId = int.MaxValue;
        Verificar(!(await Crear(invalidada)).Exito, "Servicio no disponible rechazado");
        invalidada = Solicitud(1); invalidada.Fecha = fecha.AddYears(-30);
        Verificar(!(await Crear(invalidada)).Exito, "Fecha pasada rechazada");
        invalidada = Solicitud(1); invalidada.HoraInicio = new TimeOnly(22, 0);
        Verificar(!(await Crear(invalidada)).Exito, "Horario fuera de apertura rechazado");
        invalidada = Solicitud(1); invalidada.HoraInicio = new TimeOnly(17, 30);
        Verificar(!(await Crear(invalidada, encargado.UsuarioId)).Exito, "El servicio de 60 minutos no cabe si faltan 30 para cerrar");
        db.BloqueosAgenda.Add(new BloqueoAgenda { SucursalId = tarifa.SucursalId, Fecha = fecha.AddDays(20),
            DiaCompleto = true, Motivo = "TST bloqueo Avance 5", CreadoPorUsuarioId = encargado.UsuarioId });
        await db.SaveChangesAsync();
        Verificar(!(await Crear(Solicitud(20), encargado.UsuarioId)).Exito, "El servidor rechaza la reserva en el día bloqueado");
        Verificar((await Crear(Solicitud(19), encargado.UsuarioId)).Exito, "El encargado registra una cita en su propia sucursal");
        var colision = Solicitud(0); colision.HoraInicio = new TimeOnly(9, 15);
        Verificar(!(await Crear(colision)).Exito, "Reservas incompatibles rechazadas");
        await using (var falla = new WashLabsDbContext(Opciones().AddInterceptors(new FallarDocumento(true)).Options))
        {
            try { await new ReservaService(new ReservaRepository(falla)).CrearAsync(Solicitud(2), cliente.UsuarioId); throw new InvalidOperationException("Fallo no provocado"); }
            catch (IOException) { }
        }
        Verificar(!await db.Citas.AnyAsync(c => c.VehiculoId == vehiculo.VehiculoId && c.Fecha == fecha.AddDays(2)), "Fallo al crear proforma revierte reserva");
        Verificar(await Producto(proforma.FacturaId, productoA.ProductoId, 2) && await Producto(proforma.FacturaId, productoB.ProductoId, 1), "Agregar dos productos de catálogo");
        Verificar(await Producto(proforma.FacturaId, productoA.ProductoId, 2) && (await Documento(citaId)).DetallesFactura.Count == 3, "Repetir inclusión idéntica no duplica línea");
        Verificar(!await Producto(proforma.FacturaId, productoA.ProductoId, 0) && !await Producto(proforma.FacturaId, productoA.ProductoId, -1), "Cantidades no positivas rechazadas");
        Verificar(!await Producto(proforma.FacturaId, int.MaxValue, 1) && !await Producto(proforma.FacturaId, productoA.ProductoId, 1.5m),
            "Producto inexistente y unidades fraccionarias rechazados");
        Verificar(!await Producto(proforma.FacturaId, productoA.ProductoId, 1, cliente.UsuarioId), "Cliente no agrega productos");
        Verificar(!await Completar(citaId, cliente.UsuarioId) && await Movimientos(citaId) == 0, "Cliente no finaliza citas");
        productoA.Precio = 900m;
        tarifa.PrecioSucursal = 9000m;
        await db.SaveChangesAsync();
        Verificar(await Completar(citaId), "Encargado completa cita con factura y puntos");
        var factura = await Documento(citaId);
        Verificar(factura.FacturaId == proforma.FacturaId && factura.TipoDocumento == "FACTURA" && factura.EstadoFactura.Nombre == "Pendiente"
            && !await db.PagosFactura.AnyAsync(p => p.FacturaId == factura.FacturaId), "Mismo documento definitivo pendiente sin inventar pago");
        Verificar(factura.DetallesFactura.Count == 3 && factura.DetallesFactura.Single(d => d.ProductoId == productoA.ProductoId).PrecioUnitario == 50.25m
            && factura.DetallesFactura.Single(d => d.ServicioId == servicio.ServicioId).PrecioUnitario == 1234.56m, "Conversión conserva tres líneas y precios pactados");
        Verificar(factura.Subtotal == 1415.05m && factura.Impuesto == 183.96m && factura.Total == 1599.01m
            && factura.Total == factura.DetallesFactura.Sum(d => d.Total ?? 0m), "Factura mixta calcula subtotal, IVA y total desde SQL");
        Verificar(await Movimientos(citaId) == 1 && await Completar(citaId) && await Movimientos(citaId) == 1
            && await db.Facturas.CountAsync(f => f.CitaId == citaId) == 1, "Segunda finalización no duplica factura ni lavado");
        Verificar(!await Producto(factura.FacturaId, productoB.ProductoId, 3), "Factura definitiva no admite edición de productos");
        var cancelada = await Crear(Solicitud(3));
        await using (var ctx = Contexto())
            Verificar(await new OperacionRepository(ctx).CancelarCitaAsync(cancelada.CitaId!.Value, cliente.UsuarioId, default), "Cliente cancela reserva propia");
        Verificar((await Documento(cancelada.CitaId!.Value)).EstadoFactura.Nombre == "Anulada"
            && !await Completar(cancelada.CitaId.Value) && await Movimientos(cancelada.CitaId.Value) == 0, "Cancelación conserva proforma anulada sin facturar ni acumular");
        var fallida = await Crear(Solicitud(4));
        await using (var falla = new WashLabsDbContext(Opciones().AddInterceptors(new FallarDocumento(false)).Options))
        {
            try { await new OperacionRepository(falla).CompletarCitaAsync(fallida.CitaId!.Value, encargado.UsuarioId, default); throw new InvalidOperationException("Fallo no provocado"); }
            catch (IOException) { }
        }
        Verificar((await Documento(fallida.CitaId!.Value)).TipoDocumento == "PROFORMA" && await Movimientos(fallida.CitaId.Value) == 0
            && await db.Citas.AnyAsync(c => c.CitaId == fallida.CitaId && c.EstadoCita.Nombre == "Pendiente"), "Fallo de factura revierte cita y WashPoints");
        var fallaPuntos = await Crear(Solicitud(5));
        await using (var falla = new WashLabsDbContext(Opciones().AddInterceptors(new FallarPuntos()).Options))
        {
            try { await new OperacionRepository(falla).CompletarCitaAsync(fallaPuntos.CitaId!.Value, encargado.UsuarioId, default); throw new InvalidOperationException("Fallo no provocado"); }
            catch (IOException) { }
        }
        Verificar((await Documento(fallaPuntos.CitaId!.Value)).TipoDocumento == "PROFORMA" && await Movimientos(fallaPuntos.CitaId.Value) == 0
            && await db.Citas.AnyAsync(c => c.CitaId == fallaPuntos.CitaId && c.EstadoCita.Nombre == "Pendiente"), "Fallo WashPoints revierte factura y cita");
        var concurrente = await Crear(Solicitud(6));
        var resultados = await Task.WhenAll(Completar(concurrente.CitaId!.Value), Completar(concurrente.CitaId.Value));
        Verificar(resultados.Any(r => r) && await Movimientos(concurrente.CitaId.Value) == 1
            && await db.Facturas.CountAsync(f => f.CitaId == concurrente.CitaId && f.TipoDocumento == "FACTURA") == 1, "Dos finalizaciones concurrentes: una factura y un lavado");
        var solicitudConcurrente = Solicitud(7);
        var reservasConcurrentes = await Task.WhenAll(Crear(solicitudConcurrente), Crear(solicitudConcurrente));
        Verificar(reservasConcurrentes.Any(r => r.Exito) && await db.Citas.CountAsync(c => c.VehiculoId == vehiculo.VehiculoId && c.Fecha == fecha.AddDays(7)) == 1,
            "Dos creaciones concurrentes no duplican reserva");
        tarifa.PrecioSucursal = null;
        await db.SaveChangesAsync();
        var baseCreada = await Crear(Solicitud(8));
        Verificar((await Documento(baseCreada.CitaId!.Value)).DetallesFactura.Single().PrecioUnitario == servicio.TarifaBase, "Tarifa base cuando no hay precio de sucursal");
        var mixtaConcurrente = await Crear(Solicitud(10));
        var mixtaDocumento = await Documento(mixtaConcurrente.CitaId!.Value);
        var cambiosConcurrentes = await Task.WhenAll(Producto(mixtaDocumento.FacturaId, productoB.ProductoId, 1), Completar(mixtaConcurrente.CitaId.Value));
        if (!cambiosConcurrentes[1]) Verificar(await Completar(mixtaConcurrente.CitaId.Value), "Reintento de finalización tras conflicto con productos");
        var mixtaFinal = await Documento(mixtaConcurrente.CitaId.Value);
        Verificar(mixtaFinal.TipoDocumento == "FACTURA" && mixtaFinal.DetallesFactura.Count == (cambiosConcurrentes[0] ? 2 : 1)
            && mixtaFinal.Subtotal == mixtaFinal.DetallesFactura.Sum(d => d.Subtotal ?? 0m)
            && mixtaFinal.Total == mixtaFinal.DetallesFactura.Sum(d => d.Total ?? 0m) && await Movimientos(mixtaConcurrente.CitaId.Value) == 1,
            "Incluir producto y finalizar simultáneamente conserva líneas y totales");

        var express = await db.Servicios.FirstOrDefaultAsync(s => s.Nombre == CanjeWashPoints.Servicio)
            ?? new Servicio { Nombre = CanjeWashPoints.Servicio, Descripcion = "Prueba de canje", TarifaBase = 1000m,
                DuracionMinutos = 30, TipoLavado = "EXTERIOR", NivelDetalle = "BASICO", Activo = true };
        if (express.ServicioId == 0 || !await db.SucursalServicios.AnyAsync(s =>
                s.SucursalId == tarifa.SucursalId && s.ServicioId == express.ServicioId))
            db.SucursalServicios.Add(new SucursalServicio { SucursalId = tarifa.SucursalId, Servicio = express,
                PrecioSucursal = 1000m, Activo = true });
        var tarjeta = await db.TarjetasWashPoints.SingleAsync(t => t.VehiculoId == vehiculo.VehiculoId);
        tarjeta.LavadosAcumulados = 9;
        await db.SaveChangesAsync();
        async Task<WashPointsVehiculoDTO> Tarjeta() =>
            (await new OperacionService(new OperacionRepository(db)).WashPointsAsync(default, cliente.UsuarioId))
                .Single(t => t.Vehiculo.VehiculoId == vehiculo.VehiculoId);
        async Task<long> ReservarExpress(int dia, bool elegir = false)
        {
            var expressSolicitud = Solicitud(dia);
            expressSolicitud.ServicioId = express.ServicioId;
            if (elegir) expressSolicitud.Recompensa = $"S:{express.ServicioId}";
            var resultado = await Crear(expressSolicitud);
            return resultado.CitaId ?? throw new InvalidOperationException(resultado.Error);
        }
        Verificar((await Tarjeta()) is { Lavados: 9, RecompensaDisponible: false },
            "Con nueve lavados todavía no se ofrece recompensa");
        var noveno = await ReservarExpress(11);
        Verificar((await Documento(noveno)).DetallesFactura.Single().Descuento == 0m && await Completar(noveno)
            && (await Tarjeta()) is { RecompensaDisponible: true, Lavados: 0 },
            "El décimo lavado desbloquea recompensa y reinicia el ciclo a cero");
        var canjeCancelado = await ReservarExpress(12, elegir: true);
        var proformaCanje = await Documento(canjeCancelado);
        Verificar(proformaCanje.CanjeSeleccionado is { Estado: 0 } && proformaCanje.Total == 0m
            && (await Tarjeta()) is { CanjeReservado: true, Lavados: 0 }, "La proforma reserva recompensa sin alterar el nuevo ciclo");
        Verificar(await Producto(proformaCanje.FacturaId, productoA.ProductoId, 1)
            && (await Documento(canjeCancelado)).DetallesFactura.Single(d => d.ProductoId == productoA.ProductoId) is { Descuento: 0m, Total: > 0m }
            && (await Documento(canjeCancelado)).DetallesFactura.Single(d => d.ServicioId == express.ServicioId) is { Descuento: > 0m, Total: 0m },
            "El lavado de regalo se limita al servicio y el producto agregado conserva su precio");
        var segundaExpress = await ReservarExpress(13);
        Verificar((await Documento(segundaExpress)).DetallesFactura.Single().Descuento == 0m && await Completar(segundaExpress)
            && (await Tarjeta()) is { Lavados: 1, CanjeReservado: true },
            "El lavado posterior se acumula en ciclo nuevo mientras la recompensa anterior está reservada");
        await using (var ctx = Contexto())
            Verificar(await new OperacionRepository(ctx).CancelarCitaAsync(canjeCancelado, cliente.UsuarioId, default)
                && (await Tarjeta()) is { RecompensaDisponible: true, Lavados: 1 },
                "Cancelar libera recompensa y conserva lavado del ciclo siguiente");
        var canje = await ReservarExpress(14, elegir: true);
        Verificar(await Completar(canje) && await Completar(canje) && await Movimientos(canje) == 0
            && (await Tarjeta()) is { Lavados: 1, CanjeReservado: false }, "Facturar consume una recompensa y conserva avance del nuevo ciclo");
        var facturaCanje = await Documento(canje);
        Verificar(facturaCanje.TipoDocumento == "FACTURA" && facturaCanje.EstadoFactura.Nombre == "Completada"
            && facturaCanje.Total == 0m && facturaCanje.DetallesFactura.Single() is { Descuento: > 0m, Impuesto: 0m },
            "El 100 % de descuento se conserva con IVA cero en la factura");

        var vehiculoPremio = new Vehiculo { ClienteId = cliente.UsuarioId, Matricula = "TSP" + marca.ToUpperInvariant(),
            Marca = "Pruebas", Modelo = "Regalo", CategoriaTamano = "MEDIANO", Activo = true };
        var tarjetaPremio = new TarjetaWashPoints { Vehiculo = vehiculoPremio, CicloActual = 2, RecompensaDisponible = true };
        db.TarjetasWashPoints.Add(tarjetaPremio);
        await db.SaveChangesAsync();
        db.RecompensasWashPoints.Add(new RecompensaWashPoints { TarjetaWashPointsId = tarjetaPremio.TarjetaWashPointsId,
            Ciclo = 1, Descripcion = "Prueba", Estado = "DISPONIBLE", FechaGeneracion = DisponibilidadReserva.Ahora });
        productoB.Precio = CanjeWashPoints.Limite;
        await db.SaveChangesAsync();
        var compraPremio = new EmitirFacturaDTO { ClienteId = cliente.UsuarioId, SucursalId = tarifa.SucursalId,
            VehiculoCanjeId = vehiculoPremio.VehiculoId, Recompensa = $"P:{productoB.ProductoId}",
            Lineas = [new() { Articulo = $"P:{productoB.ProductoId}", Cantidad = 2 }] };
        productoB.Precio = CanjeWashPoints.Limite + 0.01m;
        await db.SaveChangesAsync();
        Verificar(await new FacturaRepository(db).EmitirAsync(compraPremio, cliente.UsuarioId, null, default) is null,
            "Producto de regalo con precio superior a ₡10 000 rechazado en servidor");
        productoB.Precio = CanjeWashPoints.Limite;
        productoB.Activo = false;
        await db.SaveChangesAsync();
        var compraInactiva = new EmitirFacturaDTO { ClienteId = cliente.UsuarioId, SucursalId = tarifa.SucursalId,
            VehiculoCanjeId = vehiculoPremio.VehiculoId, Recompensa = compraPremio.Recompensa,
            Lineas = compraPremio.Lineas };
        Verificar(await new FacturaRepository(db).EmitirAsync(compraInactiva, cliente.UsuarioId, null, default) is null,
            "Producto de regalo inactivo rechazado en servidor");
        productoB.Activo = true;
        await db.SaveChangesAsync();
        var compraRegaloId = await new FacturaRepository(db).EmitirAsync(compraPremio, cliente.UsuarioId, null, default);
        Verificar(compraRegaloId.HasValue, "Producto de regalo con valor exacto de ₡10 000 aceptado");
        var compraRegalo = await db.Facturas.AsNoTracking().Include(f => f.DetallesFactura)
            .Include(f => f.CanjeSeleccionado).SingleAsync(f => f.FacturaId == compraRegaloId);
        Verificar(compraRegalo.DetallesFactura.Count == 2
            && compraRegalo.DetallesFactura.Single(d => d.Descuento > 0) is { Cantidad: 1, PrecioUnitario: 10000m, Descuento: 10000m, Total: 0m }
            && compraRegalo.DetallesFactura.Single(d => d.Descuento == 0) is { Cantidad: 2, PrecioUnitario: 10000m, Total: 22600m }
            && compraRegalo.CanjeSeleccionado is { Estado: 1, Modo: "P" },
            "Unidad regalada queda en línea separada a ₡0 y las dos unidades iguales se cobran completas");
        Verificar(await new FacturaRepository(db).EmitirAsync(compraPremio, cliente.UsuarioId, null, default) == compraRegaloId,
            "Reintentar la misma emisión devuelve el documento original sin duplicar canje");

        var vehiculoDescuento = new Vehiculo { ClienteId = cliente.UsuarioId, Matricula = "TSD" + marca.ToUpperInvariant(),
            Marca = "Pruebas", Modelo = "Descuento", CategoriaTamano = "MEDIANO", Activo = true };
        var tarjetaDescuento = new TarjetaWashPoints { Vehiculo = vehiculoDescuento, CicloActual = 2, RecompensaDisponible = true };
        db.TarjetasWashPoints.Add(tarjetaDescuento);
        await db.SaveChangesAsync();
        db.RecompensasWashPoints.Add(new RecompensaWashPoints { TarjetaWashPointsId = tarjetaDescuento.TarjetaWashPointsId,
            Ciclo = 1, Descripcion = "Prueba", Estado = "DISPONIBLE", FechaGeneracion = DisponibilidadReserva.Ahora });
        productoA.Precio = 15000m;
        tarifa.PrecioSucursal = 1500m;
        await db.SaveChangesAsync();
        var compraMixta = new EmitirFacturaDTO { ClienteId = cliente.UsuarioId, SucursalId = tarifa.SucursalId,
            VehiculoCanjeId = vehiculoDescuento.VehiculoId, Recompensa = "D", Lineas = [
                new() { Articulo = $"P:{productoA.ProductoId}", Cantidad = 1 },
                new() { Articulo = $"S:{servicio.ServicioId}", Cantidad = 1 }] };
        var compraMixtaId = await new FacturaRepository(db).EmitirAsync(compraMixta, cliente.UsuarioId, null, default);
        var facturaMixtaWP = await db.Facturas.AsNoTracking().Include(f => f.DetallesFactura)
            .Include(f => f.CanjeSeleccionado).SingleOrDefaultAsync(f => f.FacturaId == compraMixtaId);
        Verificar(facturaMixtaWP is { Total: 8645m } && facturaMixtaWP.CanjeSeleccionado is { Modo: "D", Beneficio: 10000m, Estado: 1 }
            && facturaMixtaWP.DetallesFactura.Count == 2 && facturaMixtaWP.DetallesFactura.Any(d => d.Descuento > 0)
            && facturaMixtaWP.DetallesFactura.Any(d => d.TipoLinea == "P") && facturaMixtaWP.DetallesFactura.Any(d => d.TipoLinea == "S"),
            "El descuento de ₡10 000 se aplica sobre la factura mixta recalculada en servidor");

        var vehiculoBorrador = new Vehiculo { ClienteId = cliente.UsuarioId, Matricula = "TSB" + marca.ToUpperInvariant(),
            Marca = "Pruebas", Modelo = "Borrador", CategoriaTamano = "MEDIANO", Activo = true };
        var tarjetaBorrador = new TarjetaWashPoints { Vehiculo = vehiculoBorrador, CicloActual = 2, RecompensaDisponible = true };
        db.TarjetasWashPoints.Add(tarjetaBorrador);
        await db.SaveChangesAsync();
        db.RecompensasWashPoints.Add(new RecompensaWashPoints { TarjetaWashPointsId = tarjetaBorrador.TarjetaWashPointsId,
            Ciclo = 1, Descripcion = "Prueba", Estado = "DISPONIBLE", FechaGeneracion = DisponibilidadReserva.Ahora });
        await db.SaveChangesAsync();
        var reservaBorrador = Solicitud(15);
        reservaBorrador.VehiculoId = vehiculoBorrador.VehiculoId;
        var creadaBorrador = await Crear(reservaBorrador);
        var canjeProformaId = await new FacturaRepository(db).ReservarPremioProformaAsync(
            cliente.UsuarioId, vehiculoBorrador.VehiculoId, productoB.ProductoId, default);
        Verificar(creadaBorrador.Exito && canjeProformaId.HasValue,
            "Añadir producto desde WashPoints vincula el regalo a la proforma abierta del vehículo");
        var proformaRegaloId = canjeProformaId!.Value;
        var proformaRegalo = await db.Facturas.AsNoTracking().Include(f => f.DetallesFactura).Include(f => f.CanjeSeleccionado)
            .SingleAsync(f => f.FacturaId == proformaRegaloId);
        Verificar(proformaRegalo.DetallesFactura.Count == 2 && proformaRegalo.CanjeSeleccionado is { Estado: 0, Modo: "P" }
            && proformaRegalo.DetallesFactura.Single(d => d.Descuento > 0) is { Cantidad: 1, Total: 0m }
            && proformaRegalo.DetallesFactura.Single(d => d.TipoLinea == "S").Descuento == 0m,
            "La proforma conserva servicio pagado y añade una unidad de regalo aparte");
        Verificar(await Producto(proformaRegaloId, productoB.ProductoId, 2), "Agregar dos unidades pagadas del mismo producto premiado");
        var detalleRegalo = await db.DetallesFactura.AsNoTracking().Where(d => d.FacturaId == proformaRegaloId && d.Descuento > 0)
            .Select(d => d.DetalleFacturaId).SingleAsync();
        var trasAgregar = await db.DetallesFactura.AsNoTracking().Where(d => d.FacturaId == proformaRegaloId).ToListAsync();
        Verificar(trasAgregar.Count == 3 && trasAgregar.Single(d => d.Descuento > 0) is { Cantidad: 1, Total: 0m }
            && trasAgregar.Single(d => d.ProductoId == productoB.ProductoId && d.Descuento == 0) is { Cantidad: 2, Total: 22600m },
            "Aumentar el producto repetido no multiplica ni mezcla la unidad gratis");
        Verificar(await new FacturaRepository(db).QuitarProductoAsync(proformaRegaloId, detalleRegalo, encargado.UsuarioId, default)
            && await db.RecompensasWashPoints.AnyAsync(r => r.TarjetaWashPointsId == tarjetaBorrador.TarjetaWashPointsId
                && r.Ciclo == 1 && r.Estado == "DISPONIBLE")
            && !await db.DetallesFactura.AnyAsync(d => d.DetalleFacturaId == detalleRegalo),
            "Quitar el regalo libera la recompensa y elimina su línea sin borrar lavados");

        var otraSucursal = new Sucursal { Nombre = "TST otra sucursal " + marca, Descripcion = "Prueba", Telefono = "00000000",
            Correo = "tst" + marca + "@example.invalid", Direccion = "Prueba", Activa = true };
        db.Sucursales.Add(otraSucursal);
        await db.SaveChangesAsync();
        db.SucursalServicios.Add(new SucursalServicio { SucursalId = otraSucursal.SucursalId, ServicioId = servicio.ServicioId, Activo = true });
        var otraCita = new Cita { ClienteId = cliente.UsuarioId, VehiculoId = vehiculo.VehiculoId, ServicioId = servicio.ServicioId,
            SucursalId = otraSucursal.SucursalId, EstadoCitaId = await db.EstadosCita.Where(e => e.Nombre == "Confirmada").Select(e => e.EstadoCitaId).SingleAsync(),
            Fecha = fecha.AddDays(9), HoraInicio = new TimeOnly(9, 0), HoraFin = new TimeOnly(10, 0), CreadoPorUsuarioId = admin.UsuarioId };
        db.Citas.Add(otraCita);
        await db.SaveChangesAsync();
        db.Facturas.Add(new Factura { CitaId = otraCita.CitaId, ClienteId = cliente.UsuarioId, SucursalId = otraSucursal.SucursalId,
            TipoDocumento = "PROFORMA", Origen = "CITA", EstadoFacturaId = estados.Single(e => e.Nombre == "Proforma").EstadoFacturaId,
            DetallesFactura = [new DetalleFactura { TipoLinea = "S", ServicioId = servicio.ServicioId, Descripcion = servicio.Nombre,
                Cantidad = 1, PrecioUnitario = 1000m, PorcentajeImpuesto = 13m }] });
        await db.SaveChangesAsync();
        Verificar(!await Completar(otraCita.CitaId) && await Movimientos(otraCita.CitaId) == 0, "Encargado no completa otra sucursal");
        var otroEncargado = new Usuario { RolId = encargado.RolId, SucursalId = otraSucursal.SucursalId, Activo = true,
            NombreCompleto = "TST encargado " + marca, Correo = $"sede-{marca}@example.invalid",
            Telefono = "00000000", Direccion = "Prueba", PasswordHash = "ACCESO_NO_CONFIGURADO" };
        db.Usuarios.Add(otroEncargado);
        await db.SaveChangesAsync();
        try
        {
            var agendaEncargado = new ReservaService(new ReservaRepository(db));
            var historialOtro = await agendaEncargado.ListarAsync(otroEncargado.UsuarioId, default, cliente.NombreCompleto, otraCita.Fecha);
            Verificar(historialOtro?.Sucursal == otraSucursal.Nombre && historialOtro.Reservas.Single().CitaId == otraCita.CitaId &&
                await agendaEncargado.ObtenerAsync(citaId, otroEncargado.UsuarioId) is null &&
                await agendaEncargado.ObtenerAsync(otraCita.CitaId, encargado.UsuarioId) is null,
                "Dos encargados consultan únicamente sus citas y sus sucursales");
            var ajena = Solicitud(18);
            Verificar(!(await Crear(ajena, otroEncargado.UsuarioId)).Exito, "Un segundo encargado no puede guardar en la sucursal ajena");
        }
        finally
        {
            otroEncargado.Activo = false;
            await db.SaveChangesAsync();
        }
        Verificar(await Completar(otraCita.CitaId, admin.UsuarioId), "Administrador finaliza dentro de su alcance global");
        var repo = new FacturaRepository(db);
        Verificar(await repo.ObtenerAsync((await Documento(otraCita.CitaId)).FacturaId, default, encargado.UsuarioId) is null,
            "Detalle de factura restringido por sucursal");
        Verificar((await repo.ListarAsync(default, cliente.UsuarioId)).Any(f => f.FacturaId == proforma.FacturaId)
            && (await new FacturaService(repo).ObtenerAsync(proforma.FacturaId, default, cliente.UsuarioId))?.Lineas.Count == 3,
            "Historial y detalle de factura conservan servicio y productos");
        Verificar((await new ReservaRepository(db).ListarClienteAsync(cliente.UsuarioId, default)).Any(c => c.CitaId == citaId)
            && await new ReservaRepository(db).ObtenerClienteAsync(citaId, cliente.UsuarioId, default) is not null, "Listado y detalle de reservas siguen funcionando");
        var catalogo = new ProductoService(new ProductoRepository(db));
        Verificar((await catalogo.ListarAsync(null, null)).Any(p => p.ProductoId == productoA.ProductoId)
            && (await catalogo.ObtenerAsync(productoB.ProductoId))?.Precio == productoB.Precio, "Catálogo y detalle de productos sin regresiones");
        Console.WriteLine($"Total integración: {total} pruebas. Datos TST conservados exclusivamente en la base de demostración seleccionada.");
    }

    private sealed class FallarDocumento(bool creacion) : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
            InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (eventData.Context!.ChangeTracker.Entries<Factura>().Any(e => e.State == (creacion ? EntityState.Added : EntityState.Modified)))
                throw new IOException("Fallo simulado al guardar factura.");
            return ValueTask.FromResult(result);
        }
    }

    private sealed class FallarPuntos : SaveChangesInterceptor
    {
        public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData,
            int result, CancellationToken cancellationToken = default)
        {
            if (eventData.Context!.ChangeTracker.Entries<MovimientoWashPoints>().Any())
                throw new IOException("Fallo simulado después de guardar WashPoints y antes del commit.");
            return ValueTask.FromResult(result);
        }
    }
}
