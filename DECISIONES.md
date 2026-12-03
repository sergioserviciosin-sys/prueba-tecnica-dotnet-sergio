# Decisiones tomadas

## Control de versiones de la base de datos
- El script `001_esquema.sql` crea la tabla `MigracionesEsquemas` solo si no existe
  Con ella, el ejecutor sabe que scripts ya se aplicaron y no los repite, asi que la base se puede
  recrear desde cero y ejecutar varias veces sin duplicar datos.
- Se utilizo SQL puro en lugar de un ORM para tener control total sobre las consultas.