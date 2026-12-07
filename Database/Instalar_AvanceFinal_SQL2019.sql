-- WashLabs / EvoGroup. SQL Server 2019 (150). Ejecutar mediante sqlcmd o SSMS en modo SQLCMD.
-- Crea una base independiente y detiene el proceso si ya existe.
:ON ERROR EXIT
USE [master];
GO
IF DB_ID(N'WashLabs_AvanceFinal_Demo') IS NOT NULL THROW 51000, N'La base de destino ya existe.', 1;
GO
CREATE DATABASE [WashLabs_AvanceFinal_Demo];
GO
ALTER DATABASE [WashLabs_AvanceFinal_Demo] SET COMPATIBILITY_LEVEL = 150;
GO
USE [WashLabs_AvanceFinal_Demo];
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EstadosCita](
	[EstadoCitaId] [tinyint] NOT NULL,
	[Nombre] [varchar](30) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[ColorHex] [char](7) COLLATE Modern_Spanish_CI_AS NOT NULL,
 CONSTRAINT [PK_EstadosCita] PRIMARY KEY CLUSTERED
(
	[EstadoCitaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_EstadosCita_Nombre] UNIQUE NONCLUSTERED
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Citas](
	[CitaId] [bigint] IDENTITY(1,1) NOT NULL,
	[ClienteId] [int] NOT NULL,
	[SucursalId] [int] NOT NULL,
	[ServicioId] [int] NOT NULL,
	[VehiculoId] [int] NOT NULL,
	[EstadoCitaId] [tinyint] NOT NULL,
	[Fecha] [date] NOT NULL,
	[HoraInicio] [time](0) NOT NULL,
	[HoraFin] [time](0) NOT NULL,
	[Observaciones] [nvarchar](700) COLLATE Modern_Spanish_CI_AS NULL,
	[Notificado] [bit] NOT NULL,
	[FechaNotificacion] [datetime2](0) NULL,
	[CreadoPorUsuarioId] [int] NOT NULL,
	[MotivoCancelacion] [nvarchar](400) COLLATE Modern_Spanish_CI_AS NULL,
	[FechaCreacion] [datetime2](0) NOT NULL,
	[FechaActualizacion] [datetime2](0) NULL,
 CONSTRAINT [PK_Citas] PRIMARY KEY CLUSTERED
(
	[CitaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Sucursales](
	[SucursalId] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](100) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Descripcion] [nvarchar](500) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Telefono] [varchar](25) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Direccion] [nvarchar](300) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Correo] [varchar](150) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Activa] [bit] NOT NULL,
	[FechaCreacion] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_Sucursales] PRIMARY KEY CLUSTERED
(
	[SucursalId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_Sucursales_Correo] UNIQUE NONCLUSTERED
(
	[Correo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_Sucursales_Nombre] UNIQUE NONCLUSTERED
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Usuarios](
	[UsuarioId] [int] IDENTITY(1,1) NOT NULL,
	[RolId] [tinyint] NOT NULL,
	[SucursalId] [int] NULL,
	[NombreCompleto] [nvarchar](150) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Telefono] [varchar](25) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Correo] [varchar](150) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Direccion] [nvarchar](300) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[FechaNacimiento] [date] NULL,
	[PasswordHash] [nvarchar](500) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Activo] [bit] NOT NULL,
	[FechaRegistro] [datetime2](0) NOT NULL,
	[FechaActualizacion] [datetime2](0) NULL,
	[Identificacion] [varchar](30) COLLATE Modern_Spanish_CI_AS NULL,
 CONSTRAINT [PK_Usuarios] PRIMARY KEY CLUSTERED
(
	[UsuarioId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_Usuarios_Correo] UNIQUE NONCLUSTERED
(
	[Correo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Vehiculos](
	[VehiculoId] [int] IDENTITY(1,1) NOT NULL,
	[ClienteId] [int] NOT NULL,
	[Matricula] [varchar](20) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Marca] [nvarchar](60) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Modelo] [nvarchar](80) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Anio] [smallint] NULL,
	[Color] [nvarchar](40) COLLATE Modern_Spanish_CI_AS NULL,
	[CategoriaTamano] [varchar](20) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Activo] [bit] NOT NULL,
	[FechaRegistro] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_Vehiculos] PRIMARY KEY CLUSTERED
(
	[VehiculoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_Vehiculos_Matricula] UNIQUE NONCLUSTERED
(
	[Matricula] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Servicios](
	[ServicioId] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](120) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Descripcion] [nvarchar](700) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[TarifaBase] [decimal](18, 2) NOT NULL,
	[DuracionMinutos] [int] NOT NULL,
	[TipoLavado] [varchar](30) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[NivelDetalle] [varchar](20) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Activo] [bit] NOT NULL,
	[FechaCreacion] [datetime2](0) NOT NULL,
	[ImagenUrl] [nvarchar](500) COLLATE Modern_Spanish_CI_AS NULL,
 CONSTRAINT [PK_Servicios] PRIMARY KEY CLUSTERED
(
	[ServicioId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_Servicios_Nombre] UNIQUE NONCLUSTERED
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ============================================================================
   14. VISTAS PARA CONSULTAS, AGENDA Y DASHBOARDS
   ============================================================================ */

CREATE   VIEW [dbo].[vw_Agenda]
AS
SELECT
    c.CitaId,
    c.Fecha,
    c.HoraInicio,
    c.HoraFin,
    c.SucursalId,
    su.Nombre AS Sucursal,
    c.ClienteId,
    u.NombreCompleto AS Cliente,
    c.VehiculoId,
    v.Matricula,
    v.Marca,
    v.Modelo,
    c.ServicioId,
    s.Nombre AS Servicio,
    c.EstadoCitaId,
    e.Nombre AS Estado,
    e.ColorHex,
    c.Notificado,
    c.Observaciones
FROM dbo.Citas c
INNER JOIN dbo.Sucursales su ON su.SucursalId = c.SucursalId
INNER JOIN dbo.Usuarios u ON u.UsuarioId = c.ClienteId
INNER JOIN dbo.Vehiculos v ON v.VehiculoId = c.VehiculoId
INNER JOIN dbo.Servicios s ON s.ServicioId = c.ServicioId
INNER JOIN dbo.EstadosCita e ON e.EstadoCitaId = c.EstadoCitaId;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EstadosFactura](
	[EstadoFacturaId] [tinyint] NOT NULL,
	[Nombre] [varchar](30) COLLATE Modern_Spanish_CI_AS NOT NULL,
 CONSTRAINT [PK_EstadosFactura] PRIMARY KEY CLUSTERED
(
	[EstadoFacturaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_EstadosFactura_Nombre] UNIQUE NONCLUSTERED
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Facturas](
	[FacturaId] [bigint] IDENTITY(1,1) NOT NULL,
	[CitaId] [bigint] NULL,
	[ClienteId] [int] NOT NULL,
	[SucursalId] [int] NOT NULL,
	[EstadoFacturaId] [tinyint] NOT NULL,
	[TipoDocumento] [varchar](10) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Origen] [varchar](15) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Fecha] [datetime2](0) NOT NULL,
	[Subtotal] [decimal](18, 2) NOT NULL,
	[Impuesto] [decimal](18, 2) NOT NULL,
	[Total] [decimal](18, 2) NOT NULL,
	[RutaPdf] [nvarchar](500) COLLATE Modern_Spanish_CI_AS NULL,
	[EnviadaCorreo] [bit] NOT NULL,
	[FechaEnvioCorreo] [datetime2](0) NULL,
	[Observaciones] [nvarchar](500) COLLATE Modern_Spanish_CI_AS NULL,
	[TipoCambioVenta] [decimal](18, 6) NULL,
	[FechaTipoCambioVenta] [date] NULL,
	[EmitidaPorUsuarioId] [int] NULL,
	[SolicitudEmisionId] [uniqueidentifier] NULL,
 CONSTRAINT [PK_Facturas] PRIMARY KEY CLUSTERED
