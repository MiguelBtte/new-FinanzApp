# FinanzApp

Plataforma web de finanzas personales: registra ingresos y gastos, define presupuestos por categoría y consulta tu saldo, gráficos y reportes.

Proyecto final de Programación Web (IF2003), grupo 603.

**Integrantes:** Miguel Angel Holguin · Angie Juliana Vargas · Ana Sofía Henao Agudelo

**Dirección pública:** `https://finanzapp-angcexfjcqfheebr.brazilsouth-01.azurewebsites.net/Users`

**Documento de definición:** [docs/definicion.md](docs/definicion.md)

![Dashboard de FinanzApp](docs/captura-dashboard.png)
<img width="1459" height="769" alt="image" src="https://github.com/user-attachments/assets/ce580b39-6d3a-4cb4-b18a-db22e1963923" />


**Tecnologías:** ASP.NET Core MVC 11 · Razor · Entity Framework Core 11 · PostgreSQL 16 · ASP.NET Core Identity · Bootstrap 5 · Chart.js

## Usuarios de ejemplo

| Rol | Correo | Contraseña |
| --- | --- | --- |
| Admin | COMPLETAR en .env | COMPLETAR en .env |
| User | anabanana@bananos.ru | ana123456! |

En local, el administrador se crea con los User Secrets `Admin:Email` y `Admin:Password` (paso 4). Los usuarios con rol `User` se crean desde la pantalla **Registrarse**.

## Funcionalidades

| Funcionalidad | Requerimientos |
| --- | --- |
| Registro, inicio y cierre de sesión (ASP.NET Core Identity) | RF-01, RF-02, RF-21, RNF-02 |
| Roles `User` y `Admin` aplicados en el servidor | RF-03, RN-12 |
| Registrar, editar y eliminar ingresos y gastos | RF-04, RF-05, RF-08, RF-09 |
| Historial con filtros por fecha, tipo y categoría | RF-06, RF-07 |
| Registro rápido y eliminación sin recargar, usando la API con `fetch` | RF-04, RF-09 |
| Dashboard con saldo, ingresos, gastos, gráfico y presupuestos | RF-10, RF-14 |
| Categorías generales y personales (activar, desactivar, eliminar) | RF-11, RN-09 |
| Presupuestos por categoría y periodo con alertas al 80 % y al pasarse | RF-12, RF-13, RN-08 |
| Reportes por periodo con gráfico mensual y tabla por categoría | RF-14, RF-15 |
| Gestión de usuarios: listar, crear, editar, activar/desactivar | RF-16 a RF-19, RN-10, RN-11 |
| Cada usuario solo ve sus propios datos | RF-20, RN-02 |

## Cómo ejecutar en local

### Requisitos

- **.NET SDK 11.0.100** (fijado en `global.json`). Verificar con `dotnet --version`.
- **Docker Desktop** (para PostgreSQL 16).
- Herramienta de EF Core: `dotnet tool install --global dotnet-ef`

### Pasos

1. **Contraseña de la base de datos local.** Copiar el archivo de ejemplo y poner una contraseña:

   ```bash
   cp .env.example .env
   # editar .env: POSTGRES_PASSWORD=tu_password
   ```

2. **Levantar PostgreSQL** (queda en el puerto `5433`):

   ```bash
   docker compose up -d
   ```

3. **Cadena de conexión** en User Secrets (se guarda fuera del repositorio), usando la misma contraseña del `.env`:

   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5433;Database=finanzapp;Username=finanzapp_user;Password=tu_password"
   ```

4. **Administrador inicial** (necesario para ver la pantalla "Usuarios"):

   ```bash
   dotnet user-secrets set "Admin:Email" "admin@finanzapp.local"
   dotnet user-secrets set "Admin:Password" "UnaClaveSegura123"
   ```

5. **Restaurar, crear la base de datos y ejecutar:**

   ```bash
   dotnet restore
   dotnet ef database update
   dotnet run
   ```

   Abrir `http://localhost:5100`. Al iniciar, la aplicación también aplica las migraciones pendientes y crea los roles, el administrador y las categorías generales.

