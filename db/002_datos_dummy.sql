-- Si ya hay datos, no vuelve a insertar nada
IF EXISTS (SELECT 1 FROM Edificio) RETURN;

DECLARE @hoy DATETIME2 = SYSUTCDATETIME();

INSERT INTO Edificio (Nombre, Direccion) VALUES
 (N'Torre Reforma', N'Av. Reforma 120'),
 (N'Residencial Los Pinos', N'Calle Pinos 45'),
 (N'Edificio Centro', N'Calle Juárez 300');

INSERT INTO Tecnico (Nombre, Especialidad, Activo) VALUES
 (N'Luis Pérez', N'Plomería', 1),
 (N'Marta Ruiz', N'Electricidad', 1),
 (N'Jorge Soto', N'Cerrajería', 1),
 (N'Ana Torres', N'Pintura', 1),
 (N'Raúl Medina', N'Plomería', 0);

-- 30 unidades: 10 por edificio, 2 por piso
;WITH n AS (
    SELECT TOP (10) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS i FROM sys.all_objects
)
INSERT INTO Unidad (EdificioId, Numero, Piso, RentaMensual)
SELECT e.Id,
       CONCAT(N'', ((n.i - 1) / 2 + 1) * 100 + ((n.i - 1) % 2) + 1),
       (n.i - 1) / 2 + 1,
       8000 + n.i * 500
FROM Edificio e CROSS JOIN n;

-- 20 inquilinos
;WITH n AS (
    SELECT TOP (20) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS i FROM sys.all_objects
)
INSERT INTO Inquilino (Nombre, Correo, Telefono)
SELECT CONCAT(N'Inquilino ', i),
       CONCAT(N'inquilino', i, N'@correo.com'),
       CONCAT(N'6671', RIGHT(CONCAT(N'000000', i), 6))
FROM n;

-- Contratos vigentes: 2 de cada 3 unidades, repartidos en los tres edificios
;WITH u AS (
    SELECT Id,
           ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Unidad
),
uv AS (
    SELECT Id,
           ROW_NUMBER() OVER (ORDER BY Id) AS rnv
    FROM u
    WHERE rn % 3 <> 0
),
q AS (
    SELECT Id,
           ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Inquilino
)
INSERT INTO Contrato (UnidadId, InquilinoId, FechaInicio, FechaFin, Vigente)
SELECT uv.Id,
       q.Id,
       DATEADD(MONTH, -(q.rn % 12 + 1), CAST(@hoy AS DATE)),
       NULL,
       1
FROM uv
JOIN q ON q.rn = uv.rnv;

-- Contratos terminados en la otra tercera parte de las unidades
;WITH u AS (
    SELECT Id,
           ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Unidad
),
ut AS (
    SELECT Id,
           ROW_NUMBER() OVER (ORDER BY Id) AS rnt
    FROM u
    WHERE rn % 3 = 0
),
q AS (
    SELECT Id,
           ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Inquilino
)
INSERT INTO Contrato (UnidadId, InquilinoId, FechaInicio, FechaFin, Vigente)
SELECT ut.Id,
       q.Id,
       DATEADD(MONTH, -18, CAST(@hoy AS DATE)),
       DATEADD(MONTH, -6, CAST(@hoy AS DATE)),
       0
FROM ut
JOIN q ON q.rn = ut.rnt;

-- 100 solicitudes de los últimos 6 meses
;WITH n AS (
    SELECT TOP (100) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS i FROM sys.all_objects
),
vig AS (
    SELECT UnidadId, InquilinoId, ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Contrato WHERE Vigente = 1
),
tec AS (
    SELECT Id, ROW_NUMBER() OVER (ORDER BY Id) AS rn FROM Tecnico WHERE Activo = 1
)
INSERT INTO Solicitud (UnidadId, InquilinoId, TecnicoId, Titulo, Descripcion, Estado, FechaCreacion, FechaCierre)
SELECT v.UnidadId, v.InquilinoId,
       CASE WHEN n.i % 5 IN (1, 2, 3) THEN t.Id END,
       CONCAT(N'Solicitud de mantenimiento ', n.i),
       N'Descripción de prueba',
       CHOOSE(n.i % 5 + 1, N'Abierta', N'Asignada', N'EnProgreso', N'Cerrada', N'Cancelada'),
       DATEADD(HOUR, -(n.i * 43), @hoy),
       CASE WHEN n.i % 5 = 3 THEN DATEADD(HOUR, 48, DATEADD(HOUR, -(n.i * 43), @hoy)) END
FROM n
JOIN vig v ON v.rn = (n.i - 1) % 20 + 1
LEFT JOIN tec t ON t.rn = (n.i - 1) % 4 + 1;

-- Visitas
INSERT INTO Visita (SolicitudId, TecnicoId, FechaVisita, Notas, Costo)
SELECT Id, TecnicoId, DATEADD(HOUR, 24, FechaCreacion), N'Revisión inicial', 150 + (Id % 5) * 100
FROM Solicitud WHERE Estado IN (N'EnProgreso', N'Cerrada');

-- Visitas cerradas
INSERT INTO Visita (SolicitudId, TecnicoId, FechaVisita, Notas, Costo)
SELECT Id, TecnicoId, DATEADD(HOUR, 36, FechaCreacion), N'Trabajo terminado', 300
FROM Solicitud WHERE Estado = N'Cerrada';