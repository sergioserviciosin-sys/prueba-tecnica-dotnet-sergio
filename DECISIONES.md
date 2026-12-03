# Decisiones tomadas

- El script `001_esquema.sql` crea la tabla `MigracionesEsquemas` solo si no existe
  Con ella, el ejecutor sabe que scripts ya se aplicaron y no los repite, asi que la base se puede
  recrear desde cero y ejecutar varias veces sin duplicar datos.
- Se utilizo SQL puro en lugar de un ORM para tener control total sobre las consultas.

- Use IA (Gemini) como apoyo para proponer el esquema de los dtos, tambien de algunas formas de como hacer mas facil o entendible la regla de negocio, la correccion de errores.

## Que haria distinto con mas tiempo
- Implementacion de secretos de GCP, estos los utilizaria al tener el flujo completo de CI/CD
- Agregaria un estandar de logs para tener una trasabilidad clara de cada solicitud y error en caso de que suceda.
- Agregaria autenticacion a cada endpoint, a lo mejor con jwt 