### Configuración

Los nombres de toda la configuración están en [`appsettings.example.json`](appsettings.example.json) (sin valores). Los valores privados nunca van en el repositorio:

| Variable | Local | Producción (Azure) |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | User Secrets | Configuración de la aplicación: `ConnectionStrings__DefaultConnection` |
| `Admin:Email`, `Admin:Password` | User Secrets | Configuración de la aplicación: `Admin__Email`, `Admin__Password` |
| `POSTGRES_PASSWORD` | `.env` (ignorado por Git) | No aplica |

Más detalle en la sección 15 de [docs/definicion.md](docs/definicion.md).

## API

Documentación OpenAPI: `GET /openapi/v1.json`.

La API usa la misma sesión (cookie) de la página. Las operaciones que modifican datos exigen el token antifalsificación en el encabezado `RequestVerificationToken`. Sin sesión responde `401`.

| Método | Ruta | Para qué sirve |
| --- | --- | --- |
| GET | `/api/categories?type=Expense` | Categorías activas del usuario (generales y propias). |
| GET | `/api/transactions` | Lista tus movimientos. |
| GET | `/api/transactions/{id}` | Un movimiento propio. |
| POST | `/api/transactions` | Crea un movimiento. |
| PUT | `/api/transactions/{id}` | Actualiza un movimiento propio. |
| DELETE | `/api/transactions/{id}` | Elimina un movimiento propio. |

Ejemplo de cuerpo para POST y PUT:

```json
{ "type": "Expense", "amount": 45000, "categoryId": 4, "date": "2026-11-27", "description": "Almuerzo" }
```

El frontend la consume en la página **Movimientos** (`wwwroot/js/transactions-api.js`).

## Estructura

```
README.md                 este archivo
appsettings.example.json  nombres de la configuración, sin valores privados
docs/definicion.md        documento de definición (versión final, 16 secciones)
docs/mockup/              una imagen por pantalla
docs/presentacion/        diapositivas de la sustentación
docs/PRUEBAS-MANUALES.md  lista de pruebas manuales
Controllers/              controladores MVC
  Api/                    controladores de la API REST (JSON)
Models/                   entidades de la base de datos
ViewModels/               modelos de vista con validaciones
Services/                 lógica de negocio (dashboard, reportes, presupuestos)
Data/                     DbContext e inicialización de datos
Migrations/               migraciones de EF Core
Views/                    vistas Razor, layout y vistas parciales
wwwroot/                  CSS, JavaScript y librerías
```

## Comandos útiles

```bash
docker compose ps                       # estado de la base de datos
docker compose down                     # detener (conserva los datos)
dotnet ef migrations add NombreCambio   # nueva migración tras cambiar un modelo
dotnet ef database update               # aplicar migraciones
```

## Seguridad

- Contraseñas guardadas con hash (Identity). Mínimo 8 caracteres y un número.
- Bloqueo temporal tras varios intentos fallidos de inicio de sesión.
- Formularios y API protegidos con token antifalsificación.
- Rutas protegidas por rol en el servidor (`[Authorize]`, `[Authorize(Roles = "Admin")]`).
- Todas las consultas filtran por el usuario que inició sesión.
- Usuarios desactivados no pueden entrar; su sesión abierta se cierra en menos de 1 minuto.
- Sin cadenas de conexión ni claves en el repositorio: `.env` y User Secrets quedan fuera de Git.
- Usa la misma cookie de inicio de página. Sin sesión responde error 401 en vez de redirigir al login.
- POST, PUT y DELETE exigen el token antifalsificación en el `RequestVerificationToken`

## Declaración de uso de IA

Ver la sección "Declaración de uso de inteligencia artificial" en [docs/definicion.md](docs/definicion.md).
