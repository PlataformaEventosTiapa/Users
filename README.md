# Users Microservice

Servicio REST para la gestión de usuarios: perfiles, preferencias, direcciones y historial de actividad.

Stack principal
- .NET 8
- MediatR (CQRS)
- PostgreSQL
- (Opcional) RabbitMQ para eventos

Requisitos previos
- .NET 8 SDK
- PostgreSQL (puerto según tu configuración)
- Keycloak (realm/client configurado) para autenticación JWT

Variables de entorno / appsettings
- `ConnectionStrings:UsersDatabase` — cadena de conexión a Postgres
- `Keycloak__Authority`, `Keycloak__ClientId` — no versionar secretos

Ejecución local
1. Restaurar y compilar:
```powershell
dotnet restore
dotnet build
```
2. Aplicar migraciones (si existen):
```powershell
dotnet ef database update --project Users.Infrastructure --startup-project Users.API
```
3. Ejecutar la API:
```powershell
cd Users.API
dotnet run
```

Tests
- Ejecutar tests unitarios e integración:
```powershell
dotnet test ./Users.Tests/Users.Tests.Unit/ --logger "trx"
```
- Cobertura (coverlet):
```powershell
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
```

Endpoints clave
- `GET /api/users` (Admin)
- `GET /api/users/{id}`
- `GET /api/users/me`
- `PUT /api/users/{id}`
- `POST /api/users/{id}/addresses`
- `GET /api/users/{id}/addresses`
- `GET /api/users/{id}/history`

Docker (opcional)
- Construir imagen:
```powershell
docker build -t users-api:latest -f Users.API/Dockerfile .
```
- Usar `docker-compose` central para orquestar con DB y Keycloak.

Notas para evaluación
- No mantener secretos en el repositorio.
- Incluir migraciones y/o scripts de seed (usuario admin) para facilitar la evaluación.
- Añadir Swagger para facilitar pruebas manuales.

CI/CD
- Añadir workflow que ejecute `dotnet build`, `dotnet test` y publique coverage.
