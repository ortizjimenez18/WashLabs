-- SQL Server 2019. Ejecutar en la base WashLabs seleccionada.
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET QUOTED_IDENTIFIER ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
IF OBJECT_ID(N'dbo.Facturas', N'U') IS NULL OR OBJECT_ID(N'dbo.TarjetasWashPoints', N'U') IS NULL
    THROW 51001, N'Seleccione una base WashLabs compatible.', 1;

BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.CanjesFacturaWashPoints', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CanjesFacturaWashPoints
    (
        FacturaId bigint NOT NULL,
        TarjetaWashPointsId bigint NOT NULL,
        DetalleFacturaId bigint NULL,
        Ciclo int NOT NULL,
        Modo char(1) NOT NULL,
        ProductoId int NULL,
        ServicioId int NULL,
        Estado tinyint NOT NULL,
        Beneficio decimal(18,2) NOT NULL,
        CONSTRAINT PK_CanjesFacturaWashPoints PRIMARY KEY (FacturaId),
        CONSTRAINT FK_CanjesWP_Factura FOREIGN KEY (FacturaId) REFERENCES dbo.Facturas(FacturaId),
        CONSTRAINT FK_CanjesWP_Tarjeta FOREIGN KEY (TarjetaWashPointsId) REFERENCES dbo.TarjetasWashPoints(TarjetaWashPointsId),
        CONSTRAINT FK_CanjesWP_Detalle FOREIGN KEY (DetalleFacturaId) REFERENCES dbo.DetallesFactura(DetalleFacturaId),
        CONSTRAINT FK_CanjesWP_Producto FOREIGN KEY (ProductoId) REFERENCES dbo.Productos(ProductoId),
        CONSTRAINT FK_CanjesWP_Servicio FOREIGN KEY (ServicioId) REFERENCES dbo.Servicios(ServicioId),
        CONSTRAINT CK_CanjesWP_Estado CHECK (Estado IN (0,1,2) AND Ciclo > 0 AND Beneficio >= 0),
        CONSTRAINT CK_CanjesWP_Eleccion CHECK
        (
            (Modo = 'D' AND ProductoId IS NULL AND ServicioId IS NULL AND Beneficio <= 10000)
            OR (Modo = 'P' AND ProductoId IS NOT NULL AND ServicioId IS NULL)
            OR (Modo = 'S' AND ProductoId IS NULL AND ServicioId IS NOT NULL)
        )
    );
    CREATE UNIQUE INDEX UX_CanjesWP_TarjetaCiclo ON dbo.CanjesFacturaWashPoints(TarjetaWashPointsId,Ciclo)
        WHERE Estado < 2;
END;
IF COL_LENGTH(N'dbo.CanjesFacturaWashPoints', N'DetalleFacturaId') IS NULL
    ALTER TABLE dbo.CanjesFacturaWashPoints ADD DetalleFacturaId bigint NULL;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CanjesWP_Detalle')
    ALTER TABLE dbo.CanjesFacturaWashPoints WITH CHECK ADD CONSTRAINT FK_CanjesWP_Detalle
        FOREIGN KEY (DetalleFacturaId) REFERENCES dbo.DetallesFactura(DetalleFacturaId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CanjesFacturaWashPoints') AND name = N'UX_CanjesWP_Detalle')
    CREATE UNIQUE INDEX UX_CanjesWP_Detalle ON dbo.CanjesFacturaWashPoints(DetalleFacturaId)
        WHERE DetalleFacturaId IS NOT NULL;

DECLARE @Meta int = (SELECT TOP (1) MetaLavados FROM dbo.ConfiguracionWashPoints WHERE Activa = 1 ORDER BY ConfiguracionWashPointsId);
DECLARE @Descripcion nvarchar(250) = (SELECT TOP (1) DescripcionRecompensa FROM dbo.ConfiguracionWashPoints WHERE Activa = 1 ORDER BY ConfiguracionWashPointsId);
IF @Meta > 0
BEGIN
    DECLARE @Ciclos TABLE (TarjetaWashPointsId bigint NOT NULL, Ciclo int NOT NULL, PRIMARY KEY (TarjetaWashPointsId, Ciclo));
    WHILE EXISTS (SELECT 1 FROM dbo.TarjetasWashPoints WHERE LavadosAcumulados >= @Meta)
    BEGIN
        DELETE FROM @Ciclos;
        INSERT @Ciclos (TarjetaWashPointsId, Ciclo)
        SELECT TarjetaWashPointsId, CicloActual FROM dbo.TarjetasWashPoints WHERE LavadosAcumulados >= @Meta;

        INSERT dbo.RecompensasWashPoints (TarjetaWashPointsId, Ciclo, Descripcion, Estado, FechaGeneracion)
        SELECT c.TarjetaWashPointsId, c.Ciclo, COALESCE(@Descripcion, N'WashPoints'), 'DISPONIBLE', SYSDATETIME()
        FROM @Ciclos c
        WHERE NOT EXISTS (SELECT 1 FROM dbo.RecompensasWashPoints r
            WHERE r.TarjetaWashPointsId = c.TarjetaWashPointsId AND r.Ciclo = c.Ciclo);

        UPDATE t SET LavadosAcumulados = LavadosAcumulados - @Meta, CicloActual = CicloActual + 1
        FROM dbo.TarjetasWashPoints t JOIN @Ciclos c ON c.TarjetaWashPointsId = t.TarjetaWashPointsId;
    END;
END;

UPDATE t SET RecompensaDisponible = CASE WHEN EXISTS (SELECT 1 FROM dbo.RecompensasWashPoints r
    WHERE r.TarjetaWashPointsId = t.TarjetaWashPointsId AND r.Estado = 'DISPONIBLE') THEN 1 ELSE 0 END
FROM dbo.TarjetasWashPoints t;
COMMIT;
