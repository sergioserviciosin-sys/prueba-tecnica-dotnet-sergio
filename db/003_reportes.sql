CREATE VIEW VW_ResumenEdificio
AS
SELECT e.Id     AS EdificioId,
       e.Nombre AS Edificio,

       (SELECT COUNT(*)
        FROM Unidad u
        WHERE u.EdificioId = e.Id) AS TotalUnidades,

       (SELECT COUNT(*)
        FROM Contrato c
        JOIN Unidad u ON u.Id = c.UnidadId
        WHERE u.EdificioId = e.Id
          AND c.Vigente = 1) AS UnidadesOcupadas,

       (SELECT COUNT(*)
        FROM Solicitud s
        JOIN Unidad u ON u.Id = s.UnidadId
        WHERE u.EdificioId = e.Id) AS TotalSolicitudes,

       (SELECT COUNT(*)
        FROM Solicitud s
        JOIN Unidad u ON u.Id = s.UnidadId
        WHERE u.EdificioId = e.Id
          AND s.Estado IN ('Abierta', 'Asignada', 'EnProgreso')) AS SolicitudesActivas,

       (SELECT ISNULL(SUM(v.Costo), 0)
        FROM Visita v
        JOIN Solicitud s ON s.Id = v.SolicitudId
        JOIN Unidad u ON u.Id = s.UnidadId
        WHERE u.EdificioId = e.Id) AS CostoTotalVisitas
FROM Edificio e;