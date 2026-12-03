-- Control de versiones de los scripts
IF OBJECT_ID(N'MigracionesEsquemas') IS NULL
    CREATE TABLE MigracionesEsquemas (
        Version     NVARCHAR(50) NOT NULL PRIMARY KEY,
        AplicadoEl  DATETIME2    NOT NULL DEFAULT SYSUTCDATETIME()
    );

CREATE TABLE Edificio (
    Id        INT IDENTITY PRIMARY KEY,
    Nombre    NVARCHAR(100) NOT NULL UNIQUE,
    Direccion NVARCHAR(200) NOT NULL
);

CREATE TABLE Unidad (
    Id           INT IDENTITY PRIMARY KEY,
    EdificioId   INT NOT NULL REFERENCES Edificio(Id),
    Numero       NVARCHAR(20) NOT NULL,
    Piso         INT NOT NULL,
    RentaMensual DECIMAL(10,2) NOT NULL CHECK (RentaMensual >= 0),
    CONSTRAINT UQ_Unidad_Edificio_Numero UNIQUE (EdificioId, Numero)
);

CREATE TABLE Inquilino (
    Id       INT IDENTITY PRIMARY KEY,
    Nombre   NVARCHAR(100) NOT NULL,
    Correo   NVARCHAR(150) NOT NULL UNIQUE,
    Telefono NVARCHAR(30) NULL
);

CREATE TABLE Contrato (
    Id          INT IDENTITY PRIMARY KEY,
    UnidadId    INT NOT NULL REFERENCES Unidad(Id),
    InquilinoId INT NOT NULL REFERENCES Inquilino(Id),
    FechaInicio DATE NOT NULL,
    FechaFin    DATE NULL,
    Vigente     BIT  NOT NULL DEFAULT 1,
    CONSTRAINT CK_Contrato_Fechas CHECK (FechaFin IS NULL OR FechaFin >= FechaInicio)
);

-- Una unidad solo puede tener un contrato vigente a la vez
CREATE UNIQUE INDEX UX_Contrato_UnidadVigente
    ON Contrato(UnidadId) WHERE Vigente = 1;

CREATE TABLE Tecnico (
    Id           INT IDENTITY PRIMARY KEY,
    Nombre       NVARCHAR(100) NOT NULL,
    Especialidad NVARCHAR(50) NULL,
    Activo       BIT NOT NULL DEFAULT 1
);

CREATE TABLE Solicitud (
    Id            INT IDENTITY PRIMARY KEY,
    UnidadId      INT NOT NULL REFERENCES Unidad(Id),
    InquilinoId   INT NOT NULL REFERENCES Inquilino(Id),
    TecnicoId     INT NULL REFERENCES Tecnico(Id),
    Titulo        NVARCHAR(150) NOT NULL,
    Descripcion   NVARCHAR(1000) NULL,
    Estado        NVARCHAR(20) NOT NULL DEFAULT 'Abierta'
        CHECK (Estado IN ('Abierta','Asignada','EnProgreso','Cerrada','Cancelada')),
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    FechaCierre   DATETIME2 NULL
);

CREATE INDEX IX_Solicitud_Estado_Fecha ON Solicitud(Estado, FechaCreacion DESC);
CREATE INDEX IX_Solicitud_Unidad ON Solicitud(UnidadId);
CREATE INDEX IX_Solicitud_Tecnico ON Solicitud(TecnicoId);

CREATE TABLE Visita (
    Id          INT IDENTITY PRIMARY KEY,
    SolicitudId INT NOT NULL REFERENCES Solicitud(Id),
    TecnicoId   INT NOT NULL REFERENCES Tecnico(Id),
    FechaVisita DATETIME2 NOT NULL,
    Notas       NVARCHAR(500) NULL,
    Costo       DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (Costo >= 0)
);

CREATE INDEX IX_Visita_Solicitud ON Visita(SolicitudId);