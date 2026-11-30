# Kinemo en Render Free

La imagen Docker compila el frontend Vue y el backend .NET 10. Ambos se sirven desde una sola dirección HTTPS: la página en `/`, la API en `/api/v1`, la documentación en `/scalar` y la comprobación de conexión a la base en `/health`.

## Configuración del servicio

- Runtime: Docker; Dockerfile: `./Dockerfile`; contexto: `.`.
- Plan: Free. Cinema usa una base PostgreSQL independiente en Neon, en Oregon.
- `ASPNETCORE_ENVIRONMENT=Production`
- `Database__Provider=PostgreSQL`
- `ConnectionStrings__DefaultConnection`: conexión PostgreSQL de Neon, guardada como variable privada de Render. Las URL PostgreSQL se conectan con TLS y verificación del certificado.
- `Jwt__Secret`: secreto aleatorio de al menos 32 bytes, guardado como variable privada.
- `Hosting__UseHttpsRedirection=false`: Render termina TLS y redirige el tráfico público a HTTPS.
- `PORT=10000`

El `Dockerfile` fija `FRONTEND_REF` a un commit del repositorio público del frontend. Para publicar cambios posteriores del frontend, actualiza esa referencia y vuelve a desplegar el backend. El frontend usa `/api/v1`, sin direcciones de localhost ni contraseñas.

## Datos

El catálogo de precio fijo utiliza los valores definidos por el proyecto: Starter, 490 y hasta 3 pantallas; Growth, 1190 y hasta 12 pantallas. Enterprise requiere cotización y no se configura como un plan gratuito. `scripts/configure-cinema-subscription.sql` registra los planes de precio fijo y asigna al cine 1 el de mayor precio si no tiene una suscripción activa. La asignación mantiene el ciclo de un mes del dominio y no crea pagos ni cargos. Suscripciones solo aparece y está autorizada para el gerente; el técnico utiliza el mismo cine con permisos operativos.

PostgreSQL tiene un contexto y migraciones propios; MySQL conserva sus migraciones y sigue siendo el proveedor local predeterminado. No se importan los datos del antiguo fake backend.

La variable opcional `Database__BootstrapSnapshot` permite trasladar una copia JSON comprimida con gzip y codificada en base64 a una base **vacía**. La importación valida las tablas contra el modelo, respeta las dependencias, conserva identificadores y ajusta las secuencias. Se ejecuta en una transacción y registra la huella de la copia para evitar duplicados en reinicios. Se niega a sobrescribir una base con registros. Retira esa variable privada tras verificar la importación. Nunca subas copias con datos ni credenciales al repositorio.

Los archivos sensoriales de la versión PostgreSQL se guardan en la base, porque el disco de Render Free es temporal. El entorno MySQL continúa usando archivos locales.

Para comprobar escrituras sin tocar los registros de la aplicación, `Database__RunSmokeCheck=true` ejecuta una verificación al arrancar dentro de un esquema temporal propio. Comprueba migraciones, altas y edición, relaciones sensoriales, fechas con zona horaria y subida/lectura/borrado de archivos. Elimina únicamente ese esquema temporal al terminar. Retira o desactiva la variable tras comprobar el resultado en los logs.

## Límites de esta instalación gratuita

El servicio web gratuito puede dormirse cuando no tiene visitas; la primera carga puede tardar mientras se reactiva. La base está sujeta a las cuotas del plan gratuito de Neon. No depende de la instancia PostgreSQL de otros proyectos en Render.

Para revisar el despliegue: `/health` debe responder `200` con `{"status":"ok"}`; `/api/v1/movies` debe responder `401` sin sesión y devolver los registros reales con un token válido. Una ruta como `/catalog/movies` debe abrir directamente la aplicación y pedir iniciar sesión. Una dirección API inexistente debe devolver `404`, sin devolver el HTML del frontend.

El formulario de películas consulta `/api/v1/movie-catalog/suggestions?term=...` para buscar título y duración en iTunes. La búsqueda requiere una sesión, guarda resultados durante cinco minutos y limita las consultas a quince por minuto. Si el proveedor no devuelve coincidencias, el registro manual sigue disponible.
