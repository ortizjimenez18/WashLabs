-- SQL Server 2019. Ejecutar primero en una base de demostración seleccionada explícitamente.
SET XACT_ABORT ON;
IF DB_NAME() IN (N'master', N'tempdb', N'model', N'msdb')
    THROW 51001, N'Seleccione una base de WashLabs.', 1;
IF OBJECT_ID(N'dbo.Productos', N'U') IS NULL
    THROW 51002, N'La base seleccionada no contiene el esquema de WashLabs.', 1;

IF OBJECT_ID(N'dbo.TraduccionesContenido', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TraduccionesContenido
    (
        Tipo varchar(32) COLLATE Latin1_General_100_BIN2 NOT NULL,
        RegistroId int NOT NULL,
        Campo varchar(24) COLLATE Latin1_General_100_BIN2 NOT NULL,
        Cultura varchar(5) NOT NULL,
        Texto nvarchar(2000) NOT NULL,
        CONSTRAINT PK_TraduccionesContenido PRIMARY KEY (Cultura, Tipo, RegistroId, Campo),
        CONSTRAINT CK_TraduccionesContenido_Cultura CHECK (Cultura IN ('en-US', 'fr-FR')),
        CONSTRAINT CK_TraduccionesContenido_Texto CHECK (LEN(LTRIM(RTRIM(Texto))) > 0),
        CONSTRAINT CK_TraduccionesContenido_TipoCampo CHECK
        (
            (Tipo IN ('Producto', 'Servicio', 'CategoriaAsistente') AND Campo IN ('Nombre', 'Descripcion'))
            OR (Tipo = 'CategoriaProducto' AND Campo = 'Nombre')
            OR (Tipo IN ('PreguntaReserva', 'PreguntaAsistente') AND Campo = 'Pregunta')
            OR (Tipo = 'OpcionAsistente' AND Campo IN ('Texto', 'Respuesta'))
        )
    );
END;
-- El texto en es-CR se conserva en la tabla de origen.
-- Cada traducción se mantiene con Tipo, ID del registro, Campo y Cultura.
