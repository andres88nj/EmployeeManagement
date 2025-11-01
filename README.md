# EmployeeManagement
Aplicación de ejemplo en VB.NET con arquitectura en capas (Domain, Application, Infrastructure y Presentation) que gestiona empleados usando Entity Framework6 y, opcionalmente, procedimientos almacenados en SQL Server.

## Proyectos
- EmployeeManagement.Domain: Entidades de dominio y contratos (`IEmployeeRepository`).
- EmployeeManagement.Application: Casos de uso (Commands/Queries) con MediatR.
- EmployeeManagement.Infrastructure: Acceso a datos (EF6) y repositorio (`EmployeeRepository`). Incluye inicialización de procedimientos almacenados.
- EmployeeManagement.Presentation: Aplicación Windows Forms (UI), configuración y arranque.

## Requisitos
- Visual Studio2022.
- .NET Framework4.7.2 (para el proyecto Presentation).
- SQL Server (local o remoto). Ajusta la cadena de conexión si no usas `localhost,1433`.
- Docker Desktop (opcional, para levantar SQL Server en contenedor).

## Configuración
1. Cadena de conexión: `EmployeeManagement.Presentation/App.config`
 - Clave: `EmployeeDbConnection`
 - Cambia servidor, base de datos y credenciales según tu entorno.
2. Alternar EF vs Procedimientos almacenados (SPs): `EmployeeManagement.Presentation/App.config`
 - En `<appSettings>` establece `UseStoredProcedures`.
 - Valor por defecto: `false` (EF por defecto).
 - Pon `true` para usar SPs.

## Base de datos con Docker (SQL Server)
Puedes crear un SQL Server en Docker y usar la cadena `Server=localhost,1433;Database=EmployeeDb;User Id=sa;Password=AdminPassw0rd;` tal como está en `App.config`.

- Hay un archivo `docker-compose.yml` en la raíz del repo. Ejecuta:
```
docker compose up -d
```
- Para detener:
```
docker compose down
```

Verificación
- Conéctate con Azure Data Studio o `sqlcmd` a `localhost,1433` con usuario `sa` y la contraseña configurada.
- La base `EmployeeDb` se creará al iniciar la app por EF/Seeder si no existe.

## Cómo funciona el alternador EF/SP
- Repositorio: `EmployeeManagement.Infrastructure/Repositories/EmployeeRepository.vb`.
- Lee `UseStoredProcedures` y, según el valor, usa:
- EF (por defecto): DbSet, LINQ y `SaveChanges()`.
- SPs: ejecuta `usp_Employee_*` (Create/GetAll/GetById/Search/Update/Delete).
- Inicialización de SPs: `EmployeeManagement.Infrastructure/Data/StoredProcedureInitializer.vb`.
- Crea o actualiza los procedimientos al iniciar el `EmployeeDbContext`.

## Ejecutar
1. Abre la solución en Visual Studio.
2. Establece `EmployeeManagement.Presentation` como proyecto de inicio (si no lo está).
3. Verifica la cadena de conexión en `App.config`.
4. (Opcional) Levanta SQL Server con Docker (ver sección anterior).
5. Ejecuta (F5).

## Búsqueda
- EF (por defecto): filtra por `FullName.Contains(query)` y, si `query` es numérico, también por `Id`.
- SP: usa `TRY_CONVERT` para evitar errores al convertir el parámetro `@Query` a `INT` y permite buscar por nombre o Id.

## Solución de problemas
- “An error occurred while reading from the store provider’s data reader”: generalmente es una excepción SQL interna. Si usas SPs, asegúrate de tener SQL Server2012+ (para `TRY_CONVERT`) y que la conexión es válida.
- Actualización/Eliminación marca “no completado” pese a aplicar cambios: si usas SPs, asegúrate de tener la versión de procedimientos que devuelve filas afectadas correctamente (o usa EF por defecto).

## Estructura de carpetas relevante
- `EmployeeManagement.Presentation/App.config`: conexión y bandera `UseStoredProcedures`.
- `EmployeeManagement.Infrastructure/Data/EmployeeDbContext.vb`: configuración del contexto e inicialización de SPs.
- `EmployeeManagement.Infrastructure/Repositories/EmployeeRepository.vb`: implementación del repositorio con alternador EF/SP.
- `EmployeeManagement.Infrastructure/Data/StoredProcedureInitializer.vb`: definición/actualización de SPs.

## Notas
- EF6 se usa con `DbContext` tradicional y `App.config`.
- Puedes deshabilitar la creación de SPs si decides usar EF permanentemente (el repositorio ya funciona con EF por defecto).