(
	[FacturaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   VIEW [dbo].[vw_FacturasConsulta]
AS
SELECT
    f.FacturaId,
    f.CitaId,
    f.Fecha,
    f.ClienteId,
    u.NombreCompleto AS Cliente,
    f.SucursalId,
    s.Nombre AS Sucursal,
    f.TipoDocumento,
    f.Origen,
    ef.Nombre AS Estado,
    f.Subtotal,
    f.Impuesto,
    f.Total,
    f.RutaPdf,
    f.EnviadaCorreo
FROM dbo.Facturas f
INNER JOIN dbo.Usuarios u ON u.UsuarioId = f.ClienteId
INNER JOIN dbo.Sucursales s ON s.SucursalId = f.SucursalId
INNER JOIN dbo.EstadosFactura ef ON ef.EstadoFacturaId = f.EstadoFacturaId;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ConfiguracionWashPoints](
	[ConfiguracionWashPointsId] [tinyint] NOT NULL,
	[MetaLavados] [tinyint] NOT NULL,
	[DescripcionRecompensa] [nvarchar](250) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Activa] [bit] NOT NULL,
 CONSTRAINT [PK_ConfiguracionWashPoints] PRIMARY KEY CLUSTERED
(
	[ConfiguracionWashPointsId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TarjetasWashPoints](
	[TarjetaWashPointsId] [bigint] IDENTITY(1,1) NOT NULL,
	[VehiculoId] [int] NOT NULL,
	[CicloActual] [int] NOT NULL,
	[LavadosAcumulados] [int] NOT NULL,
	[RecompensaDisponible] [bit] NOT NULL,
	[FechaCreacion] [datetime2](0) NOT NULL,
	[FechaActualizacion] [datetime2](0) NULL,
 CONSTRAINT [PK_TarjetasWashPoints] PRIMARY KEY CLUSTERED
(
	[TarjetaWashPointsId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_TarjetasWP_Vehiculo] UNIQUE NONCLUSTERED
(
	[VehiculoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   VIEW [dbo].[vw_WashPointsCliente]
AS
SELECT
    t.TarjetaWashPointsId,
    v.ClienteId,
    v.VehiculoId,
    v.Matricula,
    v.Marca,
    v.Modelo,
    t.CicloActual,
    t.LavadosAcumulados,
    cfg.MetaLavados,
    CASE
        WHEN cfg.MetaLavados - t.LavadosAcumulados < 0 THEN 0
        ELSE cfg.MetaLavados - t.LavadosAcumulados
    END AS LavadosFaltantes,
    t.RecompensaDisponible,
    cfg.DescripcionRecompensa
FROM dbo.TarjetasWashPoints t
INNER JOIN dbo.Vehiculos v ON v.VehiculoId = t.VehiculoId
CROSS JOIN dbo.ConfiguracionWashPoints cfg
WHERE cfg.Activa = 1;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DetallesFactura](
	[DetalleFacturaId] [bigint] IDENTITY(1,1) NOT NULL,
	[FacturaId] [bigint] NOT NULL,
	[TipoLinea] [char](1) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[ServicioId] [int] NULL,
	[ProductoId] [int] NULL,
	[Descripcion] [nvarchar](300) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Cantidad] [decimal](10, 2) NOT NULL,
	[PrecioUnitario] [decimal](18, 2) NOT NULL,
	[PorcentajeImpuesto] [decimal](5, 2) NOT NULL,
	[Descuento] [decimal](18, 2) NOT NULL,
	[Subtotal]  AS (CONVERT([decimal](18,2),[Cantidad]*[PrecioUnitario]-[Descuento])) PERSISTED,
	[Impuesto]  AS (CONVERT([decimal](18,2),(([Cantidad]*[PrecioUnitario]-[Descuento])*[PorcentajeImpuesto])/(100.0))) PERSISTED,
	[Total]  AS (CONVERT([decimal](18,2),([Cantidad]*[PrecioUnitario]-[Descuento])+(([Cantidad]*[PrecioUnitario]-[Descuento])*[PorcentajeImpuesto])/(100.0))) PERSISTED,
 CONSTRAINT [PK_DetallesFactura] PRIMARY KEY CLUSTERED
(
	[DetalleFacturaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Top de servicios vendidos a partir de facturas completadas.
CREATE   VIEW [dbo].[vw_ServiciosMasVendidos]
AS
SELECT
    d.ServicioId,
    s.Nombre,
    SUM(d.Cantidad) AS CantidadVendida,
    SUM(d.Total) AS TotalVendido
FROM dbo.DetallesFactura d
INNER JOIN dbo.Facturas f ON f.FacturaId = d.FacturaId
INNER JOIN dbo.Servicios s ON s.ServicioId = d.ServicioId
WHERE d.TipoLinea = 'S'
  AND f.EstadoFacturaId = 3
GROUP BY d.ServicioId, s.Nombre;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CategoriasProducto](
	[CategoriaProductoId] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](80) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Descripcion] [nvarchar](250) COLLATE Modern_Spanish_CI_AS NULL,
	[Activa] [bit] NOT NULL,
 CONSTRAINT [PK_CategoriasProducto] PRIMARY KEY CLUSTERED
(
	[CategoriaProductoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_CategoriasProducto_Nombre] UNIQUE NONCLUSTERED
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Productos](
	[ProductoId] [int] IDENTITY(1,1) NOT NULL,
	[CategoriaProductoId] [int] NOT NULL,
	[Nombre] [nvarchar](120) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Descripcion] [nvarchar](700) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Precio] [decimal](18, 2) NOT NULL,
	[Marca] [nvarchar](80) COLLATE Modern_Spanish_CI_AS NULL,
	[Presentacion] [nvarchar](100) COLLATE Modern_Spanish_CI_AS NULL,
	[SKU] [varchar](50) COLLATE Modern_Spanish_CI_AS NULL,
	[EsPersonalizable] [bit] NOT NULL,
	[Activo] [bit] NOT NULL,
	[FechaCreacion] [datetime2](0) NOT NULL,
	[ImagenUrl] [nvarchar](500) COLLATE Modern_Spanish_CI_AS NULL,
 CONSTRAINT [PK_Productos] PRIMARY KEY CLUSTERED
(
	[ProductoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Top de productos vendidos a partir de facturas completadas.
CREATE   VIEW [dbo].[vw_ProductosMasVendidos]
AS
SELECT
    d.ProductoId,
    p.Nombre,
    cp.Nombre AS Categoria,
    SUM(d.Cantidad) AS CantidadVendida,
    SUM(d.Total) AS TotalVendido
FROM dbo.DetallesFactura d
INNER JOIN dbo.Facturas f ON f.FacturaId = d.FacturaId
INNER JOIN dbo.Productos p ON p.ProductoId = d.ProductoId
INNER JOIN dbo.CategoriasProducto cp ON cp.CategoriaProductoId = p.CategoriaProductoId
WHERE d.TipoLinea = 'P'
  AND f.EstadoFacturaId = 3
GROUP BY d.ProductoId, p.Nombre, cp.Nombre;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ConfiguracionSistema](
	[ConfiguracionSistemaId] [tinyint] NOT NULL,
	[NombreNegocio] [nvarchar](100) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[DescripcionNegocio] [nvarchar](1000) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[PorcentajeIVA] [decimal](5, 2) NOT NULL,
	[CorreoNegocio] [varchar](150) COLLATE Modern_Spanish_CI_AS NULL,
	[TelefonoNegocio] [varchar](25) COLLATE Modern_Spanish_CI_AS NULL,
	[Activa] [bit] NOT NULL,
 CONSTRAINT [PK_ConfiguracionSistema] PRIMARY KEY CLUSTERED
(
	[ConfiguracionSistemaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MetodosPago](
	[MetodoPagoId] [tinyint] NOT NULL,
	[Nombre] [varchar](30) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Activo] [bit] NOT NULL,
 CONSTRAINT [PK_MetodosPago] PRIMARY KEY CLUSTERED
(
	[MetodoPagoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_MetodosPago_Nombre] UNIQUE NONCLUSTERED
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CategoriasAsistente](
	[CategoriaAsistenteId] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](100) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Descripcion] [nvarchar](300) COLLATE Modern_Spanish_CI_AS NULL,
	[Orden] [int] NOT NULL,
	[Activa] [bit] NOT NULL,
 CONSTRAINT [PK_CategoriasAsistente] PRIMARY KEY CLUSTERED
(
	[CategoriaAsistenteId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_CategoriasAsistente_Nombre] UNIQUE NONCLUSTERED
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PreguntasReserva](
	[PreguntaReservaId] [int] IDENTITY(1,1) NOT NULL,
	[Pregunta] [nvarchar](300) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[TipoRespuesta] [varchar](20) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Obligatoria] [bit] NOT NULL,
	[Orden] [int] NOT NULL,
	[Activa] [bit] NOT NULL,
 CONSTRAINT [PK_PreguntasReserva] PRIMARY KEY CLUSTERED
(
	[PreguntaReservaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_PreguntasReserva_Orden] UNIQUE NONCLUSTERED
(
	[Orden] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Roles](
	[RolId] [tinyint] NOT NULL,
	[Nombre] [varchar](30) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Descripcion] [nvarchar](250) COLLATE Modern_Spanish_CI_AS NULL,
 CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED
(
	[RolId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_Roles_Nombre] UNIQUE NONCLUSTERED
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HorariosSucursal](
	[HorarioSucursalId] [int] IDENTITY(1,1) NOT NULL,
	[SucursalId] [int] NOT NULL,
	[DiaSemana] [tinyint] NOT NULL,
	[HoraInicio] [time](0) NOT NULL,
	[HoraFin] [time](0) NOT NULL,
	[FechaVigenciaDesde] [date] NOT NULL,
	[FechaVigenciaHasta] [date] NULL,
	[Activo] [bit] NOT NULL,
 CONSTRAINT [PK_HorariosSucursal] PRIMARY KEY CLUSTERED
(
	[HorarioSucursalId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PreguntasAsistente](
	[PreguntaAsistenteId] [int] IDENTITY(1,1) NOT NULL,
	[CategoriaAsistenteId] [int] NOT NULL,
	[TextoPregunta] [nvarchar](350) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[EsInicial] [bit] NOT NULL,
	[Orden] [int] NOT NULL,
	[Activa] [bit] NOT NULL,
 CONSTRAINT [PK_PreguntasAsistente] PRIMARY KEY CLUSTERED
(
	[PreguntaAsistenteId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SucursalServicios](
	[SucursalServicioId] [int] IDENTITY(1,1) NOT NULL,
	[SucursalId] [int] NOT NULL,
	[ServicioId] [int] NOT NULL,
	[PrecioSucursal] [decimal](18, 2) NULL,
	[Activo] [bit] NOT NULL,
 CONSTRAINT [PK_SucursalServicios] PRIMARY KEY CLUSTERED
(
	[SucursalServicioId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_SucursalServicios] UNIQUE NONCLUSTERED
(
	[SucursalId] ASC,
	[ServicioId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OpcionesAsistente](
	[OpcionAsistenteId] [int] IDENTITY(1,1) NOT NULL,
	[PreguntaAsistenteId] [int] NOT NULL,
	[TextoOpcion] [nvarchar](250) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[RespuestaFinal] [nvarchar](1500) COLLATE Modern_Spanish_CI_AS NULL,
	[SiguientePreguntaId] [int] NULL,
	[Orden] [int] NOT NULL,
	[Activa] [bit] NOT NULL,
 CONSTRAINT [PK_OpcionesAsistente] PRIMARY KEY CLUSTERED
(
	[OpcionAsistenteId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BloqueosAgenda](
	[BloqueoAgendaId] [bigint] IDENTITY(1,1) NOT NULL,
	[SucursalId] [int] NOT NULL,
	[Fecha] [date] NOT NULL,
	[DiaCompleto] [bit] NOT NULL,
	[HoraInicio] [time](0) NULL,
	[HoraFin] [time](0) NULL,
	[Motivo] [nvarchar](300) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[CreadoPorUsuarioId] [int] NOT NULL,
	[FechaCreacion] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_BloqueosAgenda] PRIMARY KEY CLUSTERED
(
	[BloqueoAgendaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CriteriosProducto](
	[CriterioProductoId] [int] IDENTITY(1,1) NOT NULL,
	[ProductoId] [int] NOT NULL,
	[Nombre] [nvarchar](100) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[EsModificable] [bit] NOT NULL,
	[Obligatorio] [bit] NOT NULL,
	[Orden] [int] NOT NULL,
 CONSTRAINT [PK_CriteriosProducto] PRIMARY KEY CLUSTERED
(
	[CriterioProductoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_CriteriosProducto] UNIQUE NONCLUSTERED
(
	[ProductoId] ASC,
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SesionesAsistente](
	[SesionAsistenteId] [bigint] IDENTITY(1,1) NOT NULL,
	[UsuarioId] [int] NULL,
	[FechaInicio] [datetime2](0) NOT NULL,
	[FechaFin] [datetime2](0) NULL,
 CONSTRAINT [PK_SesionesAsistente] PRIMARY KEY CLUSTERED
(
	[SesionAsistenteId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OpcionesCriterioProducto](
	[OpcionCriterioId] [int] IDENTITY(1,1) NOT NULL,
	[CriterioProductoId] [int] NOT NULL,
	[Nombre] [nvarchar](120) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[AjustePrecio] [decimal](18, 2) NOT NULL,
	[Activa] [bit] NOT NULL,
 CONSTRAINT [PK_OpcionesCriterioProducto] PRIMARY KEY CLUSTERED
(
	[OpcionCriterioId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_OpcionesCriterio] UNIQUE NONCLUSTERED
(
	[CriterioProductoId] ASC,
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InteraccionesAsistente](
	[InteraccionAsistenteId] [bigint] IDENTITY(1,1) NOT NULL,
	[SesionAsistenteId] [bigint] NOT NULL,
	[PreguntaAsistenteId] [int] NOT NULL,
	[OpcionAsistenteId] [int] NOT NULL,
	[Fecha] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_InteraccionesAsistente] PRIMARY KEY CLUSTERED
(
	[InteraccionAsistenteId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HistorialEstadoCita](
	[HistorialEstadoCitaId] [bigint] IDENTITY(1,1) NOT NULL,
	[CitaId] [bigint] NOT NULL,
	[EstadoAnteriorId] [tinyint] NULL,
	[EstadoNuevoId] [tinyint] NOT NULL,
	[UsuarioId] [int] NULL,
	[FechaCambio] [datetime2](0) NOT NULL,
	[Observacion] [nvarchar](400) COLLATE Modern_Spanish_CI_AS NULL,
 CONSTRAINT [PK_HistorialEstadoCita] PRIMARY KEY CLUSTERED
(
	[HistorialEstadoCitaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NotificacionesCita](
	[NotificacionCitaId] [bigint] IDENTITY(1,1) NOT NULL,
	[CitaId] [bigint] NOT NULL,
	[Canal] [varchar](20) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Destinatario] [nvarchar](200) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[FechaProgramada] [datetime2](0) NOT NULL,
	[FechaEnvio] [datetime2](0) NULL,
	[Estado] [varchar](20) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[DetalleError] [nvarchar](600) COLLATE Modern_Spanish_CI_AS NULL,
 CONSTRAINT [PK_NotificacionesCita] PRIMARY KEY CLUSTERED
(
	[NotificacionCitaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MovimientosWashPoints](
	[MovimientoWashPointsId] [bigint] IDENTITY(1,1) NOT NULL,
	[TarjetaWashPointsId] [bigint] NOT NULL,
	[CitaId] [bigint] NULL,
	[TipoMovimiento] [varchar](15) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Cantidad] [int] NOT NULL,
	[Ciclo] [int] NOT NULL,
	[Descripcion] [nvarchar](300) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Fecha] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_MovimientosWashPoints] PRIMARY KEY CLUSTERED
(
	[MovimientoWashPointsId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RespuestasReserva](
	[RespuestaReservaId] [bigint] IDENTITY(1,1) NOT NULL,
	[CitaId] [bigint] NOT NULL,
	[PreguntaReservaId] [int] NOT NULL,
	[Respuesta] [nvarchar](700) COLLATE Modern_Spanish_CI_AS NOT NULL,
 CONSTRAINT [PK_RespuestasReserva] PRIMARY KEY CLUSTERED
(
	[RespuestaReservaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_RespuestasReserva] UNIQUE NONCLUSTERED
(
	[CitaId] ASC,
	[PreguntaReservaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RecordatoriosReserva](
	[CitaId] [bigint] NOT NULL,
	[ProgramadoUtc] [datetimeoffset](7) NOT NULL,
	[EnviadoUtc] [datetimeoffset](7) NULL,
	[ConfirmadoUtc] [datetimeoffset](7) NULL,
	[Estado] [varchar](20) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[TokenHash] [varchar](64) COLLATE Modern_Spanish_CI_AS NULL,
 CONSTRAINT [PK_RecordatoriosReserva] PRIMARY KEY CLUSTERED
(
	[CitaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RecompensasWashPoints](
	[RecompensaWashPointsId] [bigint] IDENTITY(1,1) NOT NULL,
	[TarjetaWashPointsId] [bigint] NOT NULL,
	[Ciclo] [int] NOT NULL,
	[Descripcion] [nvarchar](250) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Estado] [varchar](15) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[FechaGeneracion] [datetime2](0) NOT NULL,
	[FechaCanje] [datetime2](0) NULL,
 CONSTRAINT [PK_RecompensasWashPoints] PRIMARY KEY CLUSTERED
(
	[RecompensaWashPointsId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_RecompensasWP_TarjetaCiclo] UNIQUE NONCLUSTERED
(
	[TarjetaWashPointsId] ASC,
	[Ciclo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PagosFactura](
	[PagoFacturaId] [bigint] IDENTITY(1,1) NOT NULL,
	[FacturaId] [bigint] NOT NULL,
	[MetodoPagoId] [tinyint] NOT NULL,
	[Monto] [decimal](18, 2) NOT NULL,
	[Referencia] [nvarchar](100) COLLATE Modern_Spanish_CI_AS NULL,
	[FechaPago] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_PagosFactura] PRIMARY KEY CLUSTERED
(
	[PagoFacturaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DetalleFacturaPersonalizacion](
	[DetalleFacturaPersonalizacionId] [bigint] IDENTITY(1,1) NOT NULL,
	[DetalleFacturaId] [bigint] NOT NULL,
	[CriterioProductoId] [int] NOT NULL,
	[OpcionCriterioId] [int] NOT NULL,
 CONSTRAINT [PK_DetalleFacturaPersonalizacion] PRIMARY KEY CLUSTERED
(
	[DetalleFacturaPersonalizacionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_DFP_DetalleCriterio] UNIQUE NONCLUSTERED
(
	[DetalleFacturaId] ASC,
	[CriterioProductoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
CREATE NONCLUSTERED INDEX [IX_Usuarios_RolSucursal] ON [dbo].[Usuarios]
(
	[RolId] ASC,
	[SucursalId] ASC,
	[Activo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON

GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Usuarios_Identificacion] ON [dbo].[Usuarios]
(
	[Identificacion] ASC
)
WHERE ([Identificacion] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Usuarios_UnAdministradorActivo] ON [dbo].[Usuarios]
(
	[RolId] ASC
)
WHERE ([RolId]=(3) AND [Activo]=(1))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_Productos_CategoriaActivo] ON [dbo].[Productos]
(
	[CategoriaProductoId] ASC,
	[Activo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON

GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Productos_SKU] ON [dbo].[Productos]
(
	[SKU] ASC
)
WHERE ([SKU] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_HorariosSucursal_Busqueda] ON [dbo].[HorariosSucursal]
(
	[SucursalId] ASC,
	[DiaSemana] ASC,
	[FechaVigenciaDesde] ASC,
	[FechaVigenciaHasta] ASC,
	[Activo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_Vehiculos_Cliente] ON [dbo].[Vehiculos]
(
	[ClienteId] ASC,
	[Activo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_BloqueosAgenda_Busqueda] ON [dbo].[BloqueosAgenda]
(
	[SucursalId] ASC,
	[Fecha] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_Citas_Agenda] ON [dbo].[Citas]
(
	[SucursalId] ASC,
	[Fecha] ASC,
	[HoraInicio] ASC,
	[HoraFin] ASC,
	[EstadoCitaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_Citas_ClienteFecha] ON [dbo].[Citas]
(
	[ClienteId] ASC,
	[Fecha] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_Citas_VehiculoFecha] ON [dbo].[Citas]
(
	[VehiculoId] ASC,
	[Fecha] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_Facturas_ClienteFecha] ON [dbo].[Facturas]
(
	[ClienteId] ASC,
	[Fecha] DESC,
	[EstadoFacturaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_Facturas_SucursalFecha] ON [dbo].[Facturas]
(
	[SucursalId] ASC,
	[Fecha] DESC,
	[EstadoFacturaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Facturas_Cita] ON [dbo].[Facturas]
(
	[CitaId] ASC
)
WHERE ([CitaId] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Facturas_SolicitudEmision] ON [dbo].[Facturas]
(
	[EmitidaPorUsuarioId] ASC,
	[SolicitudEmisionId] ASC
)
WHERE ([SolicitudEmisionId] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_MovimientosWP_CitaAcumula] ON [dbo].[MovimientosWashPoints]
(
	[CitaId] ASC
)
WHERE ([CitaId] IS NOT NULL AND [TipoMovimiento]='ACUMULA')
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON

GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_RecordatoriosReserva_Token] ON [dbo].[RecordatoriosReserva]
(
	[TokenHash] ASC
)
WHERE ([TokenHash] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_DetallesFactura_Factura] ON [dbo].[DetallesFactura]
(
	[FacturaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dbo].[ConfiguracionWashPoints] ADD  CONSTRAINT [DF_WP_Meta]  DEFAULT ((10)) FOR [MetaLavados]
GO
ALTER TABLE [dbo].[ConfiguracionWashPoints] ADD  CONSTRAINT [DF_WP_Activa]  DEFAULT ((1)) FOR [Activa]
GO
ALTER TABLE [dbo].[ConfiguracionSistema] ADD  CONSTRAINT [DF_Configuracion_IVA]  DEFAULT ((13.00)) FOR [PorcentajeIVA]
GO
ALTER TABLE [dbo].[ConfiguracionSistema] ADD  CONSTRAINT [DF_Configuracion_Activa]  DEFAULT ((1)) FOR [Activa]
GO
ALTER TABLE [dbo].[MetodosPago] ADD  CONSTRAINT [DF_MetodosPago_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[CategoriasProducto] ADD  CONSTRAINT [DF_CategoriasProducto_Activa]  DEFAULT ((1)) FOR [Activa]
GO
ALTER TABLE [dbo].[CategoriasAsistente] ADD  CONSTRAINT [DF_CategoriasAsistente_Activa]  DEFAULT ((1)) FOR [Activa]
GO
ALTER TABLE [dbo].[PreguntasReserva] ADD  CONSTRAINT [DF_PreguntasReserva_Tipo]  DEFAULT ('TEXTO') FOR [TipoRespuesta]
GO
ALTER TABLE [dbo].[PreguntasReserva] ADD  CONSTRAINT [DF_PreguntasReserva_Obligatoria]  DEFAULT ((1)) FOR [Obligatoria]
GO
ALTER TABLE [dbo].[PreguntasReserva] ADD  CONSTRAINT [DF_PreguntasReserva_Activa]  DEFAULT ((1)) FOR [Activa]
GO
ALTER TABLE [dbo].[Servicios] ADD  CONSTRAINT [DF_Servicios_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[Servicios] ADD  CONSTRAINT [DF_Servicios_Fecha]  DEFAULT (sysdatetime()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[Sucursales] ADD  CONSTRAINT [DF_Sucursales_Activa]  DEFAULT ((1)) FOR [Activa]
GO
ALTER TABLE [dbo].[Sucursales] ADD  CONSTRAINT [DF_Sucursales_Fecha]  DEFAULT (sysdatetime()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[Usuarios] ADD  CONSTRAINT [DF_Usuarios_Rol]  DEFAULT ((1)) FOR [RolId]
GO
ALTER TABLE [dbo].[Usuarios] ADD  CONSTRAINT [DF_Usuarios_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[Usuarios] ADD  CONSTRAINT [DF_Usuarios_FechaRegistro]  DEFAULT (sysdatetime()) FOR [FechaRegistro]
GO
ALTER TABLE [dbo].[Productos] ADD  CONSTRAINT [DF_Productos_Personalizable]  DEFAULT ((0)) FOR [EsPersonalizable]
GO
ALTER TABLE [dbo].[Productos] ADD  CONSTRAINT [DF_Productos_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[Productos] ADD  CONSTRAINT [DF_Productos_Fecha]  DEFAULT (sysdatetime()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[HorariosSucursal] ADD  CONSTRAINT [DF_HorariosSucursal_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[PreguntasAsistente] ADD  CONSTRAINT [DF_PreguntasAsistente_Inicial]  DEFAULT ((0)) FOR [EsInicial]
GO
ALTER TABLE [dbo].[PreguntasAsistente] ADD  CONSTRAINT [DF_PreguntasAsistente_Activa]  DEFAULT ((1)) FOR [Activa]
GO
ALTER TABLE [dbo].[SucursalServicios] ADD  CONSTRAINT [DF_SucursalServicios_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[Vehiculos] ADD  CONSTRAINT [DF_Vehiculos_Tamano]  DEFAULT ('MEDIANO') FOR [CategoriaTamano]
GO
ALTER TABLE [dbo].[Vehiculos] ADD  CONSTRAINT [DF_Vehiculos_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[Vehiculos] ADD  CONSTRAINT [DF_Vehiculos_Fecha]  DEFAULT (sysdatetime()) FOR [FechaRegistro]
GO
ALTER TABLE [dbo].[OpcionesAsistente] ADD  CONSTRAINT [DF_OpcionesAsistente_Activa]  DEFAULT ((1)) FOR [Activa]
GO
ALTER TABLE [dbo].[BloqueosAgenda] ADD  CONSTRAINT [DF_BloqueosAgenda_DiaCompleto]  DEFAULT ((0)) FOR [DiaCompleto]
GO
ALTER TABLE [dbo].[BloqueosAgenda] ADD  CONSTRAINT [DF_BloqueosAgenda_Fecha]  DEFAULT (sysdatetime()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[CriteriosProducto] ADD  CONSTRAINT [DF_CriteriosProducto_Obligatorio]  DEFAULT ((1)) FOR [Obligatorio]
GO
ALTER TABLE [dbo].[SesionesAsistente] ADD  CONSTRAINT [DF_SesionesAsistente_Inicio]  DEFAULT (sysdatetime()) FOR [FechaInicio]
GO
ALTER TABLE [dbo].[TarjetasWashPoints] ADD  CONSTRAINT [DF_TarjetasWP_Ciclo]  DEFAULT ((1)) FOR [CicloActual]
GO
ALTER TABLE [dbo].[TarjetasWashPoints] ADD  CONSTRAINT [DF_TarjetasWP_Lavados]  DEFAULT ((0)) FOR [LavadosAcumulados]
GO
ALTER TABLE [dbo].[TarjetasWashPoints] ADD  CONSTRAINT [DF_TarjetasWP_Recompensa]  DEFAULT ((0)) FOR [RecompensaDisponible]
GO
ALTER TABLE [dbo].[TarjetasWashPoints] ADD  CONSTRAINT [DF_TarjetasWP_Fecha]  DEFAULT (sysdatetime()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[OpcionesCriterioProducto] ADD  CONSTRAINT [DF_OpcionesCriterio_Ajuste]  DEFAULT ((0)) FOR [AjustePrecio]
GO
ALTER TABLE [dbo].[OpcionesCriterioProducto] ADD  CONSTRAINT [DF_OpcionesCriterio_Activa]  DEFAULT ((1)) FOR [Activa]
GO
ALTER TABLE [dbo].[Citas] ADD  CONSTRAINT [DF_Citas_Estado]  DEFAULT ((1)) FOR [EstadoCitaId]
GO
ALTER TABLE [dbo].[Citas] ADD  CONSTRAINT [DF_Citas_Notificado]  DEFAULT ((0)) FOR [Notificado]
GO
ALTER TABLE [dbo].[Citas] ADD  CONSTRAINT [DF_Citas_Fecha]  DEFAULT (sysdatetime()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[InteraccionesAsistente] ADD  CONSTRAINT [DF_InteraccionesAsistente_Fecha]  DEFAULT (sysdatetime()) FOR [Fecha]
GO
ALTER TABLE [dbo].[HistorialEstadoCita] ADD  CONSTRAINT [DF_HistorialEstadoCita_Fecha]  DEFAULT (sysdatetime()) FOR [FechaCambio]
GO
ALTER TABLE [dbo].[Facturas] ADD  CONSTRAINT [DF_Facturas_Estado]  DEFAULT ((1)) FOR [EstadoFacturaId]
GO
ALTER TABLE [dbo].[Facturas] ADD  CONSTRAINT [DF_Facturas_Tipo]  DEFAULT ('PROFORMA') FOR [TipoDocumento]
GO
ALTER TABLE [dbo].[Facturas] ADD  CONSTRAINT [DF_Facturas_Origen]  DEFAULT ('CITA') FOR [Origen]
GO
ALTER TABLE [dbo].[Facturas] ADD  CONSTRAINT [DF_Facturas_Fecha]  DEFAULT (sysdatetime()) FOR [Fecha]
GO
ALTER TABLE [dbo].[Facturas] ADD  CONSTRAINT [DF_Facturas_Subtotal]  DEFAULT ((0)) FOR [Subtotal]
GO
ALTER TABLE [dbo].[Facturas] ADD  CONSTRAINT [DF_Facturas_Impuesto]  DEFAULT ((0)) FOR [Impuesto]
GO
ALTER TABLE [dbo].[Facturas] ADD  CONSTRAINT [DF_Facturas_Total]  DEFAULT ((0)) FOR [Total]
GO
ALTER TABLE [dbo].[Facturas] ADD  CONSTRAINT [DF_Facturas_EnviadaCorreo]  DEFAULT ((0)) FOR [EnviadaCorreo]
GO
ALTER TABLE [dbo].[NotificacionesCita] ADD  CONSTRAINT [DF_Notificaciones_Estado]  DEFAULT ('PENDIENTE') FOR [Estado]
GO
ALTER TABLE [dbo].[MovimientosWashPoints] ADD  CONSTRAINT [DF_MovimientosWP_Fecha]  DEFAULT (sysdatetime()) FOR [Fecha]
GO
ALTER TABLE [dbo].[RecordatoriosReserva] ADD  CONSTRAINT [DF_RecordatoriosReserva_Estado]  DEFAULT ('PENDIENTE') FOR [Estado]
GO
ALTER TABLE [dbo].[RecompensasWashPoints] ADD  CONSTRAINT [DF_RecompensasWP_Estado]  DEFAULT ('DISPONIBLE') FOR [Estado]
GO
ALTER TABLE [dbo].[RecompensasWashPoints] ADD  CONSTRAINT [DF_RecompensasWP_Fecha]  DEFAULT (sysdatetime()) FOR [FechaGeneracion]
GO
ALTER TABLE [dbo].[PagosFactura] ADD  CONSTRAINT [DF_PagosFactura_Fecha]  DEFAULT (sysdatetime()) FOR [FechaPago]
GO
ALTER TABLE [dbo].[DetallesFactura] ADD  CONSTRAINT [DF_DetallesFactura_Impuesto]  DEFAULT ((13.00)) FOR [PorcentajeImpuesto]
GO
ALTER TABLE [dbo].[DetallesFactura] ADD  CONSTRAINT [DF_DetallesFactura_Descuento]  DEFAULT ((0)) FOR [Descuento]
GO
ALTER TABLE [dbo].[Usuarios]  WITH CHECK ADD  CONSTRAINT [FK_Usuarios_Roles] FOREIGN KEY([RolId])
REFERENCES [dbo].[Roles] ([RolId])
GO
ALTER TABLE [dbo].[Usuarios] CHECK CONSTRAINT [FK_Usuarios_Roles]
GO
ALTER TABLE [dbo].[Usuarios]  WITH CHECK ADD  CONSTRAINT [FK_Usuarios_Sucursales] FOREIGN KEY([SucursalId])
REFERENCES [dbo].[Sucursales] ([SucursalId])
GO
ALTER TABLE [dbo].[Usuarios] CHECK CONSTRAINT [FK_Usuarios_Sucursales]
GO
ALTER TABLE [dbo].[Productos]  WITH CHECK ADD  CONSTRAINT [FK_Productos_Categoria] FOREIGN KEY([CategoriaProductoId])
REFERENCES [dbo].[CategoriasProducto] ([CategoriaProductoId])
GO
ALTER TABLE [dbo].[Productos] CHECK CONSTRAINT [FK_Productos_Categoria]
GO
ALTER TABLE [dbo].[HorariosSucursal]  WITH CHECK ADD  CONSTRAINT [FK_HorariosSucursal_Sucursal] FOREIGN KEY([SucursalId])
REFERENCES [dbo].[Sucursales] ([SucursalId])
GO
ALTER TABLE [dbo].[HorariosSucursal] CHECK CONSTRAINT [FK_HorariosSucursal_Sucursal]
GO
ALTER TABLE [dbo].[PreguntasAsistente]  WITH CHECK ADD  CONSTRAINT [FK_PreguntasAsistente_Categoria] FOREIGN KEY([CategoriaAsistenteId])
REFERENCES [dbo].[CategoriasAsistente] ([CategoriaAsistenteId])
GO
ALTER TABLE [dbo].[PreguntasAsistente] CHECK CONSTRAINT [FK_PreguntasAsistente_Categoria]
GO
ALTER TABLE [dbo].[SucursalServicios]  WITH CHECK ADD  CONSTRAINT [FK_SucursalServicios_Servicio] FOREIGN KEY([ServicioId])
REFERENCES [dbo].[Servicios] ([ServicioId])
GO
ALTER TABLE [dbo].[SucursalServicios] CHECK CONSTRAINT [FK_SucursalServicios_Servicio]
GO
ALTER TABLE [dbo].[SucursalServicios]  WITH CHECK ADD  CONSTRAINT [FK_SucursalServicios_Sucursal] FOREIGN KEY([SucursalId])
REFERENCES [dbo].[Sucursales] ([SucursalId])
GO
ALTER TABLE [dbo].[SucursalServicios] CHECK CONSTRAINT [FK_SucursalServicios_Sucursal]
GO
ALTER TABLE [dbo].[Vehiculos]  WITH CHECK ADD  CONSTRAINT [FK_Vehiculos_Cliente] FOREIGN KEY([ClienteId])
REFERENCES [dbo].[Usuarios] ([UsuarioId])
GO
ALTER TABLE [dbo].[Vehiculos] CHECK CONSTRAINT [FK_Vehiculos_Cliente]
GO
ALTER TABLE [dbo].[OpcionesAsistente]  WITH CHECK ADD  CONSTRAINT [FK_OpcionesAsistente_Pregunta] FOREIGN KEY([PreguntaAsistenteId])
REFERENCES [dbo].[PreguntasAsistente] ([PreguntaAsistenteId])
GO
ALTER TABLE [dbo].[OpcionesAsistente] CHECK CONSTRAINT [FK_OpcionesAsistente_Pregunta]
GO
ALTER TABLE [dbo].[OpcionesAsistente]  WITH CHECK ADD  CONSTRAINT [FK_OpcionesAsistente_Siguiente] FOREIGN KEY([SiguientePreguntaId])
REFERENCES [dbo].[PreguntasAsistente] ([PreguntaAsistenteId])
GO
ALTER TABLE [dbo].[OpcionesAsistente] CHECK CONSTRAINT [FK_OpcionesAsistente_Siguiente]
GO
ALTER TABLE [dbo].[BloqueosAgenda]  WITH CHECK ADD  CONSTRAINT [FK_BloqueosAgenda_Sucursal] FOREIGN KEY([SucursalId])
REFERENCES [dbo].[Sucursales] ([SucursalId])
GO
ALTER TABLE [dbo].[BloqueosAgenda] CHECK CONSTRAINT [FK_BloqueosAgenda_Sucursal]
GO
ALTER TABLE [dbo].[BloqueosAgenda]  WITH CHECK ADD  CONSTRAINT [FK_BloqueosAgenda_Usuario] FOREIGN KEY([CreadoPorUsuarioId])
REFERENCES [dbo].[Usuarios] ([UsuarioId])
GO
ALTER TABLE [dbo].[BloqueosAgenda] CHECK CONSTRAINT [FK_BloqueosAgenda_Usuario]
GO
ALTER TABLE [dbo].[CriteriosProducto]  WITH CHECK ADD  CONSTRAINT [FK_CriteriosProducto_Producto] FOREIGN KEY([ProductoId])
REFERENCES [dbo].[Productos] ([ProductoId])
GO
ALTER TABLE [dbo].[CriteriosProducto] CHECK CONSTRAINT [FK_CriteriosProducto_Producto]
GO
ALTER TABLE [dbo].[SesionesAsistente]  WITH CHECK ADD  CONSTRAINT [FK_SesionesAsistente_Usuario] FOREIGN KEY([UsuarioId])
REFERENCES [dbo].[Usuarios] ([UsuarioId])
GO
ALTER TABLE [dbo].[SesionesAsistente] CHECK CONSTRAINT [FK_SesionesAsistente_Usuario]
GO
ALTER TABLE [dbo].[TarjetasWashPoints]  WITH CHECK ADD  CONSTRAINT [FK_TarjetasWP_Vehiculo] FOREIGN KEY([VehiculoId])
REFERENCES [dbo].[Vehiculos] ([VehiculoId])
GO
ALTER TABLE [dbo].[TarjetasWashPoints] CHECK CONSTRAINT [FK_TarjetasWP_Vehiculo]
GO
ALTER TABLE [dbo].[OpcionesCriterioProducto]  WITH CHECK ADD  CONSTRAINT [FK_OpcionesCriterio_Criterio] FOREIGN KEY([CriterioProductoId])
REFERENCES [dbo].[CriteriosProducto] ([CriterioProductoId])
GO
ALTER TABLE [dbo].[OpcionesCriterioProducto] CHECK CONSTRAINT [FK_OpcionesCriterio_Criterio]
GO
ALTER TABLE [dbo].[Citas]  WITH CHECK ADD  CONSTRAINT [FK_Citas_Cliente] FOREIGN KEY([ClienteId])
REFERENCES [dbo].[Usuarios] ([UsuarioId])
GO
ALTER TABLE [dbo].[Citas] CHECK CONSTRAINT [FK_Citas_Cliente]
GO
ALTER TABLE [dbo].[Citas]  WITH CHECK ADD  CONSTRAINT [FK_Citas_Creador] FOREIGN KEY([CreadoPorUsuarioId])
REFERENCES [dbo].[Usuarios] ([UsuarioId])
GO
ALTER TABLE [dbo].[Citas] CHECK CONSTRAINT [FK_Citas_Creador]
GO
ALTER TABLE [dbo].[Citas]  WITH CHECK ADD  CONSTRAINT [FK_Citas_Estado] FOREIGN KEY([EstadoCitaId])
REFERENCES [dbo].[EstadosCita] ([EstadoCitaId])
GO
ALTER TABLE [dbo].[Citas] CHECK CONSTRAINT [FK_Citas_Estado]
GO
ALTER TABLE [dbo].[Citas]  WITH CHECK ADD  CONSTRAINT [FK_Citas_Servicio] FOREIGN KEY([ServicioId])
REFERENCES [dbo].[Servicios] ([ServicioId])
GO
ALTER TABLE [dbo].[Citas] CHECK CONSTRAINT [FK_Citas_Servicio]
GO
ALTER TABLE [dbo].[Citas]  WITH CHECK ADD  CONSTRAINT [FK_Citas_Sucursal] FOREIGN KEY([SucursalId])
REFERENCES [dbo].[Sucursales] ([SucursalId])
GO
ALTER TABLE [dbo].[Citas] CHECK CONSTRAINT [FK_Citas_Sucursal]
GO
ALTER TABLE [dbo].[Citas]  WITH CHECK ADD  CONSTRAINT [FK_Citas_Vehiculo] FOREIGN KEY([VehiculoId])
REFERENCES [dbo].[Vehiculos] ([VehiculoId])
GO
ALTER TABLE [dbo].[Citas] CHECK CONSTRAINT [FK_Citas_Vehiculo]
GO
ALTER TABLE [dbo].[InteraccionesAsistente]  WITH CHECK ADD  CONSTRAINT [FK_InteraccionesAsistente_Opcion] FOREIGN KEY([OpcionAsistenteId])
REFERENCES [dbo].[OpcionesAsistente] ([OpcionAsistenteId])
GO
ALTER TABLE [dbo].[InteraccionesAsistente] CHECK CONSTRAINT [FK_InteraccionesAsistente_Opcion]
GO
ALTER TABLE [dbo].[InteraccionesAsistente]  WITH CHECK ADD  CONSTRAINT [FK_InteraccionesAsistente_Pregunta] FOREIGN KEY([PreguntaAsistenteId])
REFERENCES [dbo].[PreguntasAsistente] ([PreguntaAsistenteId])
GO
ALTER TABLE [dbo].[InteraccionesAsistente] CHECK CONSTRAINT [FK_InteraccionesAsistente_Pregunta]
GO
ALTER TABLE [dbo].[InteraccionesAsistente]  WITH CHECK ADD  CONSTRAINT [FK_InteraccionesAsistente_Sesion] FOREIGN KEY([SesionAsistenteId])
REFERENCES [dbo].[SesionesAsistente] ([SesionAsistenteId])
GO
ALTER TABLE [dbo].[InteraccionesAsistente] CHECK CONSTRAINT [FK_InteraccionesAsistente_Sesion]
GO
ALTER TABLE [dbo].[HistorialEstadoCita]  WITH CHECK ADD  CONSTRAINT [FK_HistorialEstadoCita_Anterior] FOREIGN KEY([EstadoAnteriorId])
REFERENCES [dbo].[EstadosCita] ([EstadoCitaId])
GO
ALTER TABLE [dbo].[HistorialEstadoCita] CHECK CONSTRAINT [FK_HistorialEstadoCita_Anterior]
GO
ALTER TABLE [dbo].[HistorialEstadoCita]  WITH CHECK ADD  CONSTRAINT [FK_HistorialEstadoCita_Cita] FOREIGN KEY([CitaId])
REFERENCES [dbo].[Citas] ([CitaId])
GO
ALTER TABLE [dbo].[HistorialEstadoCita] CHECK CONSTRAINT [FK_HistorialEstadoCita_Cita]
GO
ALTER TABLE [dbo].[HistorialEstadoCita]  WITH CHECK ADD  CONSTRAINT [FK_HistorialEstadoCita_Nuevo] FOREIGN KEY([EstadoNuevoId])
REFERENCES [dbo].[EstadosCita] ([EstadoCitaId])
GO
ALTER TABLE [dbo].[HistorialEstadoCita] CHECK CONSTRAINT [FK_HistorialEstadoCita_Nuevo]
GO
ALTER TABLE [dbo].[HistorialEstadoCita]  WITH CHECK ADD  CONSTRAINT [FK_HistorialEstadoCita_Usuario] FOREIGN KEY([UsuarioId])
REFERENCES [dbo].[Usuarios] ([UsuarioId])
GO
ALTER TABLE [dbo].[HistorialEstadoCita] CHECK CONSTRAINT [FK_HistorialEstadoCita_Usuario]
GO
ALTER TABLE [dbo].[Facturas]  WITH CHECK ADD  CONSTRAINT [FK_Facturas_Cita] FOREIGN KEY([CitaId])
REFERENCES [dbo].[Citas] ([CitaId])
GO
ALTER TABLE [dbo].[Facturas] CHECK CONSTRAINT [FK_Facturas_Cita]
GO
ALTER TABLE [dbo].[Facturas]  WITH CHECK ADD  CONSTRAINT [FK_Facturas_Cliente] FOREIGN KEY([ClienteId])
REFERENCES [dbo].[Usuarios] ([UsuarioId])
GO
ALTER TABLE [dbo].[Facturas] CHECK CONSTRAINT [FK_Facturas_Cliente]
GO
ALTER TABLE [dbo].[Facturas]  WITH CHECK ADD  CONSTRAINT [FK_Facturas_EmitidaPor] FOREIGN KEY([EmitidaPorUsuarioId])
REFERENCES [dbo].[Usuarios] ([UsuarioId])
GO
ALTER TABLE [dbo].[Facturas] CHECK CONSTRAINT [FK_Facturas_EmitidaPor]
GO
ALTER TABLE [dbo].[Facturas]  WITH CHECK ADD  CONSTRAINT [FK_Facturas_Estado] FOREIGN KEY([EstadoFacturaId])
REFERENCES [dbo].[EstadosFactura] ([EstadoFacturaId])
GO
ALTER TABLE [dbo].[Facturas] CHECK CONSTRAINT [FK_Facturas_Estado]
GO
ALTER TABLE [dbo].[Facturas]  WITH CHECK ADD  CONSTRAINT [FK_Facturas_Sucursal] FOREIGN KEY([SucursalId])
REFERENCES [dbo].[Sucursales] ([SucursalId])
GO
ALTER TABLE [dbo].[Facturas] CHECK CONSTRAINT [FK_Facturas_Sucursal]
GO
ALTER TABLE [dbo].[NotificacionesCita]  WITH CHECK ADD  CONSTRAINT [FK_NotificacionesCita_Cita] FOREIGN KEY([CitaId])
REFERENCES [dbo].[Citas] ([CitaId])
GO
ALTER TABLE [dbo].[NotificacionesCita] CHECK CONSTRAINT [FK_NotificacionesCita_Cita]
GO
ALTER TABLE [dbo].[MovimientosWashPoints]  WITH CHECK ADD  CONSTRAINT [FK_MovimientosWP_Cita] FOREIGN KEY([CitaId])
REFERENCES [dbo].[Citas] ([CitaId])
GO
ALTER TABLE [dbo].[MovimientosWashPoints] CHECK CONSTRAINT [FK_MovimientosWP_Cita]
GO
ALTER TABLE [dbo].[MovimientosWashPoints]  WITH CHECK ADD  CONSTRAINT [FK_MovimientosWP_Tarjeta] FOREIGN KEY([TarjetaWashPointsId])
REFERENCES [dbo].[TarjetasWashPoints] ([TarjetaWashPointsId])
GO
ALTER TABLE [dbo].[MovimientosWashPoints] CHECK CONSTRAINT [FK_MovimientosWP_Tarjeta]
GO
ALTER TABLE [dbo].[RespuestasReserva]  WITH CHECK ADD  CONSTRAINT [FK_RespuestasReserva_Cita] FOREIGN KEY([CitaId])
REFERENCES [dbo].[Citas] ([CitaId])
GO
ALTER TABLE [dbo].[RespuestasReserva] CHECK CONSTRAINT [FK_RespuestasReserva_Cita]
GO
ALTER TABLE [dbo].[RespuestasReserva]  WITH CHECK ADD  CONSTRAINT [FK_RespuestasReserva_Pregunta] FOREIGN KEY([PreguntaReservaId])
REFERENCES [dbo].[PreguntasReserva] ([PreguntaReservaId])
GO
ALTER TABLE [dbo].[RespuestasReserva] CHECK CONSTRAINT [FK_RespuestasReserva_Pregunta]
GO
ALTER TABLE [dbo].[RecordatoriosReserva]  WITH CHECK ADD  CONSTRAINT [FK_RecordatoriosReserva_Citas] FOREIGN KEY([CitaId])
REFERENCES [dbo].[Citas] ([CitaId])
GO
ALTER TABLE [dbo].[RecordatoriosReserva] CHECK CONSTRAINT [FK_RecordatoriosReserva_Citas]
GO
ALTER TABLE [dbo].[RecompensasWashPoints]  WITH CHECK ADD  CONSTRAINT [FK_RecompensasWP_Tarjeta] FOREIGN KEY([TarjetaWashPointsId])
REFERENCES [dbo].[TarjetasWashPoints] ([TarjetaWashPointsId])
GO
ALTER TABLE [dbo].[RecompensasWashPoints] CHECK CONSTRAINT [FK_RecompensasWP_Tarjeta]
GO
ALTER TABLE [dbo].[PagosFactura]  WITH CHECK ADD  CONSTRAINT [FK_PagosFactura_Factura] FOREIGN KEY([FacturaId])
REFERENCES [dbo].[Facturas] ([FacturaId])
GO
ALTER TABLE [dbo].[PagosFactura] CHECK CONSTRAINT [FK_PagosFactura_Factura]
GO
ALTER TABLE [dbo].[PagosFactura]  WITH CHECK ADD  CONSTRAINT [FK_PagosFactura_Metodo] FOREIGN KEY([MetodoPagoId])
REFERENCES [dbo].[MetodosPago] ([MetodoPagoId])
GO
ALTER TABLE [dbo].[PagosFactura] CHECK CONSTRAINT [FK_PagosFactura_Metodo]
GO
ALTER TABLE [dbo].[DetallesFactura]  WITH CHECK ADD  CONSTRAINT [FK_DetallesFactura_Factura] FOREIGN KEY([FacturaId])
REFERENCES [dbo].[Facturas] ([FacturaId])
GO
ALTER TABLE [dbo].[DetallesFactura] CHECK CONSTRAINT [FK_DetallesFactura_Factura]
GO
ALTER TABLE [dbo].[DetallesFactura]  WITH CHECK ADD  CONSTRAINT [FK_DetallesFactura_Producto] FOREIGN KEY([ProductoId])
REFERENCES [dbo].[Productos] ([ProductoId])
GO
ALTER TABLE [dbo].[DetallesFactura] CHECK CONSTRAINT [FK_DetallesFactura_Producto]
GO
ALTER TABLE [dbo].[DetallesFactura]  WITH CHECK ADD  CONSTRAINT [FK_DetallesFactura_Servicio] FOREIGN KEY([ServicioId])
REFERENCES [dbo].[Servicios] ([ServicioId])
GO
ALTER TABLE [dbo].[DetallesFactura] CHECK CONSTRAINT [FK_DetallesFactura_Servicio]
GO
ALTER TABLE [dbo].[DetalleFacturaPersonalizacion]  WITH CHECK ADD  CONSTRAINT [FK_DFP_Criterio] FOREIGN KEY([CriterioProductoId])
REFERENCES [dbo].[CriteriosProducto] ([CriterioProductoId])
GO
ALTER TABLE [dbo].[DetalleFacturaPersonalizacion] CHECK CONSTRAINT [FK_DFP_Criterio]
GO
ALTER TABLE [dbo].[DetalleFacturaPersonalizacion]  WITH CHECK ADD  CONSTRAINT [FK_DFP_Detalle] FOREIGN KEY([DetalleFacturaId])
REFERENCES [dbo].[DetallesFactura] ([DetalleFacturaId])
GO
ALTER TABLE [dbo].[DetalleFacturaPersonalizacion] CHECK CONSTRAINT [FK_DFP_Detalle]
GO
ALTER TABLE [dbo].[DetalleFacturaPersonalizacion]  WITH CHECK ADD  CONSTRAINT [FK_DFP_Opcion] FOREIGN KEY([OpcionCriterioId])
REFERENCES [dbo].[OpcionesCriterioProducto] ([OpcionCriterioId])
GO
ALTER TABLE [dbo].[DetalleFacturaPersonalizacion] CHECK CONSTRAINT [FK_DFP_Opcion]
GO
ALTER TABLE [dbo].[ConfiguracionWashPoints]  WITH CHECK ADD  CONSTRAINT [CK_WP_Meta] CHECK  (([MetaLavados]>(0)))
GO
ALTER TABLE [dbo].[ConfiguracionWashPoints] CHECK CONSTRAINT [CK_WP_Meta]
GO
ALTER TABLE [dbo].[ConfiguracionSistema]  WITH CHECK ADD  CONSTRAINT [CK_Configuracion_IVA] CHECK  (([PorcentajeIVA]>=(0) AND [PorcentajeIVA]<=(100)))
GO
ALTER TABLE [dbo].[ConfiguracionSistema] CHECK CONSTRAINT [CK_Configuracion_IVA]
GO
ALTER TABLE [dbo].[PreguntasReserva]  WITH CHECK ADD  CONSTRAINT [CK_PreguntasReserva_Tipo] CHECK  (([TipoRespuesta]='LISTA' OR [TipoRespuesta]='SI_NO' OR [TipoRespuesta]='TEXTO'))
GO
ALTER TABLE [dbo].[PreguntasReserva] CHECK CONSTRAINT [CK_PreguntasReserva_Tipo]
GO
ALTER TABLE [dbo].[Servicios]  WITH CHECK ADD  CONSTRAINT [CK_Servicios_Duracion] CHECK  (([DuracionMinutos]>(0)))
GO
ALTER TABLE [dbo].[Servicios] CHECK CONSTRAINT [CK_Servicios_Duracion]
GO
ALTER TABLE [dbo].[Servicios]  WITH CHECK ADD  CONSTRAINT [CK_Servicios_Nivel] CHECK  (([NivelDetalle]='PREMIUM' OR [NivelDetalle]='PROFUNDO' OR [NivelDetalle]='INTERMEDIO' OR [NivelDetalle]='BASICO'))
GO
ALTER TABLE [dbo].[Servicios] CHECK CONSTRAINT [CK_Servicios_Nivel]
GO
ALTER TABLE [dbo].[Servicios]  WITH CHECK ADD  CONSTRAINT [CK_Servicios_Tarifa] CHECK  (([TarifaBase]>=(0)))
GO
ALTER TABLE [dbo].[Servicios] CHECK CONSTRAINT [CK_Servicios_Tarifa]
GO
ALTER TABLE [dbo].[Productos]  WITH CHECK ADD  CONSTRAINT [CK_Productos_Precio] CHECK  (([Precio]>=(0)))
GO
ALTER TABLE [dbo].[Productos] CHECK CONSTRAINT [CK_Productos_Precio]
GO
ALTER TABLE [dbo].[HorariosSucursal]  WITH CHECK ADD  CONSTRAINT [CK_HorariosSucursal_Dia] CHECK  (([DiaSemana]>=(1) AND [DiaSemana]<=(7)))
GO
ALTER TABLE [dbo].[HorariosSucursal] CHECK CONSTRAINT [CK_HorariosSucursal_Dia]
GO
ALTER TABLE [dbo].[HorariosSucursal]  WITH CHECK ADD  CONSTRAINT [CK_HorariosSucursal_Horas] CHECK  (([HoraInicio]<[HoraFin] AND ([FechaVigenciaHasta] IS NOT NULL AND [FechaVigenciaHasta]=[FechaVigenciaDesde] OR datediff(minute,[HoraInicio],[HoraFin])>=(480))))
GO
ALTER TABLE [dbo].[HorariosSucursal] CHECK CONSTRAINT [CK_HorariosSucursal_Horas]
GO
ALTER TABLE [dbo].[HorariosSucursal]  WITH CHECK ADD  CONSTRAINT [CK_HorariosSucursal_Vigencia] CHECK  (([FechaVigenciaHasta] IS NULL OR [FechaVigenciaHasta]>=[FechaVigenciaDesde]))
GO
ALTER TABLE [dbo].[HorariosSucursal] CHECK CONSTRAINT [CK_HorariosSucursal_Vigencia]
GO
ALTER TABLE [dbo].[SucursalServicios]  WITH CHECK ADD  CONSTRAINT [CK_SucursalServicios_Precio] CHECK  (([PrecioSucursal] IS NULL OR [PrecioSucursal]>=(0)))
GO
ALTER TABLE [dbo].[SucursalServicios] CHECK CONSTRAINT [CK_SucursalServicios_Precio]
GO
ALTER TABLE [dbo].[Vehiculos]  WITH CHECK ADD  CONSTRAINT [CK_Vehiculos_Anio] CHECK  (([Anio] IS NULL OR [Anio]>=(1950) AND [Anio]<=(2100)))
GO
ALTER TABLE [dbo].[Vehiculos] CHECK CONSTRAINT [CK_Vehiculos_Anio]
GO
ALTER TABLE [dbo].[Vehiculos]  WITH CHECK ADD  CONSTRAINT [CK_Vehiculos_Tamano] CHECK  (([CategoriaTamano]='OTRO' OR [CategoriaTamano]='PICKUP' OR [CategoriaTamano]='SUV' OR [CategoriaTamano]='GRANDE' OR [CategoriaTamano]='MEDIANO' OR [CategoriaTamano]='PEQUENO'))
GO
ALTER TABLE [dbo].[Vehiculos] CHECK CONSTRAINT [CK_Vehiculos_Tamano]
GO
ALTER TABLE [dbo].[OpcionesAsistente]  WITH CHECK ADD  CONSTRAINT [CK_OpcionesAsistente_Destino] CHECK  (([RespuestaFinal] IS NOT NULL AND [SiguientePreguntaId] IS NULL OR [RespuestaFinal] IS NULL AND [SiguientePreguntaId] IS NOT NULL))
GO
ALTER TABLE [dbo].[OpcionesAsistente] CHECK CONSTRAINT [CK_OpcionesAsistente_Destino]
GO
ALTER TABLE [dbo].[BloqueosAgenda]  WITH CHECK ADD  CONSTRAINT [CK_BloqueosAgenda_Rango] CHECK  (([DiaCompleto]=(1) AND [HoraInicio] IS NULL AND [HoraFin] IS NULL OR [DiaCompleto]=(0) AND [HoraInicio] IS NOT NULL AND [HoraFin] IS NOT NULL AND [HoraInicio]<[HoraFin]))
GO
ALTER TABLE [dbo].[BloqueosAgenda] CHECK CONSTRAINT [CK_BloqueosAgenda_Rango]
GO
ALTER TABLE [dbo].[CriteriosProducto]  WITH CHECK ADD  CONSTRAINT [CK_CriteriosProducto_Orden] CHECK  (([Orden]>(0)))
GO
ALTER TABLE [dbo].[CriteriosProducto] CHECK CONSTRAINT [CK_CriteriosProducto_Orden]
GO
ALTER TABLE [dbo].[TarjetasWashPoints]  WITH CHECK ADD  CONSTRAINT [CK_TarjetasWP_Ciclo] CHECK  (([CicloActual]>(0)))
GO
ALTER TABLE [dbo].[TarjetasWashPoints] CHECK CONSTRAINT [CK_TarjetasWP_Ciclo]
GO
ALTER TABLE [dbo].[TarjetasWashPoints]  WITH CHECK ADD  CONSTRAINT [CK_TarjetasWP_Lavados] CHECK  (([LavadosAcumulados]>=(0)))
GO
ALTER TABLE [dbo].[TarjetasWashPoints] CHECK CONSTRAINT [CK_TarjetasWP_Lavados]
GO
ALTER TABLE [dbo].[Citas]  WITH CHECK ADD  CONSTRAINT [CK_Citas_Horas] CHECK  (([HoraInicio]<[HoraFin]))
GO
ALTER TABLE [dbo].[Citas] CHECK CONSTRAINT [CK_Citas_Horas]
GO
ALTER TABLE [dbo].[Facturas]  WITH CHECK ADD  CONSTRAINT [CK_Facturas_Origen] CHECK  (([Origen]='MIXTA' OR [Origen]='PRODUCTOS' OR [Origen]='CITA'))
GO
ALTER TABLE [dbo].[Facturas] CHECK CONSTRAINT [CK_Facturas_Origen]
GO
ALTER TABLE [dbo].[Facturas]  WITH CHECK ADD  CONSTRAINT [CK_Facturas_Tipo] CHECK  (([TipoDocumento]='FACTURA' OR [TipoDocumento]='PROFORMA'))
GO
ALTER TABLE [dbo].[Facturas] CHECK CONSTRAINT [CK_Facturas_Tipo]
GO
ALTER TABLE [dbo].[Facturas]  WITH CHECK ADD  CONSTRAINT [CK_Facturas_TipoCambioVenta] CHECK  (([TipoCambioVenta] IS NULL AND [FechaTipoCambioVenta] IS NULL OR [TipoCambioVenta] IS NOT NULL AND [TipoCambioVenta]>(0) AND [FechaTipoCambioVenta] IS NOT NULL))
GO
ALTER TABLE [dbo].[Facturas] CHECK CONSTRAINT [CK_Facturas_TipoCambioVenta]
GO
ALTER TABLE [dbo].[Facturas]  WITH CHECK ADD  CONSTRAINT [CK_Facturas_Totales] CHECK  (([Subtotal]>=(0) AND [Impuesto]>=(0) AND [Total]>=(0)))
GO
ALTER TABLE [dbo].[Facturas] CHECK CONSTRAINT [CK_Facturas_Totales]
GO
ALTER TABLE [dbo].[NotificacionesCita]  WITH CHECK ADD  CONSTRAINT [CK_Notificaciones_Canal] CHECK  (([Canal]='WHATSAPP' OR [Canal]='SMS' OR [Canal]='EMAIL'))
GO
ALTER TABLE [dbo].[NotificacionesCita] CHECK CONSTRAINT [CK_Notificaciones_Canal]
GO
ALTER TABLE [dbo].[NotificacionesCita]  WITH CHECK ADD  CONSTRAINT [CK_Notificaciones_Estado] CHECK  (([Estado]='CANCELADA' OR [Estado]='ERROR' OR [Estado]='ENVIADA' OR [Estado]='PENDIENTE'))
GO
ALTER TABLE [dbo].[NotificacionesCita] CHECK CONSTRAINT [CK_Notificaciones_Estado]
GO
ALTER TABLE [dbo].[MovimientosWashPoints]  WITH CHECK ADD  CONSTRAINT [CK_MovimientosWP_Ciclo] CHECK  (([Ciclo]>(0)))
GO
ALTER TABLE [dbo].[MovimientosWashPoints] CHECK CONSTRAINT [CK_MovimientosWP_Ciclo]
GO
ALTER TABLE [dbo].[MovimientosWashPoints]  WITH CHECK ADD  CONSTRAINT [CK_MovimientosWP_Tipo] CHECK  (([TipoMovimiento]='AJUSTE' OR [TipoMovimiento]='CANJE' OR [TipoMovimiento]='ACUMULA'))
GO
ALTER TABLE [dbo].[MovimientosWashPoints] CHECK CONSTRAINT [CK_MovimientosWP_Tipo]
GO
ALTER TABLE [dbo].[RecordatoriosReserva]  WITH CHECK ADD  CONSTRAINT [CK_RecordatoriosReserva_Estado] CHECK  (([Estado]='ERROR' OR [Estado]='ENVIADO' OR [Estado]='ENVIANDO' OR [Estado]='PENDIENTE'))
GO
ALTER TABLE [dbo].[RecordatoriosReserva] CHECK CONSTRAINT [CK_RecordatoriosReserva_Estado]
GO
ALTER TABLE [dbo].[RecompensasWashPoints]  WITH CHECK ADD  CONSTRAINT [CK_RecompensasWP_Estado] CHECK  (([Estado]='VENCIDA' OR [Estado]='CANJEADA' OR [Estado]='DISPONIBLE'))
GO
ALTER TABLE [dbo].[RecompensasWashPoints] CHECK CONSTRAINT [CK_RecompensasWP_Estado]
GO
ALTER TABLE [dbo].[PagosFactura]  WITH CHECK ADD  CONSTRAINT [CK_PagosFactura_Monto] CHECK  (([Monto]>(0)))
GO
ALTER TABLE [dbo].[PagosFactura] CHECK CONSTRAINT [CK_PagosFactura_Monto]
GO
ALTER TABLE [dbo].[DetallesFactura]  WITH CHECK ADD  CONSTRAINT [CK_DetallesFactura_Cantidad] CHECK  (([Cantidad]>(0)))
GO
ALTER TABLE [dbo].[DetallesFactura] CHECK CONSTRAINT [CK_DetallesFactura_Cantidad]
GO
ALTER TABLE [dbo].[DetallesFactura]  WITH CHECK ADD  CONSTRAINT [CK_DetallesFactura_Descuento] CHECK  (([Descuento]>=(0) AND [Descuento]<=[Cantidad]*[PrecioUnitario]))
GO
ALTER TABLE [dbo].[DetallesFactura] CHECK CONSTRAINT [CK_DetallesFactura_Descuento]
GO
ALTER TABLE [dbo].[DetallesFactura]  WITH CHECK ADD  CONSTRAINT [CK_DetallesFactura_Impuesto] CHECK  (([PorcentajeImpuesto]>=(0) AND [PorcentajeImpuesto]<=(100)))
GO
ALTER TABLE [dbo].[DetallesFactura] CHECK CONSTRAINT [CK_DetallesFactura_Impuesto]
GO
ALTER TABLE [dbo].[DetallesFactura]  WITH CHECK ADD  CONSTRAINT [CK_DetallesFactura_Precio] CHECK  (([PrecioUnitario]>=(0)))
GO
ALTER TABLE [dbo].[DetallesFactura] CHECK CONSTRAINT [CK_DetallesFactura_Precio]
GO
ALTER TABLE [dbo].[DetallesFactura]  WITH CHECK ADD  CONSTRAINT [CK_DetallesFactura_Referencia] CHECK  (([TipoLinea]='S' AND [ServicioId] IS NOT NULL AND [ProductoId] IS NULL OR [TipoLinea]='P' AND [ProductoId] IS NOT NULL AND [ServicioId] IS NULL))
GO
ALTER TABLE [dbo].[DetallesFactura] CHECK CONSTRAINT [CK_DetallesFactura_Referencia]
GO
ALTER TABLE [dbo].[DetallesFactura]  WITH CHECK ADD  CONSTRAINT [CK_DetallesFactura_Tipo] CHECK  (([TipoLinea]='P' OR [TipoLinea]='S'))
GO
ALTER TABLE [dbo].[DetallesFactura] CHECK CONSTRAINT [CK_DetallesFactura_Tipo]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ============================================================================
   13. PROCEDIMIENTOS ALMACENADOS
   ============================================================================ */

-- Registro público: todo usuario nuevo se crea como Cliente.
CREATE   PROCEDURE [dbo].[sp_Usuario_RegistrarCliente]
    @NombreCompleto NVARCHAR(150),
    @Telefono VARCHAR(25),
    @Correo VARCHAR(150),
    @Direccion NVARCHAR(300),
    @FechaNacimiento DATE,
    @PasswordHash NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Correo = @Correo)
        THROW 50100, 'Ya existe un usuario con ese correo electrónico.', 1;

    INSERT INTO dbo.Usuarios
    (RolId, SucursalId, NombreCompleto, Telefono, Correo, Direccion, FechaNacimiento, PasswordHash)
    VALUES
    (1, NULL, @NombreCompleto, @Telefono, @Correo, @Direccion, @FechaNacimiento, @PasswordHash);

    SELECT SCOPE_IDENTITY() AS UsuarioId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Cambio de rol gestionado únicamente por el administrador.
CREATE   PROCEDURE [dbo].[sp_Usuario_CambiarRol]
    @AdministradorId INT,
    @UsuarioId INT,
    @NuevoRolId TINYINT,
    @SucursalId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.Usuarios
        WHERE UsuarioId = @AdministradorId AND RolId = 3 AND Activo = 1
    )
        THROW 50101, 'Solo el administrador puede cambiar roles.', 1;

    IF @NuevoRolId = 2 AND @SucursalId IS NULL
        THROW 50102, 'Un encargado debe estar asociado a una sucursal.', 1;

    UPDATE dbo.Usuarios
       SET RolId = @NuevoRolId,
           SucursalId = CASE WHEN @NuevoRolId = 2 THEN @SucursalId ELSE NULL END,
           FechaActualizacion = SYSDATETIME()
    WHERE UsuarioId = @UsuarioId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ============================================================================
   16. PROCEDIMIENTOS AUXILIARES DE HORARIOS
   ============================================================================ */

-- Verifica que una sucursal tenga al menos 5 días activos dentro de una vigencia.
CREATE   PROCEDURE [dbo].[sp_Horario_ValidarSemana]
    @SucursalId INT,
    @Fecha DATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Dias INT;

    SELECT @Dias = COUNT(DISTINCT DiaSemana)
    FROM dbo.HorariosSucursal
    WHERE SucursalId = @SucursalId
      AND Activo = 1
      AND @Fecha >= FechaVigenciaDesde
      AND (FechaVigenciaHasta IS NULL OR @Fecha <= FechaVigenciaHasta);

    SELECT
        @Dias AS DiasConfigurados,
        CAST(CASE WHEN @Dias >= 5 THEN 1 ELSE 0 END AS BIT) AS CumpleMinimoCincoDias;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Crea una cita y calcula automáticamente la hora final según la duración del servicio.
CREATE   PROCEDURE [dbo].[sp_Cita_Crear]
    @ClienteId INT,
    @SucursalId INT,
    @ServicioId INT,
    @VehiculoId INT,
    @Fecha DATE,
    @HoraInicio TIME(0),
    @CreadoPorUsuarioId INT,
    @Observaciones NVARCHAR(700) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Duracion INT;
    DECLARE @HoraFin TIME(0);

    SELECT @Duracion = DuracionMinutos
    FROM dbo.Servicios
    WHERE ServicioId = @ServicioId AND Activo = 1;

    IF @Duracion IS NULL
        THROW 50110, 'El servicio no existe o se encuentra inactivo.', 1;

    SET @HoraFin = CAST(DATEADD(MINUTE, @Duracion, CAST(@HoraInicio AS DATETIME2)) AS TIME(0));

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.Usuarios
        WHERE UsuarioId = @ClienteId AND RolId = 1 AND Activo = 1
    )
        THROW 50111, 'El cliente no existe o está inactivo.', 1;

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.Vehiculos
        WHERE VehiculoId = @VehiculoId AND ClienteId = @ClienteId AND Activo = 1
    )
        THROW 50112, 'El vehículo no pertenece al cliente.', 1;

    INSERT INTO dbo.Citas
    (ClienteId, SucursalId, ServicioId, VehiculoId, EstadoCitaId,
     Fecha, HoraInicio, HoraFin, Observaciones, CreadoPorUsuarioId)
    VALUES
    (@ClienteId, @SucursalId, @ServicioId, @VehiculoId, 1,
     @Fecha, @HoraInicio, @HoraFin, @Observaciones, @CreadoPorUsuarioId);

    DECLARE @CitaId BIGINT = SCOPE_IDENTITY();

    SELECT * FROM dbo.Citas WHERE CitaId = @CitaId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- El cliente confirma su propia cita.
CREATE   PROCEDURE [dbo].[sp_Cita_ConfirmarCliente]
    @CitaId BIGINT,
    @ClienteId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.Citas
        WHERE CitaId = @CitaId
          AND ClienteId = @ClienteId
          AND EstadoCitaId IN (1,3)
    )
        THROW 50120, 'La cita no pertenece al cliente o no puede confirmarse.', 1;

    UPDATE dbo.Citas
       SET EstadoCitaId = 2,
           CreadoPorUsuarioId = @ClienteId,
           FechaActualizacion = SYSDATETIME()
    WHERE CitaId = @CitaId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Cambia una cita a Completada. Dispara automáticamente WashPoints.
CREATE   PROCEDURE [dbo].[sp_Cita_Completar]
    @CitaId BIGINT,
    @UsuarioActorId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RolId TINYINT, @SucursalActor INT, @SucursalCita INT;

    SELECT @RolId = RolId, @SucursalActor = SucursalId
    FROM dbo.Usuarios
    WHERE UsuarioId = @UsuarioActorId AND Activo = 1;

    SELECT @SucursalCita = SucursalId
    FROM dbo.Citas
    WHERE CitaId = @CitaId AND EstadoCitaId IN (1,2,3);

    IF @SucursalCita IS NULL
        THROW 50140, 'La cita no existe o no puede completarse.', 1;

    IF @RolId = 2 AND @SucursalActor <> @SucursalCita
        THROW 50141, 'El encargado solo puede completar citas de su sucursal.', 1;

    IF @RolId NOT IN (2,3)
        THROW 50142, 'Solo un encargado o administrador puede completar la cita.', 1;

    UPDATE dbo.Citas
       SET EstadoCitaId = 4,
           CreadoPorUsuarioId = @UsuarioActorId,
           FechaActualizacion = SYSDATETIME()
    WHERE CitaId = @CitaId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Cancelación: cliente >=24h, encargado >=1h.
CREATE   PROCEDURE [dbo].[sp_Cita_Cancelar]
    @CitaId BIGINT,
    @UsuarioActorId INT,
    @Motivo NVARCHAR(400)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RolId TINYINT,
            @SucursalActor INT,
            @ClienteId INT,
            @SucursalCita INT,
            @Fecha DATE,
            @HoraInicio TIME(0),
            @FechaHoraCita DATETIME2(0);

    SELECT @RolId = RolId, @SucursalActor = SucursalId
    FROM dbo.Usuarios
    WHERE UsuarioId = @UsuarioActorId AND Activo = 1;

    SELECT @ClienteId = ClienteId,
           @SucursalCita = SucursalId,
           @Fecha = Fecha,
           @HoraInicio = HoraInicio
    FROM dbo.Citas
    WHERE CitaId = @CitaId AND EstadoCitaId NOT IN (4,5,6);

    IF @ClienteId IS NULL
        THROW 50121, 'La cita no existe o ya no puede cancelarse.', 1;

    SET @FechaHoraCita =
        CAST(CONVERT(CHAR(10), @Fecha, 120) + ' ' + CONVERT(CHAR(8), @HoraInicio, 108) AS DATETIME2(0));

    IF @RolId = 1
    BEGIN
        IF @ClienteId <> @UsuarioActorId
            THROW 50122, 'El cliente solo puede cancelar sus propias citas.', 1;

        IF DATEDIFF(MINUTE, SYSDATETIME(), @FechaHoraCita) < 1440
            THROW 50123, 'El cliente solo puede cancelar con al menos 24 horas de anticipación.', 1;
    END
    ELSE IF @RolId = 2
    BEGIN
        IF @SucursalActor <> @SucursalCita
            THROW 50124, 'El encargado solo puede cancelar citas de su sucursal.', 1;

        IF DATEDIFF(MINUTE, SYSDATETIME(), @FechaHoraCita) < 60
            THROW 50125, 'El encargado solo puede cancelar hasta 1 hora antes de la cita.', 1;
    END
    ELSE
        THROW 50126, 'La cancelación normal corresponde al cliente o encargado.', 1;

    UPDATE dbo.Citas
       SET EstadoCitaId = 5,
           MotivoCancelacion = @Motivo,
           CreadoPorUsuarioId = @UsuarioActorId,
           FechaActualizacion = SYSDATETIME()
    WHERE CitaId = @CitaId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Bloquea un día o rango de horas y cancela automáticamente citas afectadas.
CREATE   PROCEDURE [dbo].[sp_Agenda_Bloquear]
    @SucursalId INT,
    @Fecha DATE,
    @DiaCompleto BIT,
    @HoraInicio TIME(0) = NULL,
    @HoraFin TIME(0) = NULL,
    @Motivo NVARCHAR(300),
    @UsuarioActorId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @RolId TINYINT, @SucursalActor INT;

    SELECT @RolId = RolId, @SucursalActor = SucursalId
    FROM dbo.Usuarios
    WHERE UsuarioId = @UsuarioActorId AND Activo = 1;

    IF @RolId NOT IN (2,3)
        THROW 50150, 'Solo el encargado o administrador puede bloquear agenda.', 1;

    IF @RolId = 2 AND @SucursalActor <> @SucursalId
        THROW 50151, 'El encargado solo puede gestionar el horario de su sucursal.', 1;

    IF @DiaCompleto = 0 AND (@HoraInicio IS NULL OR @HoraFin IS NULL OR @HoraInicio >= @HoraFin)
        THROW 50152, 'Debe indicar un rango de horas válido.', 1;

    BEGIN TRANSACTION;

    INSERT INTO dbo.BloqueosAgenda
    (SucursalId, Fecha, DiaCompleto, HoraInicio, HoraFin, Motivo, CreadoPorUsuarioId)
    VALUES
    (@SucursalId, @Fecha, @DiaCompleto,
     CASE WHEN @DiaCompleto=1 THEN NULL ELSE @HoraInicio END,
     CASE WHEN @DiaCompleto=1 THEN NULL ELSE @HoraFin END,
     @Motivo, @UsuarioActorId);

    UPDATE dbo.Citas
       SET EstadoCitaId = 5,
           MotivoCancelacion = N'Cancelada por bloqueo de agenda: ' + @Motivo,
           CreadoPorUsuarioId = @UsuarioActorId,
           FechaActualizacion = SYSDATETIME()
    WHERE SucursalId = @SucursalId
      AND Fecha = @Fecha
      AND EstadoCitaId NOT IN (4,5,6)
      AND
      (
          @DiaCompleto = 1
          OR (HoraInicio < @HoraFin AND HoraFin > @HoraInicio)
      );

    COMMIT TRANSACTION;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ============================================================================
   15. PROCEDIMIENTOS DE DASHBOARD Y REPORTES
   ============================================================================ */

-- Dashboard Administrador: citas por sucursal del día actual.
CREATE   PROCEDURE [dbo].[sp_DashboardAdmin_CitasHoy]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.SucursalId,
        s.Nombre AS Sucursal,
        COUNT(c.CitaId) AS CantidadCitas
    FROM dbo.Sucursales s
    LEFT JOIN dbo.Citas c
      ON c.SucursalId = s.SucursalId
     AND c.Fecha = CAST(GETDATE() AS DATE)
     AND c.EstadoCitaId <> 5
    WHERE s.Activa = 1
    GROUP BY s.SucursalId, s.Nombre
    ORDER BY s.Nombre;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Dashboard Encargado: total de citas por estado de su sucursal.
CREATE   PROCEDURE [dbo].[sp_DashboardEncargado_CitasPorEstado]
    @EncargadoId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SucursalId INT;

    SELECT @SucursalId = SucursalId
    FROM dbo.Usuarios
    WHERE UsuarioId = @EncargadoId AND RolId = 2 AND Activo = 1;

    IF @SucursalId IS NULL
        THROW 50180, 'El usuario no es un encargado activo.', 1;

    SELECT
        e.EstadoCitaId,
        e.Nombre AS Estado,
        e.ColorHex,
        COUNT(c.CitaId) AS Cantidad
    FROM dbo.EstadosCita e
    LEFT JOIN dbo.Citas c
      ON c.EstadoCitaId = e.EstadoCitaId
     AND c.SucursalId = @SucursalId
    GROUP BY e.EstadoCitaId, e.Nombre, e.ColorHex
    ORDER BY e.EstadoCitaId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Devuelve citas que deben recordarse aproximadamente 24h antes.
CREATE   PROCEDURE [dbo].[sp_Notificaciones_CitasPendientes]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.CitaId,
        u.NombreCompleto,
        u.Correo,
        u.Telefono,
        c.Fecha,
        c.HoraInicio,
        s.Nombre AS Servicio,
        su.Nombre AS Sucursal
    FROM dbo.Citas c
    INNER JOIN dbo.Usuarios u ON u.UsuarioId = c.ClienteId
    INNER JOIN dbo.Servicios s ON s.ServicioId = c.ServicioId
    INNER JOIN dbo.Sucursales su ON su.SucursalId = c.SucursalId
    WHERE c.Notificado = 0
      AND c.EstadoCitaId IN (1,2,3)
      AND DATEADD(MINUTE,
                  DATEDIFF(MINUTE, 0, c.HoraInicio),
                  CAST(c.Fecha AS DATETIME2(0)))
          BETWEEN DATEADD(HOUR, 23, SYSDATETIME()) AND DATEADD(HOUR, 25, SYSDATETIME())
    ORDER BY c.Fecha, c.HoraInicio;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Canje de recompensa y apertura del siguiente ciclo.
CREATE   PROCEDURE [dbo].[sp_WashPoints_CanjearRecompensa]
    @RecompensaWashPointsId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @TarjetaId BIGINT, @Ciclo INT;

    SELECT @TarjetaId = TarjetaWashPointsId,
           @Ciclo = Ciclo
    FROM dbo.RecompensasWashPoints
    WHERE RecompensaWashPointsId = @RecompensaWashPointsId
      AND Estado = 'DISPONIBLE';

    IF @TarjetaId IS NULL
        THROW 50170, 'La recompensa no existe o no está disponible.', 1;

    BEGIN TRANSACTION;

    UPDATE dbo.RecompensasWashPoints
       SET Estado = 'CANJEADA',
           FechaCanje = SYSDATETIME()
    WHERE RecompensaWashPointsId = @RecompensaWashPointsId;

    INSERT INTO dbo.MovimientosWashPoints
    (TarjetaWashPointsId, CitaId, TipoMovimiento, Cantidad, Ciclo, Descripcion)
    VALUES
    (@TarjetaId, NULL, 'CANJE', 0, @Ciclo, N'Recompensa WashPoints canjeada.');

    UPDATE dbo.TarjetasWashPoints
       SET CicloActual = CicloActual + 1,
           LavadosAcumulados = 0,
           RecompensaDisponible = 0,
           FechaActualizacion = SYSDATETIME()
    WHERE TarjetaWashPointsId = @TarjetaId;

    COMMIT TRANSACTION;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Notificacion_MarcarEnviada]
    @CitaId BIGINT,
    @Canal VARCHAR(20),
    @Destinatario NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.NotificacionesCita
    (CitaId, Canal, Destinatario, FechaProgramada, FechaEnvio, Estado)
    VALUES
    (@CitaId, @Canal, @Destinatario, SYSDATETIME(), SYSDATETIME(), 'ENVIADA');

    UPDATE dbo.Citas
       SET Notificado = 1,
           FechaNotificacion = SYSDATETIME(),
           FechaActualizacion = SYSDATETIME()
    WHERE CitaId = @CitaId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Factura_MarcarCorreoEnviado]
    @FacturaId BIGINT,
    @RutaPdf NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Facturas
       SET EnviadaCorreo = 1,
           FechaEnvioCorreo = SYSDATETIME(),
           RutaPdf = COALESCE(@RutaPdf, RutaPdf)
    WHERE FacturaId = @FacturaId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Pasa proforma a factura firme/completada.
CREATE   PROCEDURE [dbo].[sp_Factura_Finalizar]
    @FacturaId BIGINT,
    @UsuarioActorId INT,
    @RutaPdf NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RolId TINYINT, @SucursalUsuario INT, @SucursalFactura INT;

    SELECT @RolId = RolId, @SucursalUsuario = SucursalId
    FROM dbo.Usuarios
    WHERE UsuarioId = @UsuarioActorId AND Activo = 1;

    SELECT @SucursalFactura = SucursalId
    FROM dbo.Facturas
    WHERE FacturaId = @FacturaId AND EstadoFacturaId <> 4;

    IF @SucursalFactura IS NULL
        THROW 50163, 'La factura no existe o está anulada.', 1;

    IF @RolId NOT IN (2,3)
        THROW 50164, 'Solo encargado o administrador puede finalizar facturas.', 1;

    IF @RolId = 2 AND @SucursalUsuario <> @SucursalFactura
        THROW 50165, 'El encargado solo puede facturar en su sucursal.', 1;

    UPDATE dbo.Facturas
       SET TipoDocumento = 'FACTURA',
           EstadoFacturaId = 3,
           RutaPdf = @RutaPdf
    WHERE FacturaId = @FacturaId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Crea factura únicamente de productos para un cliente.
CREATE   PROCEDURE [dbo].[sp_Factura_CrearVentaProductos]
    @ClienteId INT,
    @SucursalId INT,
    @UsuarioActorId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.Usuarios
        WHERE UsuarioId = @UsuarioActorId AND RolId IN (2,3) AND Activo = 1
    )
        THROW 50162, 'Solo encargado o administrador puede registrar facturas.', 1;

    INSERT INTO dbo.Facturas
    (CitaId, ClienteId, SucursalId, EstadoFacturaId, TipoDocumento, Origen)
    VALUES
    (NULL, @ClienteId, @SucursalId, 2, 'FACTURA', 'PRODUCTOS');

    SELECT SCOPE_IDENTITY() AS FacturaId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Consulta de citas según rol, útil para Cliente / Encargado / Administrador.
CREATE   PROCEDURE [dbo].[sp_ConsultarCitas]
    @UsuarioId INT,
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL,
    @ClienteFiltroId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RolId TINYINT, @SucursalId INT;

    SELECT @RolId = RolId, @SucursalId = SucursalId
    FROM dbo.Usuarios
    WHERE UsuarioId = @UsuarioId AND Activo = 1;

    IF @RolId IS NULL
        THROW 50183, 'Usuario no válido.', 1;

    SELECT *
    FROM dbo.vw_Agenda a
    WHERE
        (
            (@RolId = 1 AND a.ClienteId = @UsuarioId)
            OR
            (@RolId = 2 AND a.SucursalId = @SucursalId AND (@ClienteFiltroId IS NULL OR a.ClienteId = @ClienteFiltroId))
            OR
            (@RolId = 3)
        )
      AND (@FechaInicio IS NULL OR a.Fecha >= @FechaInicio)
      AND (@FechaFin IS NULL OR a.Fecha <= @FechaFin)
    ORDER BY a.Fecha DESC, a.HoraInicio DESC;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Cita_RegistrarRespuesta]
    @CitaId BIGINT,
    @PreguntaReservaId INT,
    @Respuesta NVARCHAR(700)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Citas WHERE CitaId = @CitaId)
        THROW 50113, 'La cita indicada no existe.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.PreguntasReserva WHERE PreguntaReservaId = @PreguntaReservaId AND Activa = 1)
        THROW 50114, 'La pregunta indicada no existe o está inactiva.', 1;

    IF EXISTS
    (
        SELECT 1 FROM dbo.RespuestasReserva
        WHERE CitaId = @CitaId AND PreguntaReservaId = @PreguntaReservaId
    )
        UPDATE dbo.RespuestasReserva
           SET Respuesta = @Respuesta
        WHERE CitaId = @CitaId AND PreguntaReservaId = @PreguntaReservaId;
    ELSE
        INSERT INTO dbo.RespuestasReserva (CitaId, PreguntaReservaId, Respuesta)
        VALUES (@CitaId, @PreguntaReservaId, @Respuesta);
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Reporte de reservas por rango de fechas y estado opcional.
CREATE   PROCEDURE [dbo].[sp_ReporteReservas]
    @FechaInicio DATE,
    @FechaFin DATE,
    @EstadoCitaId TINYINT = NULL,
    @SucursalId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @FechaFin < @FechaInicio
        THROW 50181, 'La fecha final no puede ser menor que la fecha inicial.', 1;

    SELECT *
    FROM dbo.vw_Agenda
    WHERE Fecha BETWEEN @FechaInicio AND @FechaFin
      AND (@EstadoCitaId IS NULL OR EstadoCitaId = @EstadoCitaId)
      AND (@SucursalId IS NULL OR SucursalId = @SucursalId)
    ORDER BY Fecha, HoraInicio;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Reporte de ingresos: únicamente facturas completadas.
CREATE   PROCEDURE [dbo].[sp_ReporteIngresos]
    @FechaInicio DATE,
    @FechaFin DATE,
    @SucursalId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @FechaFin < @FechaInicio
        THROW 50182, 'La fecha final no puede ser menor que la fecha inicial.', 1;

    SELECT
        FacturaId,
        Fecha,
        Cliente,
        Sucursal,
        TipoDocumento,
        Origen,
        Subtotal,
        Impuesto,
        Total
    FROM dbo.vw_FacturasConsulta
    WHERE Estado = 'Completada'
      AND CAST(Fecha AS DATE) BETWEEN @FechaInicio AND @FechaFin
      AND (@SucursalId IS NULL OR SucursalId = @SucursalId)
    ORDER BY Fecha;

    SELECT
        SUM(Subtotal) AS SubtotalGeneral,
        SUM(Impuesto) AS ImpuestoGeneral,
        SUM(Total) AS IngresoTotal
    FROM dbo.Facturas
    WHERE EstadoFacturaId = 3
      AND CAST(Fecha AS DATE) BETWEEN @FechaInicio AND @FechaFin
      AND (@SucursalId IS NULL OR SucursalId = @SucursalId);
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Consulta de facturas según rol.
CREATE   PROCEDURE [dbo].[sp_ConsultarFacturas]
    @UsuarioId INT,
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL,
    @ClienteFiltroId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RolId TINYINT, @SucursalId INT;

    SELECT @RolId = RolId, @SucursalId = SucursalId
    FROM dbo.Usuarios
    WHERE UsuarioId = @UsuarioId AND Activo = 1;

    IF @RolId IS NULL
        THROW 50184, 'Usuario no válido.', 1;

    SELECT *
    FROM dbo.vw_FacturasConsulta f
    WHERE
        (
            (@RolId = 1 AND f.ClienteId = @UsuarioId)
            OR
            (@RolId = 2 AND f.SucursalId = @SucursalId AND (@ClienteFiltroId IS NULL OR f.ClienteId = @ClienteFiltroId))
            OR
            (@RolId = 3)
        )
      AND (@FechaInicio IS NULL OR CAST(f.Fecha AS DATE) >= @FechaInicio)
      AND (@FechaFin IS NULL OR CAST(f.Fecha AS DATE) <= @FechaFin)
    ORDER BY f.Fecha DESC;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Solo un encargado puede reprogramar una cita.
CREATE   PROCEDURE [dbo].[sp_Cita_Reprogramar]
    @CitaId BIGINT,
    @EncargadoId INT,
    @NuevaFecha DATE,
    @NuevaHoraInicio TIME(0),
    @NuevoServicioId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @SucursalEncargado INT,
            @SucursalCita INT,
            @Duracion INT,
            @NuevaHoraFin TIME(0),
            @Precio DECIMAL(18,2),
            @IVA DECIMAL(5,2);

    SELECT @SucursalEncargado = SucursalId
    FROM dbo.Usuarios
    WHERE UsuarioId = @EncargadoId AND RolId = 2 AND Activo = 1;

    IF @SucursalEncargado IS NULL
        THROW 50130, 'El usuario indicado no es un encargado activo.', 1;

    SELECT @SucursalCita = SucursalId
    FROM dbo.Citas
    WHERE CitaId = @CitaId AND EstadoCitaId NOT IN (4,5,6);

    IF @SucursalCita IS NULL
        THROW 50131, 'La cita no existe o no puede reprogramarse.', 1;

    IF @SucursalEncargado <> @SucursalCita
        THROW 50132, 'El encargado solo puede reprogramar citas de su sucursal.', 1;

    SELECT @Duracion = s.DuracionMinutos,
           @Precio = COALESCE(ss.PrecioSucursal, s.TarifaBase)
    FROM dbo.Servicios s
    LEFT JOIN dbo.SucursalServicios ss
      ON ss.ServicioId = s.ServicioId
     AND ss.SucursalId = @SucursalCita
     AND ss.Activo = 1
    WHERE s.ServicioId = @NuevoServicioId AND s.Activo = 1;

    IF @Duracion IS NULL OR @Precio IS NULL
        THROW 50133, 'El nuevo servicio no está disponible en la sucursal.', 1;

    SELECT @IVA = PorcentajeIVA
    FROM dbo.ConfiguracionSistema
    WHERE ConfiguracionSistemaId = 1;

    SET @NuevaHoraFin = CAST(DATEADD(MINUTE, @Duracion, CAST(@NuevaHoraInicio AS DATETIME2)) AS TIME(0));

    BEGIN TRANSACTION;

    UPDATE dbo.Citas
       SET ServicioId = @NuevoServicioId,
           Fecha = @NuevaFecha,
           HoraInicio = @NuevaHoraInicio,
           HoraFin = @NuevaHoraFin,
           EstadoCitaId = 3,
           CreadoPorUsuarioId = @EncargadoId,
           FechaActualizacion = SYSDATETIME()
    WHERE CitaId = @CitaId;

    UPDATE d
       SET d.ServicioId = @NuevoServicioId,
           d.Descripcion = s.Nombre,
           d.PrecioUnitario = @Precio,
           d.PorcentajeImpuesto = @IVA
    FROM dbo.DetallesFactura d
    INNER JOIN dbo.Facturas f ON f.FacturaId = d.FacturaId
    INNER JOIN dbo.Servicios s ON s.ServicioId = @NuevoServicioId
    WHERE f.CitaId = @CitaId
      AND d.TipoLinea = 'S';

    COMMIT TRANSACTION;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Agrega servicios adicionales a la facturación.
CREATE   PROCEDURE [dbo].[sp_Factura_AgregarServicio]
    @FacturaId BIGINT,
    @ServicioId INT,
    @Cantidad DECIMAL(10,2) = 1,
    @Descuento DECIMAL(18,2) = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Precio DECIMAL(18,2), @Nombre NVARCHAR(120), @IVA DECIMAL(5,2);

    SELECT @Precio = TarifaBase, @Nombre = Nombre
    FROM dbo.Servicios
    WHERE ServicioId = @ServicioId AND Activo = 1;

    IF @Precio IS NULL
        THROW 50161, 'El servicio no existe o está inactivo.', 1;

    SELECT @IVA = PorcentajeIVA FROM dbo.ConfiguracionSistema WHERE ConfiguracionSistemaId = 1;

    INSERT INTO dbo.DetallesFactura
    (FacturaId, TipoLinea, ServicioId, ProductoId, Descripcion,
     Cantidad, PrecioUnitario, PorcentajeImpuesto, Descuento)
    VALUES
    (@FacturaId, 'S', @ServicioId, NULL, @Nombre,
     @Cantidad, @Precio, @IVA, @Descuento);

    UPDATE dbo.Facturas
       SET Origen = CASE WHEN CitaId IS NULL THEN 'MIXTA' ELSE Origen END
    WHERE FacturaId = @FacturaId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Agrega productos a una proforma/factura.
CREATE   PROCEDURE [dbo].[sp_Factura_AgregarProducto]
    @FacturaId BIGINT,
    @ProductoId INT,
    @Cantidad DECIMAL(10,2),
    @Descuento DECIMAL(18,2) = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Precio DECIMAL(18,2), @Nombre NVARCHAR(120), @IVA DECIMAL(5,2);

    SELECT @Precio = Precio, @Nombre = Nombre
    FROM dbo.Productos
    WHERE ProductoId = @ProductoId AND Activo = 1;

    IF @Precio IS NULL
        THROW 50160, 'El producto no existe o está inactivo.', 1;

    SELECT @IVA = PorcentajeIVA FROM dbo.ConfiguracionSistema WHERE ConfiguracionSistemaId = 1;

    INSERT INTO dbo.DetallesFactura
    (FacturaId, TipoLinea, ServicioId, ProductoId, Descripcion,
     Cantidad, PrecioUnitario, PorcentajeImpuesto, Descuento)
    VALUES
    (@FacturaId, 'P', NULL, @ProductoId, @Nombre,
     @Cantidad, @Precio, @IVA, @Descuento);

    UPDATE dbo.Facturas
       SET Origen = CASE WHEN CitaId IS NULL THEN 'PRODUCTOS' ELSE 'MIXTA' END
    WHERE FacturaId = @FacturaId;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Dashboard Administrador: 3 servicios más vendidos.
CREATE   PROCEDURE [dbo].[sp_DashboardAdmin_Top3Servicios]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (3)
        ServicioId, Nombre, CantidadVendida, TotalVendido
    FROM dbo.vw_ServiciosMasVendidos
    ORDER BY CantidadVendida DESC, TotalVendido DESC;
END;


GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Dashboard Administrador: 3 productos más vendidos.
CREATE   PROCEDURE [dbo].[sp_DashboardAdmin_Top3Productos]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (3)
        ProductoId, Nombre, Categoria, CantidadVendida, TotalVendido
    FROM dbo.vw_ProductosMasVendidos
    ORDER BY CantidadVendida DESC, TotalVendido DESC;
END;


GO
INSERT [dbo].[Roles] ([RolId], [Nombre], [Descripcion]) VALUES (1, N'Cliente', N'Registra citas y consulta sus citas, facturas, vehículos y WashPoints.')
GO
INSERT [dbo].[Roles] ([RolId], [Nombre], [Descripcion]) VALUES (2, N'Encargado', N'Gestiona la sucursal asignada, horarios, agenda, citas y facturación.')
GO
INSERT [dbo].[Roles] ([RolId], [Nombre], [Descripcion]) VALUES (3, N'Administrador', N'Administra usuarios, sucursales, servicios, productos, horarios y reportes globales.')
GO
INSERT [dbo].[ConfiguracionSistema] ([ConfiguracionSistemaId], [NombreNegocio], [DescripcionNegocio], [PorcentajeIVA], [CorreoNegocio], [TelefonoNegocio], [Activa]) VALUES (1, N'WashLabs', N'Autolavado y centro de detallado automotriz administrado por EvoGroup, con gestión de citas, servicios y venta de productos para cuidado vehicular.', CAST(13.00 AS Decimal(5, 2)), NULL, NULL, 1)
GO
SET IDENTITY_INSERT [dbo].[Sucursales] ON

GO
INSERT [dbo].[Sucursales] ([SucursalId], [Nombre], [Descripcion], [Telefono], [Direccion], [Correo], [Activa], [FechaCreacion]) VALUES (1, N'WashLabs San José', N'Sucursal principal de WashLabs.', N'2222-0001', N'San José, Costa Rica', N'sanjose@washlabs.cr', 1, CAST(N'2026-10-04T21:11:15.0000000' AS DateTime2))
GO
INSERT [dbo].[Sucursales] ([SucursalId], [Nombre], [Descripcion], [Telefono], [Direccion], [Correo], [Activa], [FechaCreacion]) VALUES (2, N'WashLabs Alajuela', N'Sucursal de atención WashLabs en Alajuela.', N'2222-0002', N'Alajuela, Costa Rica', N'alajuela@washlabs.cr', 1, CAST(N'2026-10-04T21:11:15.0000000' AS DateTime2))
GO
INSERT [dbo].[Sucursales] ([SucursalId], [Nombre], [Descripcion], [Telefono], [Direccion], [Correo], [Activa], [FechaCreacion]) VALUES (4, N'WashLabs Heredia', N'', N'2222-0003', N'Heredia, Costa Rica', N'heredia@washlabs.cr', 1, CAST(N'2026-10-11T00:25:42.0000000' AS DateTime2))
GO
INSERT [dbo].[Sucursales] ([SucursalId], [Nombre], [Descripcion], [Telefono], [Direccion], [Correo], [Activa], [FechaCreacion]) VALUES (9, N'WashLabs San Rafael 3', N'Centro de lavado y cuidado automotriz.', N'2222-4446', N'San Rafael de Alajuela, 200 metros al norte de la iglesia.', N'sanrafael@washlabs.co', 1, CAST(N'2026-10-31T22:36:30.0000000' AS DateTime2))
GO
INSERT [dbo].[Sucursales] ([SucursalId], [Nombre], [Descripcion], [Telefono], [Direccion], [Correo], [Activa], [FechaCreacion]) VALUES (1005, N'Sucursal Escazú', N'Lavado de vehiculos premium', N'2222-0456', N'300 metros norte cruce de la iglesia.', N'washlabs.escazu@washalbs.cr', 1, CAST(N'2026-11-08T14:46:19.0000000' AS DateTime2))
GO
SET IDENTITY_INSERT [dbo].[Sucursales] OFF
GO
SET IDENTITY_INSERT [dbo].[Servicios] ON

GO
INSERT [dbo].[Servicios] ([ServicioId], [Nombre], [Descripcion], [TarifaBase], [DuracionMinutos], [TipoLavado], [NivelDetalle], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (1, N'Wash Express', N'Lavado exterior, shampoo pH neutro, limpieza de aros y secado.', CAST(6000.00 AS Decimal(18, 2)), 40, N'EXTERIOR', N'BASICO', 1, CAST(N'2026-10-04T21:11:14.0000000' AS DateTime2), N'/images/servicios/wash-express.jpg')
GO
INSERT [dbo].[Servicios] ([ServicioId], [Nombre], [Descripcion], [TarifaBase], [DuracionMinutos], [TipoLavado], [NivelDetalle], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (2, N'Wash Complete', N'Lavado exterior, aspirado, limpieza interior básica y brillo de llantas.', CAST(10000.00 AS Decimal(18, 2)), 60, N'COMPLETO', N'INTERMEDIO', 1, CAST(N'2026-10-04T21:11:14.0000000' AS DateTime2), N'/images/servicios/wash-complete.jpg')
GO
INSERT [dbo].[Servicios] ([ServicioId], [Nombre], [Descripcion], [TarifaBase], [DuracionMinutos], [TipoLavado], [NivelDetalle], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (3, N'Interior Deep Clean', N'Aspirado profundo, limpieza de tapicería y alfombras y acondicionamiento interior.', CAST(18000.00 AS Decimal(18, 2)), 120, N'INTERIOR', N'PROFUNDO', 1, CAST(N'2026-10-04T21:11:14.0000000' AS DateTime2), N'/images/servicios/interior-deep-clean.jpg')
GO
INSERT [dbo].[Servicios] ([ServicioId], [Nombre], [Descripcion], [TarifaBase], [DuracionMinutos], [TipoLavado], [NivelDetalle], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (4, N'Baño Descontaminante', N'Lavado técnico y remoción química o mecánica de contaminantes adheridos a la pintura.', CAST(22000.00 AS Decimal(18, 2)), 90, N'EXTERIOR', N'PROFUNDO', 1, CAST(N'2026-10-04T21:11:14.0000000' AS DateTime2), N'/images/servicios/bano-descontaminante.jpg')
GO
INSERT [dbo].[Servicios] ([ServicioId], [Nombre], [Descripcion], [TarifaBase], [DuracionMinutos], [TipoLavado], [NivelDetalle], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (5, N'Nano Cerámico', N'Lavado de preparación y protección nano-cerámica de mantenimiento con acabado hidrofóbico.', CAST(30000.00 AS Decimal(18, 2)), 120, N'PROTECCION', N'PREMIUM', 1, CAST(N'2026-10-04T21:11:14.0000000' AS DateTime2), N'/images/servicios/nano-ceramico.jpg')
GO
INSERT [dbo].[Servicios] ([ServicioId], [Nombre], [Descripcion], [TarifaBase], [DuracionMinutos], [TipoLavado], [NivelDetalle], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (6, N'Cerámico Premium', N'Descontaminación, preparación de superficie y aplicación de protección cerámica de mayor duración.', CAST(65000.00 AS Decimal(18, 2)), 240, N'PROTECCION', N'PREMIUM', 1, CAST(N'2026-10-04T21:11:14.0000000' AS DateTime2), N'/images/servicios/ceramico-premium.jpg')
GO
INSERT [dbo].[Servicios] ([ServicioId], [Nombre], [Descripcion], [TarifaBase], [DuracionMinutos], [TipoLavado], [NivelDetalle], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (15, N'A4 Paula - Lavado exterior', N'Servicio de prueba de lavado exterior.', CAST(4500.00 AS Decimal(18, 2)), 30, N'EXTERIOR', N'BASICO', 1, CAST(N'2026-10-27T19:47:11.0000000' AS DateTime2), N'/images/servicios/lavado-exterior.jpg')
GO
INSERT [dbo].[Servicios] ([ServicioId], [Nombre], [Descripcion], [TarifaBase], [DuracionMinutos], [TipoLavado], [NivelDetalle], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (16, N'A4 Paula - Limpieza interior', N'Servicio de prueba de limpieza interior.', CAST(6500.00 AS Decimal(18, 2)), 60, N'INTERIOR', N'INTERMEDIO', 1, CAST(N'2026-10-27T19:47:11.0000000' AS DateTime2), N'/images/servicios/limpieza-interior.jpg')
GO
INSERT [dbo].[Servicios] ([ServicioId], [Nombre], [Descripcion], [TarifaBase], [DuracionMinutos], [TipoLavado], [NivelDetalle], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (17, N'A4 Paula - Lavado completo', N'Lavado completo.', CAST(15000.00 AS Decimal(18, 2)), 190, N'PROTECCION', N'PROFUNDO', 1, CAST(N'2026-10-27T19:47:11.0000000' AS DateTime2), N'/images/servicios/lavado-completo.jpg')
GO
INSERT [dbo].[Servicios] ([ServicioId], [Nombre], [Descripcion], [TarifaBase], [DuracionMinutos], [TipoLavado], [NivelDetalle], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (18, N'A4 Paula - Protección de pintura', N'Servicio de prueba de protección de pintura.', CAST(15000.00 AS Decimal(18, 2)), 120, N'PROTECCION', N'PREMIUM', 1, CAST(N'2026-10-27T19:47:11.0000000' AS DateTime2), N'/images/servicios/proteccion-pintura.jpg')
GO
INSERT [dbo].[Servicios] ([ServicioId], [Nombre], [Descripcion], [TarifaBase], [DuracionMinutos], [TipoLavado], [NivelDetalle], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (3007, N'Lavado de motor', N'Lavado de motor', CAST(15000.00 AS Decimal(18, 2)), 50, N'COMPLETO', N'PROFUNDO', 1, CAST(N'2026-11-08T14:43:02.0000000' AS DateTime2), N'/images/cargas/ee021874e5ff45b8a1df94ba77d52868.jpg')
GO
SET IDENTITY_INSERT [dbo].[Servicios] OFF
GO
SET IDENTITY_INSERT [dbo].[CategoriasProducto] ON

GO
INSERT [dbo].[CategoriasProducto] ([CategoriaProductoId], [Nombre], [Descripcion], [Activa]) VALUES (1, N'Shampoo', N'Shampoos para lavado y cuidado de pintura.', 1)
GO
INSERT [dbo].[CategoriasProducto] ([CategoriaProductoId], [Nombre], [Descripcion], [Activa]) VALUES (2, N'Ceras y selladores', N'Productos de protección y acabado.', 1)
GO
INSERT [dbo].[CategoriasProducto] ([CategoriaProductoId], [Nombre], [Descripcion], [Activa]) VALUES (3, N'Aromatizantes', N'Fragancias y productos para interior.', 1)
GO
INSERT [dbo].[CategoriasProducto] ([CategoriaProductoId], [Nombre], [Descripcion], [Activa]) VALUES (4, N'Microfibras y accesorios', N'Microfibras, aplicadores, cepillos y accesorios.', 1)
GO
INSERT [dbo].[CategoriasProducto] ([CategoriaProductoId], [Nombre], [Descripcion], [Activa]) VALUES (5, N'Llantas y plásticos', N'Productos para llantas, plásticos y superficies exteriores.', 1)
GO
INSERT [dbo].[CategoriasProducto] ([CategoriaProductoId], [Nombre], [Descripcion], [Activa]) VALUES (6, N'Vidrios', N'Limpiadores y tratamientos para vidrios.', 1)
GO
INSERT [dbo].[CategoriasProducto] ([CategoriaProductoId], [Nombre], [Descripcion], [Activa]) VALUES (7, N'Kits', N'Kits configurables de cuidado vehicular.', 1)
GO
SET IDENTITY_INSERT [dbo].[CategoriasProducto] OFF
GO
SET IDENTITY_INSERT [dbo].[Productos] ON

GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (1, 7, N'Kit WashLabs Custom Care', N'Kit de cuidado vehicular configurable por el cliente.', CAST(15000.00 AS Decimal(18, 2)), N'WashLabs', N'Kit', N'WL-KIT-001', 1, 1, CAST(N'2026-10-04T21:11:14.0000000' AS DateTime2), N'/images/productos/kit-cuidado.png')
GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (2, 3, N'Aromatizante para interior cítrico', N'Aromatizante en atomizador para refrescar el ambiente del habitáculo con fragancia cítrica.', CAST(3000.00 AS Decimal(18, 2)), N'WashLabs', N'Atomizador de 120 ml', N'WL-ARO-001', 0, 1, CAST(N'2026-10-10T19:40:55.0000000' AS DateTime2), N'/images/productos/aromatizante-citrico.png')
GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (3, 2, N'Cera líquida de carnauba', N'Cera líquida para proteger la pintura y mejorar el brillo después del lavado y secado.', CAST(8500.00 AS Decimal(18, 2)), N'WashLabs', N'Botella de 500 ml', N'WL-CER-001', 0, 1, CAST(N'2026-10-10T19:40:55.0000000' AS DateTime2), N'/images/productos/cera-carnauba.png')
GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (4, 5, N'Limpiador de llantas y aros', N'Limpiador para desprender suciedad de llantas y aros con ayuda de un cepillo y posterior enjuague.', CAST(6000.00 AS Decimal(18, 2)), N'WashLabs', N'Atomizador de 500 ml', N'WL-LLA-001', 0, 1, CAST(N'2026-10-10T19:40:55.0000000' AS DateTime2), N'/images/productos/limpiador-llantas-aros.png')
GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (5, 5, N'Abrillantador de llantas', N'Acabado satinado para los costados de las llantas; aplicar con espuma sobre la superficie limpia y seca.', CAST(6500.00 AS Decimal(18, 2)), N'WashLabs', N'Botella de 500 ml', N'WL-LLA-002', 0, 1, CAST(N'2026-10-10T19:40:55.0000000' AS DateTime2), N'/images/productos/abrillantador-llantas.png')
GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (6, 4, N'Pack de microfibras multiuso 5pk', N'Cinco paños de microfibra de 40 x 40 cm para limpieza y acabado de superficies del vehículo.', CAST(5500.00 AS Decimal(18, 2)), N'WashLabs', N'Paquete de 5 unidades', N'WL-MIC-002', 0, 1, CAST(N'2026-10-10T19:40:55.0000000' AS DateTime2), N'/images/productos/microfibras-pack-3.png')
GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (7, 1, N'Shampoo automotriz pH neutro', N'Shampoo concentrado para lavado manual de carrocería; remueve suciedad y facilita el enjuague.', CAST(5500.00 AS Decimal(18, 2)), N'WashLabs', N'Botella de 500 ml', N'WL-SHP-001', 0, 1, CAST(N'2026-10-10T19:40:55.0000000' AS DateTime2), N'/images/productos/shampoo-ph-neutro.png')
GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (12, 1, N'A4 Paula - Shampoo', N'Producto de prueba para mantenimiento de shampoo.', CAST(3500.00 AS Decimal(18, 2)), N'WashLabs', N'500 ml', N'A4-PAULA-001', 0, 1, CAST(N'2026-10-27T19:47:11.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (13, 2, N'A4 Paula - Cera', N'Producto de prueba para mantenimiento de cera.', CAST(6500.00 AS Decimal(18, 2)), N'WashLabs', N'250 g', N'A4-PAULA-002', 0, 1, CAST(N'2026-10-27T19:47:11.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (14, 3, N'A4 Paula - Aromatizante', N'Producto de prueba para mantenimiento de aromatizante.', CAST(2500.00 AS Decimal(18, 2)), N'WashLabs', N'100 ml', N'A4-PAULA-003', 0, 1, CAST(N'2026-10-27T19:47:11.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (15, 4, N'A4 Paula - Microfibra', N'Producto de prueba para mantenimiento de microfibras.', CAST(2500.00 AS Decimal(18, 2)), N'WashLabs', N'Paquete de 3', N'A4-PAULA-004', 0, 1, CAST(N'2026-10-27T19:47:11.0000000' AS DateTime2), NULL)
GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (2008, 5, N'Abrillantador de llantas premium', N'Abrillantador de llantas premium', CAST(8900.00 AS Decimal(18, 2)), N'CarWash', N'Unidad', N'SKU-985', 0, 1, CAST(N'2026-11-01T21:10:58.0000000' AS DateTime2), N'/images/cargas/31d44b6989504c20b71d995e063d1f52.png')
GO
INSERT [dbo].[Productos] ([ProductoId], [CategoriaProductoId], [Nombre], [Descripcion], [Precio], [Marca], [Presentacion], [SKU], [EsPersonalizable], [Activo], [FechaCreacion], [ImagenUrl]) VALUES (3008, 6, N'Limpiador de vidrios', N'Limpiador de Vidrios multiuso.', CAST(6200.00 AS Decimal(18, 2)), N'WashLabs', N'100ml', N'WL-01-02', 0, 1, CAST(N'2026-11-08T14:53:39.0000000' AS DateTime2), N'/images/cargas/b8da9438610b49bda3e9b935a7c5539b.jpg')
GO
SET IDENTITY_INSERT [dbo].[Productos] OFF
GO
SET IDENTITY_INSERT [dbo].[SucursalServicios] ON

GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (1, 2, 1, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (2, 2, 2, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (3, 2, 3, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (4, 2, 4, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (5, 2, 5, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (6, 2, 6, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (7, 1, 1, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (8, 1, 2, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (9, 1, 3, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (10, 1, 4, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (11, 1, 5, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (12, 1, 6, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (16, 4, 1, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (17, 4, 2, NULL, 1)
GO
INSERT [dbo].[SucursalServicios] ([SucursalServicioId], [SucursalId], [ServicioId], [PrecioSucursal], [Activo]) VALUES (18, 4, 3, NULL, 1)
GO
SET IDENTITY_INSERT [dbo].[SucursalServicios] OFF
GO
SET IDENTITY_INSERT [dbo].[HorariosSucursal] ON

GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (1, 2, 1, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-04' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (2, 2, 2, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-04' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (3, 2, 3, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-04' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (4, 2, 4, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-04' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (5, 2, 5, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-04' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (6, 2, 6, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-04' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (7, 1, 1, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-04' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (8, 1, 2, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-04' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (9, 1, 3, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-04' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (10, 1, 4, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-04' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (11, 1, 5, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-04' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (12, 1, 6, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-04' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (19, 4, 1, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-01' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (20, 4, 2, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-01' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (21, 4, 3, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-01' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (22, 4, 4, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-01' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (23, 4, 5, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-01' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (24, 4, 6, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-10-01' AS Date), NULL, 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (39, 1005, 1, CAST(N'08:00:00' AS Time), CAST(N'17:00:00' AS Time), CAST(N'2026-11-09' AS Date), CAST(N'2026-11-09' AS Date), 1)
GO
INSERT [dbo].[HorariosSucursal] ([HorarioSucursalId], [SucursalId], [DiaSemana], [HoraInicio], [HoraFin], [FechaVigenciaDesde], [FechaVigenciaHasta], [Activo]) VALUES (40, 1005, 3, CAST(N'08:15:00' AS Time), CAST(N'15:30:00' AS Time), CAST(N'2026-11-18' AS Date), CAST(N'2026-11-18' AS Date), 1)
GO
SET IDENTITY_INSERT [dbo].[HorariosSucursal] OFF
GO
INSERT [dbo].[EstadosCita] ([EstadoCitaId], [Nombre], [ColorHex]) VALUES (1, N'Pendiente', N'#FFC107')
GO
INSERT [dbo].[EstadosCita] ([EstadoCitaId], [Nombre], [ColorHex]) VALUES (2, N'Confirmada', N'#0D6EFD')
GO
INSERT [dbo].[EstadosCita] ([EstadoCitaId], [Nombre], [ColorHex]) VALUES (3, N'Reprogramada', N'#6F42C1')
GO
INSERT [dbo].[EstadosCita] ([EstadoCitaId], [Nombre], [ColorHex]) VALUES (4, N'Completada', N'#198754')
GO
INSERT [dbo].[EstadosCita] ([EstadoCitaId], [Nombre], [ColorHex]) VALUES (5, N'Cancelada', N'#DC3545')
GO
INSERT [dbo].[EstadosCita] ([EstadoCitaId], [Nombre], [ColorHex]) VALUES (6, N'No asistió', N'#6C757D')
GO
INSERT [dbo].[EstadosFactura] ([EstadoFacturaId], [Nombre]) VALUES (4, N'Anulada')
GO
INSERT [dbo].[EstadosFactura] ([EstadoFacturaId], [Nombre]) VALUES (3, N'Completada')
GO
INSERT [dbo].[EstadosFactura] ([EstadoFacturaId], [Nombre]) VALUES (2, N'Pendiente')
GO
INSERT [dbo].[EstadosFactura] ([EstadoFacturaId], [Nombre]) VALUES (1, N'Proforma')
GO
INSERT [dbo].[MetodosPago] ([MetodoPagoId], [Nombre], [Activo]) VALUES (1, N'Efectivo', 1)
GO
INSERT [dbo].[MetodosPago] ([MetodoPagoId], [Nombre], [Activo]) VALUES (2, N'Tarjeta', 1)
GO
INSERT [dbo].[MetodosPago] ([MetodoPagoId], [Nombre], [Activo]) VALUES (3, N'SINPE', 1)
GO
SET IDENTITY_INSERT [dbo].[PreguntasReserva] ON

GO
INSERT [dbo].[PreguntasReserva] ([PreguntaReservaId], [Pregunta], [TipoRespuesta], [Obligatoria], [Orden], [Activa]) VALUES (1, N'¿El vehículo presenta barro, suciedad excesiva o contaminación especial?', N'SI_NO', 1, 1, 1)
GO
INSERT [dbo].[PreguntasReserva] ([PreguntaReservaId], [Pregunta], [TipoRespuesta], [Obligatoria], [Orden], [Activa]) VALUES (2, N'¿El vehículo posee accesorios, modificaciones o áreas que requieran cuidado especial?', N'SI_NO', 1, 2, 1)
GO
INSERT [dbo].[PreguntasReserva] ([PreguntaReservaId], [Pregunta], [TipoRespuesta], [Obligatoria], [Orden], [Activa]) VALUES (3, N'¿Desea indicar alguna observación o solicitud especial para el servicio?', N'TEXTO', 1, 3, 1)
GO
SET IDENTITY_INSERT [dbo].[PreguntasReserva] OFF
GO
INSERT [dbo].[ConfiguracionWashPoints] ([ConfiguracionWashPointsId], [MetaLavados], [DescripcionRecompensa], [Activa]) VALUES (1, 10, N'Lavado Wash Express gratuito', 1)
GO
SET IDENTITY_INSERT [dbo].[CategoriasAsistente] ON

GO
INSERT [dbo].[CategoriasAsistente] ([CategoriaAsistenteId], [Nombre], [Descripcion], [Orden], [Activa]) VALUES (1, N'Servicios', N'Información sobre tipos de lavado y detallado.', 1, 1)
GO
INSERT [dbo].[CategoriasAsistente] ([CategoriaAsistenteId], [Nombre], [Descripcion], [Orden], [Activa]) VALUES (2, N'Reservaciones', N'Ayuda sobre citas y reservaciones.', 2, 1)
GO
INSERT [dbo].[CategoriasAsistente] ([CategoriaAsistenteId], [Nombre], [Descripcion], [Orden], [Activa]) VALUES (3, N'Horarios y sucursales', N'Orientación sobre horarios y ubicaciones.', 3, 1)
GO
INSERT [dbo].[CategoriasAsistente] ([CategoriaAsistenteId], [Nombre], [Descripcion], [Orden], [Activa]) VALUES (4, N'Productos', N'Información sobre productos de cuidado vehicular.', 4, 1)
GO
INSERT [dbo].[CategoriasAsistente] ([CategoriaAsistenteId], [Nombre], [Descripcion], [Orden], [Activa]) VALUES (5, N'WashPoints', N'Información sobre el programa de fidelización.', 5, 1)
GO
SET IDENTITY_INSERT [dbo].[CategoriasAsistente] OFF
GO
SET IDENTITY_INSERT [dbo].[PreguntasAsistente] ON

GO
INSERT [dbo].[PreguntasAsistente] ([PreguntaAsistenteId], [CategoriaAsistenteId], [TextoPregunta], [EsInicial], [Orden], [Activa]) VALUES (1, 1, N'¿Qué desea saber sobre nuestros servicios?', 1, 1, 1)
GO
INSERT [dbo].[PreguntasAsistente] ([PreguntaAsistenteId], [CategoriaAsistenteId], [TextoPregunta], [EsInicial], [Orden], [Activa]) VALUES (2, 2, N'¿Qué necesita hacer con una cita?', 1, 1, 1)
GO
INSERT [dbo].[PreguntasAsistente] ([PreguntaAsistenteId], [CategoriaAsistenteId], [TextoPregunta], [EsInicial], [Orden], [Activa]) VALUES (3, 3, N'¿Qué información necesita?', 1, 1, 1)
GO
INSERT [dbo].[PreguntasAsistente] ([PreguntaAsistenteId], [CategoriaAsistenteId], [TextoPregunta], [EsInicial], [Orden], [Activa]) VALUES (4, 4, N'¿Qué desea consultar sobre productos?', 1, 1, 1)
GO
INSERT [dbo].[PreguntasAsistente] ([PreguntaAsistenteId], [CategoriaAsistenteId], [TextoPregunta], [EsInicial], [Orden], [Activa]) VALUES (5, 5, N'¿Qué desea saber sobre WashPoints?', 1, 1, 1)
GO
SET IDENTITY_INSERT [dbo].[PreguntasAsistente] OFF
GO
SET IDENTITY_INSERT [dbo].[OpcionesAsistente] ON

GO
INSERT [dbo].[OpcionesAsistente] ([OpcionAsistenteId], [PreguntaAsistenteId], [TextoOpcion], [RespuestaFinal], [SiguientePreguntaId], [Orden], [Activa]) VALUES (1, 1, N'Tipos de lavado', N'WashLabs ofrece Wash Express, Wash Complete, Interior Deep Clean, Baño Descontaminante, Nano Cerámico y Cerámico Premium.', NULL, 1, 1)
GO
INSERT [dbo].[OpcionesAsistente] ([OpcionAsistenteId], [PreguntaAsistenteId], [TextoOpcion], [RespuestaFinal], [SiguientePreguntaId], [Orden], [Activa]) VALUES (2, 1, N'Duración de los servicios', N'La duración depende del servicio y se muestra en el catálogo antes de reservar.', NULL, 2, 1)
GO
INSERT [dbo].[OpcionesAsistente] ([OpcionAsistenteId], [PreguntaAsistenteId], [TextoOpcion], [RespuestaFinal], [SiguientePreguntaId], [Orden], [Activa]) VALUES (3, 2, N'Consultar una cita', N'Abre Reservas para consultar fechas, horarios, servicios, estados y respuestas de las citas de la sucursal.', NULL, 1, 1)
GO
INSERT [dbo].[OpcionesAsistente] ([OpcionAsistenteId], [PreguntaAsistenteId], [TextoOpcion], [RespuestaFinal], [SiguientePreguntaId], [Orden], [Activa]) VALUES (4, 2, N'Finalizar un servicio', N'El encargado puede marcar un servicio como completado desde el detalle de una reserva. El lavado se acredita una sola vez a la matrícula.', NULL, 2, 1)
GO
INSERT [dbo].[OpcionesAsistente] ([OpcionAsistenteId], [PreguntaAsistenteId], [TextoOpcion], [RespuestaFinal], [SiguientePreguntaId], [Orden], [Activa]) VALUES (5, 3, N'Información de sucursales', N'Consulta en Inicio los nombres, direcciones, teléfonos y correos de las sucursales. El detalle de una reserva muestra su fecha y horario.', NULL, 1, 1)
GO
INSERT [dbo].[OpcionesAsistente] ([OpcionAsistenteId], [PreguntaAsistenteId], [TextoOpcion], [RespuestaFinal], [SiguientePreguntaId], [Orden], [Activa]) VALUES (6, 4, N'Productos disponibles', N'WashLabs puede ofrecer shampoos, ceras, selladores, aromatizantes, microfibras, accesorios y kits.', NULL, 1, 1)
GO
INSERT [dbo].[OpcionesAsistente] ([OpcionAsistenteId], [PreguntaAsistenteId], [TextoOpcion], [RespuestaFinal], [SiguientePreguntaId], [Orden], [Activa]) VALUES (7, 5, N'¿Cómo acumulo lavados?', N'Cada cita completada suma un lavado a la matrícula del vehículo.', NULL, 1, 1)
GO
INSERT [dbo].[OpcionesAsistente] ([OpcionAsistenteId], [PreguntaAsistenteId], [TextoOpcion], [RespuestaFinal], [SiguientePreguntaId], [Orden], [Activa]) VALUES (8, 5, N'¿Cuándo recibo una recompensa?', N'Al completar 10 lavados en la misma matrícula se habilita una recompensa.', NULL, 2, 1)
GO
INSERT [dbo].[OpcionesAsistente] ([OpcionAsistenteId], [PreguntaAsistenteId], [TextoOpcion], [RespuestaFinal], [SiguientePreguntaId], [Orden], [Activa]) VALUES (9, 5, N'¿Los puntos son por cliente?', N'No. El progreso se controla de forma independiente por matrícula.', NULL, 3, 1)
GO
SET IDENTITY_INSERT [dbo].[OpcionesAsistente] OFF
GO
SET IDENTITY_INSERT [dbo].[CriteriosProducto] ON

GO
INSERT [dbo].[CriteriosProducto] ([CriterioProductoId], [ProductoId], [Nombre], [EsModificable], [Obligatorio], [Orden]) VALUES (1, 1, N'Tipo de shampoo', 1, 1, 1)
GO
INSERT [dbo].[CriteriosProducto] ([CriterioProductoId], [ProductoId], [Nombre], [EsModificable], [Obligatorio], [Orden]) VALUES (2, 1, N'Protección', 1, 1, 2)
GO
INSERT [dbo].[CriteriosProducto] ([CriterioProductoId], [ProductoId], [Nombre], [EsModificable], [Obligatorio], [Orden]) VALUES (3, 1, N'Aroma', 1, 1, 3)
GO
INSERT [dbo].[CriteriosProducto] ([CriterioProductoId], [ProductoId], [Nombre], [EsModificable], [Obligatorio], [Orden]) VALUES (4, 1, N'Presentación del kit', 0, 1, 4)
GO
SET IDENTITY_INSERT [dbo].[CriteriosProducto] OFF
GO
SET IDENTITY_INSERT [dbo].[OpcionesCriterioProducto] ON

GO
INSERT [dbo].[OpcionesCriterioProducto] ([OpcionCriterioId], [CriterioProductoId], [Nombre], [AjustePrecio], [Activa]) VALUES (1, 1, N'pH neutro', CAST(0.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[OpcionesCriterioProducto] ([OpcionCriterioId], [CriterioProductoId], [Nombre], [AjustePrecio], [Activa]) VALUES (2, 1, N'Snow Foam', CAST(1000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[OpcionesCriterioProducto] ([OpcionCriterioId], [CriterioProductoId], [Nombre], [AjustePrecio], [Activa]) VALUES (3, 2, N'Cera líquida', CAST(0.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[OpcionesCriterioProducto] ([OpcionCriterioId], [CriterioProductoId], [Nombre], [AjustePrecio], [Activa]) VALUES (4, 2, N'Sellador cerámico', CAST(3500.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[OpcionesCriterioProducto] ([OpcionCriterioId], [CriterioProductoId], [Nombre], [AjustePrecio], [Activa]) VALUES (5, 3, N'Cítrico', CAST(0.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[OpcionesCriterioProducto] ([OpcionCriterioId], [CriterioProductoId], [Nombre], [AjustePrecio], [Activa]) VALUES (6, 3, N'Auto nuevo', CAST(0.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[OpcionesCriterioProducto] ([OpcionCriterioId], [CriterioProductoId], [Nombre], [AjustePrecio], [Activa]) VALUES (7, 3, N'Vainilla', CAST(0.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[OpcionesCriterioProducto] ([OpcionCriterioId], [CriterioProductoId], [Nombre], [AjustePrecio], [Activa]) VALUES (8, 4, N'WashLabs Standard', CAST(0.00 AS Decimal(18, 2)), 1)
GO
SET IDENTITY_INSERT [dbo].[OpcionesCriterioProducto] OFF
GO

-- Identidades ficticias para la base nueva. El equipo define las claves localmente.
INSERT dbo.Usuarios (RolId, SucursalId, NombreCompleto, Telefono, Correo, Direccion, PasswordHash, Activo)
SELECT RolId, NULL, N'Administración Demo', '2222-0101', 'admin.demo@example.invalid',
       N'Dirección de demostración', N'ACCESO_NO_CONFIGURADO', 1
FROM dbo.Roles WHERE Nombre = 'Administrador';

INSERT dbo.Usuarios (RolId, SucursalId, NombreCompleto, Telefono, Correo, Direccion, PasswordHash, Activo)
SELECT r.RolId, s.SucursalId, N'Encargado Demo', '2222-0102', 'encargado.demo@example.invalid',
       N'Dirección de demostración', N'ACCESO_NO_CONFIGURADO', 1
FROM dbo.Roles r CROSS JOIN dbo.Sucursales s
WHERE r.Nombre = 'Encargado' AND s.Nombre = N'WashLabs Alajuela';

IF (SELECT COUNT(*) FROM dbo.PreguntasReserva WHERE Activa = 1) <> 3
    THROW 51001, N'Se necesitan tres preguntas activas para la demostración.', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Correo = 'encargado.demo@example.invalid' AND SucursalId IS NOT NULL)
    THROW 51002, N'Falta el encargado de demostración con sucursal asignada.', 1;
GO
