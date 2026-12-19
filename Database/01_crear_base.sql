IF DB_ID(N'ReclamosDB') IS NULL
    CREATE DATABASE ReclamosDB;
GO

USE ReclamosDB;
GO

IF OBJECT_ID(N'dbo.CategoriasReclamos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CategoriasReclamos (
        CategoriaID INT IDENTITY(1,1) NOT NULL,
        Nombre      NVARCHAR(100) NOT NULL,
        Descripcion NVARCHAR(100) NULL,
        Estado      BIT NOT NULL CONSTRAINT DF_CategoriasReclamos_Estado DEFAULT (1),
        CONSTRAINT PK_CategoriasReclamos PRIMARY KEY (CategoriaID)
    );
END
GO

IF OBJECT_ID(N'dbo.EstadosReclamos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EstadosReclamos (
        EstadoID    INT IDENTITY(1,1) NOT NULL,
        Descripcion NVARCHAR(100) NOT NULL,
        CONSTRAINT PK_EstadosReclamos PRIMARY KEY (EstadoID),
        CONSTRAINT UQ_EstadosReclamos_Descripcion UNIQUE (Descripcion)
    );
END
GO

IF OBJECT_ID(N'dbo.Reclamos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Reclamos (
        ReclamoID         INT IDENTITY(1,1) NOT NULL,
        NumeroReclamo     NVARCHAR(30)  NOT NULL,
        NombreSolicitante NVARCHAR(150) NOT NULL,
        Documento         NVARCHAR(30)  NOT NULL,
        Asunto            NVARCHAR(150) NOT NULL,
        CategoriaID       INT NOT NULL,
        Descripcion       NVARCHAR(MAX) NOT NULL,
        EstadoID          INT NOT NULL,
        FechaRegistro     DATETIME NOT NULL CONSTRAINT DF_Reclamos_FechaRegistro DEFAULT (GETDATE()),
        CONSTRAINT PK_Reclamos PRIMARY KEY (ReclamoID),
        CONSTRAINT UQ_Reclamos_NumeroReclamo UNIQUE (NumeroReclamo),
        CONSTRAINT FK_Reclamos_CategoriasReclamos FOREIGN KEY (CategoriaID) REFERENCES dbo.CategoriasReclamos (CategoriaID),
        CONSTRAINT FK_Reclamos_EstadosReclamos FOREIGN KEY (EstadoID) REFERENCES dbo.EstadosReclamos (EstadoID)
    );
    CREATE INDEX IX_Reclamos_CategoriaID ON dbo.Reclamos (CategoriaID);
    CREATE INDEX IX_Reclamos_EstadoID ON dbo.Reclamos (EstadoID);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.sequences WHERE name = N'SeqNumeroReclamo')
    CREATE SEQUENCE dbo.SeqNumeroReclamo AS BIGINT START WITH 1 INCREMENT BY 1;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CategoriasReclamos)
    INSERT INTO dbo.CategoriasReclamos (Nombre, Descripcion, Estado) VALUES
        (N'Servicio al Cliente', N'Reclamos sobre la atencion recibida', 1),
        (N'Facturacion', N'Cobros, facturas y pagos', 1),
        (N'Soporte Tecnico', N'Fallas y problemas tecnicos', 1),
        (N'Atencion en Sucursal', N'Reclamos sobre la atencion presencial', 1),
        (N'Otros', N'Categoria deshabilitada', 0);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.EstadosReclamos)
    INSERT INTO dbo.EstadosReclamos (Descripcion) VALUES
        (N'Pendiente'),
        (N'En Proceso'),
        (N'Resuelto'),
        (N'Rechazado');
GO
