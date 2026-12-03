# Prueba tecnica .NET - API de edificios en renta
## Stack
- C# y .NET 10
- SQL Server 2022
- Dapper con SQL escrito a mano


## Como ejecutar
Se necesita Docker

```
docker compose up --build -d
```

Esto levanta SQL Server y la API. Al arrancar, la API crea la BD `Edificios`, aplicara los scripts de la carpeta `db/` y cargara los datos de prueba

- Swagger: http://localhost:8080/swagger
- Para ver los logs: `docker compose logs -f api`

## Base de datos
Los scripts estan en `db/` y se aplican en orden

- `001_esquema.sql`: tablas, llaves, restricciones e indices
- `002_seed.sql`: datos de prueba
- `003_reportes.sql`: vista `VW_ResumenEdificio`

## Endpoints

| Metodo | Ruta | Descripcion |
|--------|------|-------------|
| GET | /api/edificios/{id}/unidades | Unidades de un edificio con su inquilino vigente |
| GET | /api/edificios/resumen | Resumen por edificio (ocupacion, solicitudes, costo de visitas) |
| GET | /api/inquilinos/{id}/historial | Contratos y solicitudes de un inquilino |
| GET | /api/solicitudes | Listado paginado con filtros |
| GET | /api/solicitudes/{id} | Detalle de una solicitud |
| POST | /api/solicitudes | Crear una solicitud |
| GET | /api/solicitudes/{id}/visitas | Visitas de una solicitud |
| POST | /api/solicitudes/{id}/visitas | Registrar una visita |
| PATCH | /api/solicitudes/{id}/estado | Cambiar el estado (con asignacion de tecnico) |
| GET | /api/tecnicos/carga | Carga de trabajo de los tecnicos |

Filtros de `GET /api/solicitudes`: `estado`, `edificioId`, `tecnicoId`, `inquilinoId`, `desde`, `hasta`, `pagina`, `tamanoPagina` 

## Como probar
Ejemplos con los datos de prueba:

1. Crear una solicitud: `POST /api/solicitudes`
```json
{ "unidadId": 22, "inquilinoId": 15, "titulo": "Fuga de agua", "descripcion": "Gotea el lavabo" }
```
2. Asignarla: `PATCH /api/solicitudes/{id}/estado`
```json
{ "estado": "Asignada", "tecnicoId": 1 }
```
3. Pasarla a `EnProgreso`, registrar una visita con `POST /api/solicitudes/{id}/visitas` y `{ "costo": 300 }`, y cerrarla con `{ "estado": "Cerrada" }`

## Errores
- 400 parametros invalidos
- 404 recurso no encontrado
- 422 regla de negocio incumplida
- 500 error interno

## Supuestos
- Un contrato esta vigente cuando `Vigente = 1`