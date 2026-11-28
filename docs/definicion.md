# FinanzApp — Plataforma Web de Finanzas Personales

**Versión final** · Programación Web (IF2003), grupo 603

**Integrantes**

- Miguel Angel Holguin
- Angie Juliana Vargas
- Ana Sofía Henao Agudelo

**Dirección pública:** ⚠️ COMPLETAR (URL de Azure App Service)
**Repositorio:** ⚠️ COMPLETAR (URL de GitHub)

---

## 1. Descripción general

FinanzApp es una aplicación web para que una persona organice y controle sus ingresos, gastos y presupuestos desde un mismo lugar. Con esto evita mezclar saldos y errores al decidir con cuánto dinero cuenta realmente.

Cada usuario registra sus movimientos, los clasifica con categorías y consulta un resumen de sus finanzas. En el panel principal (dashboard) ve cuánto dinero recibió, cuánto gastó y cuál es su saldo, con gráficos que muestran en qué categorías se va el dinero y cómo evoluciona mes a mes.

La plataforma tiene dos roles: **usuario** y **administrador**. El usuario administra solo su propia información financiera; el administrador gestiona las cuentas de la plataforma. El acceso a las funciones privadas se hace con correo electrónico y contraseña.

---

## 2. Problema

Muchas personas llevan sus finanzas de manera informal: apuntes en papel, hojas de cálculo, el historial del banco o simplemente la memoria. Así es difícil saber con precisión cuánto dinero entra, cuánto se gasta, cuánto queda, en qué categorías se concentra el gasto y si lo que queda alcanza para el resto del periodo.

---

## 3. Objetivos

### Objetivo general

Desarrollar una plataforma web que permita a los usuarios registrar, organizar y consultar sus ingresos y gastos personales, establecer presupuestos y visualizar su información financiera de manera organizada.

### Objetivos específicos

- Permitir que cada usuario registre ingresos y gastos con valor, fecha, categoría y descripción.
- Permitir consultar y filtrar el historial de movimientos.
- Calcular y mostrar el saldo a partir de los ingresos y gastos registrados.
- Permitir establecer presupuestos por categoría y periodo, con alertas al acercarse o superar el límite.
- Mostrar con gráficos y reportes la distribución de gastos e ingresos en un periodo.
- Permitir al administrador gestionar las cuentas de usuario.
- Garantizar que cada usuario solo pueda consultar y modificar su propia información.

---

## 4. Stakeholders, actores y roles

### Stakeholders

| Stakeholder | Interés en el proyecto |
| --- | --- |
| Usuarios | Organizar y consultar sus finanzas personales. |
| Administrador | Gestionar los usuarios y mantener el funcionamiento general de la plataforma. |
| Equipo de desarrollo | Diseñar, desarrollar, probar, publicar y mantener la plataforma. |
| Docente / evaluador | Revisar el cumplimiento de los requisitos académicos y técnicos, y dar sugerencias. |

### Actores y roles

En el código los roles se llaman `User` y `Admin` (ASP.NET Core Identity).

#### Usuario (`User`)

Puede: crear su cuenta, iniciar y cerrar sesión, registrar ingresos y gastos, editarlos y eliminarlos, consultar y filtrar su historial, crear y activar/desactivar categorías personales, crear y eliminar presupuestos, ver su dashboard y consultar reportes por periodo.

#### Administrador (`Admin`)

Puede: iniciar y cerrar sesión, consultar los usuarios registrados (con su rol, estado y fecha de registro), crear usuarios, editar su nombre, correo y rol, y activar o desactivar cuentas. También tiene acceso a las funciones de usuario con su propia cuenta.

### Login

Usuarios y administradores entran con correo y contraseña. El sistema identifica el rol de la cuenta y muestra solo las opciones que le corresponden. Los permisos se validan en el servidor: un usuario sin el rol `Admin` que escribe la dirección `/Users` recibe la página de acceso denegado.

---

## 5. Alcance

### Incluye (versión entregada)

- Registro, inicio y cierre de sesión con ASP.NET Core Identity.
- Dos roles con permisos distintos (`User` y `Admin`).
- Registro, consulta, filtrado, edición y eliminación de ingresos y gastos.
- Categorías generales (creadas por el sistema) y personales (creadas por cada usuario).
- Presupuestos por categoría y periodo, con aviso al 80 % y alerta al superarlo.
- Dashboard con saldo, totales, gráfico de gastos por categoría, presupuestos activos y movimientos recientes.
- Reportes por periodo con gráfico mensual y tabla por categoría.
- Gestión de usuarios por parte del administrador.
- API REST propia documentada con OpenAPI y consumida desde la página de Movimientos con `fetch`.
- Base de datos PostgreSQL con Entity Framework Core y migraciones.
- Publicación en Azure App Service con base de datos en la nube.

### Recortado respecto a la primera definición

| Elemento | Decisión | Razón |
| --- | --- | --- |
| Eliminar usuarios (administrador) | Reemplazado por desactivar | La regla RN-11 exige conservar los datos e historial; borrar la cuenta rompería esa regla. Desactivar impide el acceso y conserva la información. |
| Consultar "información general del sistema" (administrador) | Reducido a la lista de usuarios con rol, estado y fecha de registro | No se definió qué métricas mostrar; se priorizaron los requerimientos de prioridad alta. |
| Editar presupuestos | No se implementó; se elimina y se crea de nuevo | No era un requerimiento; RF-12 y RF-13 solo piden crear y ver el progreso. |

> En la primera versión del documento la sección de alcance tenía una lista de "pendientes" que contradecía la lista de lo incluido. En esta versión se corrigió para describir lo que realmente existe.

### No incluye

- Conexión directa con cuentas bancarias, transferencias o pagos en línea.
- Manejo de tarjetas, préstamos, inversiones o criptomonedas.
- Declaración de impuestos o asesoría financiera profesional.
- Aplicación móvil nativa (la web es adaptable a celulares).
- Envío de dinero entre usuarios.
- Múltiples monedas: todos los valores están en pesos colombianos (COP).

---

## 6. Funcionalidades

### Usuario

1. Crear una cuenta.
2. Iniciar sesión.
3. Cerrar sesión.
4. Registrar ingresos.
5. Registrar gastos.
6. Seleccionar una categoría para cada movimiento (solo se muestran las del tipo elegido).
7. Agregar una descripción a cada movimiento.
8. Indicar la fecha y el valor del movimiento.
9. Consultar y filtrar sus movimientos por fecha, tipo y categoría.
10. Editar sus movimientos.
11. Eliminar sus movimientos.
12. Registrar y eliminar movimientos rápidamente desde la lista, sin recargar la página (usa la API).
13. Crear, activar, desactivar y eliminar categorías personales.
14. Consultar su saldo.
15. Crear y eliminar presupuestos.
16. Consultar el estado de sus presupuestos.
17. Consultar gráficos de ingresos y gastos.
18. Consultar reportes por periodo y categoría.

### Administrador

1. Iniciar sesión.
2. Cerrar sesión.
3. Consultar los usuarios registrados.
4. Crear usuarios y asignarles rol.
5. Editar nombre, correo y rol de los usuarios.
6. Activar y desactivar usuarios (no puede desactivarse a sí mismo).

---

## 7. Requerimientos funcionales

Estado: **Implementado**, **Modificado** (existe con cambios respecto a lo definido) o **Recortado** (no se construyó).

| ID | Requerimiento | Rol | Prioridad | Estado | Razón / cómo quedó |
| --- | --- | --- | --- | --- | --- |
| RF-01 | Registrarse con nombre, correo y contraseña. | Usuario | Alta | Implementado | `AccountController.Register`. El registro público asigna el rol `User`. |
| RF-02 | Iniciar sesión con correo y contraseña. | Todos | Alta | Implementado | `AccountController.Login`, con bloqueo temporal tras varios intentos fallidos. |
| RF-03 | Identificar el rol después de iniciar sesión. | Todos | Alta | Implementado | El menú muestra "Usuarios" solo al rol `Admin`; el servidor valida con `[Authorize(Roles = "Admin")]`. |
| RF-04 | Registrar un ingreso con monto, fecha, categoría y descripción. | Usuario | Alta | Implementado | Formulario de movimientos y `POST /api/transactions`. |
| RF-05 | Registrar un gasto con monto, fecha, categoría y descripción. | Usuario | Alta | Implementado | Igual que RF-04. |
| RF-06 | Consultar los movimientos registrados. | Usuario | Alta | Implementado | Pantalla Movimientos y `GET /api/transactions`. |
| RF-07 | Filtrar movimientos por fecha, tipo y categoría. | Usuario | Media | Implementado | Filtros en la URL; los totales se recalculan con el filtro. |
| RF-08 | Editar movimientos propios. | Usuario | Alta | Implementado | Formulario de edición y `PUT /api/transactions/{id}`. |
| RF-09 | Eliminar movimientos propios. | Usuario | Alta | Implementado | Desde la lista con `fetch` a `DELETE /api/transactions/{id}`. |
| RF-10 | Calcular en tiempo real el saldo disponible. | Usuario | Alta | Modificado | El saldo se calcula en la base de datos cada vez que se carga el dashboard o la lista, no se actualiza "en vivo" sin recargar (salvo al eliminar desde la lista, donde se recalcula en el navegador). |
| RF-11 | Crear categorías. | Usuario | Media | Implementado | Además se pueden activar/desactivar y eliminar si no tienen movimientos (RN-09). |
| RF-12 | Crear un presupuesto por categoría y periodo. | Usuario | Alta | Implementado | Pantalla Presupuestos. |
| RF-13 | Mostrar el progreso del presupuesto. | Usuario | Alta | Implementado | Barra de progreso con aviso al 80 % y alerta al superar el límite (RN-08). |
| RF-14 | Gráficos interactivos de ingresos y gastos. | Usuario | Media | Implementado | Chart.js: dona de gastos por categoría (dashboard) y barras mensuales (reportes). |
| RF-15 | Reportes financieros por periodo. | Usuario | Media | Implementado | Rango de fechas, gráfico por mes y tabla por categoría. |
| RF-16 | Consultar usuarios registrados. | Administrador | Alta | Implementado | `/Users`. |
| RF-17 | Crear usuarios. | Administrador | Alta | Implementado | `/Users/Create`, con selección de rol. |
| RF-18 | Editar información de usuarios. | Administrador | Media | Implementado | `/Users/Edit/{id}`: nombre, correo y rol. |
| RF-19 | Desactivar usuarios. | Administrador | Alta | Implementado | Un usuario desactivado no puede entrar y su sesión abierta se cierra en menos de 1 minuto. |
| RF-20 | Impedir consultar movimientos de otro usuario. | Usuario | Alta | Implementado | Todas las consultas filtran por el usuario de la sesión; un id ajeno responde 404. |
| RF-21 | Cerrar sesión. | Todos | Alta | Implementado | `AccountController.Logout` (POST con token antifalsificación). |

Todos los requerimientos de prioridad alta están implementados; RF-10 cambió solo en el significado de "tiempo real".

---

## 8. Requerimientos no funcionales

| ID | Categoría | Requerimiento | Estado | Razón / cómo quedó |
| --- | --- | --- | --- | --- |
| RNF-01 | Rendimiento | Vistas principales en menos de 3 s. | Implementado | Consultas con `AsNoTracking`, índices por usuario y fecha. Verificado en pruebas manuales, sin medición formal. |
| RNF-02 | Seguridad | Contraseñas con hash seguro. | Implementado | ASP.NET Core Identity guarda solo el hash (PBKDF2). Mínimo 8 caracteres y un número. |
| RNF-03 | Usabilidad | Diseño adaptable desde 360 px. | Implementado | Bootstrap 5 y tablas con desplazamiento horizontal. |
| RNF-04 | Compatibilidad | Chrome, Firefox, Edge y Safari. | Implementado | Solo se usan HTML, CSS y JavaScript estándar. ⚠️ COMPLETAR: navegadores en los que el equipo probó. |
| RNF-05 | Usabilidad | Uso en computadores y dispositivos desde 360 px. | Implementado | Igual que RNF-03. |
| RNF-06 | Compatibilidad | Versiones vigentes de Chrome, Edge, Brave, Safari y Firefox. | Implementado | Igual que RNF-04. |
| RNF-07 | Disponibilidad | Mensaje comprensible si falla la base de datos. | Modificado | En producción cualquier error no controlado muestra la página de error general (`/Home/Error`), no un mensaje específico de base de datos. En la API, `fetch` muestra un mensaje si el servidor responde con error o no hay conexión. |
| RNF-08 | Mantenibilidad | Separar interfaz, lógica y datos. | Implementado | MVC + servicios (`Services/`) + `Data/` (ver sección 14). |
| RNF-09 | Integridad | Tipo de dato monetario sin pérdida de precisión. | Implementado | `decimal` en C# y `numeric(18,2)` en PostgreSQL. |
| RNF-10 | Usabilidad | Validar campos obligatorios antes de guardar. | Implementado | Validación en el navegador (jQuery Validation) y en el servidor (DataAnnotations + `ModelState`). |

---

## 9. Reglas de negocio

| ID | Regla | Dónde se aplica |
| --- | --- | --- |
| RN-01 | Cada cuenta es única por correo. | Identity con `RequireUniqueEmail = true`. |
| RN-02 | Un usuario solo ve, modifica o elimina su propia información. | Filtro `UserId` en todas las consultas de controladores, servicios y API. |
| RN-03 | Todo ingreso o gasto tiene valor mayor a cero. | `[Range(0.01, ...)]` en el formulario y en la API. |
| RN-04 | Todo movimiento tiene fecha válida y categoría. | Validación del formulario y de la API; la categoría debe estar activa, ser del mismo tipo y ser general o propia. |
| RN-05 | Saldo = ingresos − gastos en un rango de tiempo. | `DashboardService`. |
| RN-06 | Todo presupuesto tiene categoría y periodo. | `BudgetFormViewModel` y `BudgetsController`. |
| RN-07 | El límite del presupuesto es mayor a cero. | Validación del formulario de presupuestos. |
| RN-08 | Alerta cuando el gasto supera el presupuesto. | `BudgetService` y vista parcial `_BudgetProgress`. |
| RN-09 | No se eliminan categorías con movimientos. | `CategoriesController.Delete` y `DeleteBehavior.Restrict` en la base de datos. |
| RN-10 | Usuarios desactivados no pueden entrar. | `AccountController.Login` y validación del sello de seguridad cada minuto. |
| RN-11 | Al desactivar un usuario se conservan sus datos. | No existe borrado de usuarios; las relaciones usan `Restrict`. |
| RN-12 | Funciones de administración solo para `Admin`. | `[Authorize(Roles = "Admin")]` en `UsersController`. |

---

## 10. Modelo de datos

La plataforma usa **PostgreSQL** a través de **Entity Framework Core**. Los nombres de tablas y columnas están en inglés, como en el código.

### Entidades (tal como quedaron)

| Entidad (tabla) | Atributos principales |
| --- | --- |
| Usuario (`AspNetUsers`, clase `ApplicationUser`) | Id, FullName, Email, PasswordHash, IsActive, CreatedAt (más los campos propios de Identity) |
| Rol (`AspNetRoles`) | Id, Name (`User`, `Admin`) |
| Usuario–Rol (`AspNetUserRoles`) | UserId, RoleId |
| Categoría (`Categories`) | Id, Name (máx. 50), Type (`Income`/`Expense`), IsGlobal, UserId (nulo si es general), IsActive |
| Movimiento (`Transactions`) | Id, UserId, CategoryId, Type, Amount `numeric(18,2)`, Date, Description (máx. 250) |
| Presupuesto (`Budgets`) | Id, UserId, CategoryId, LimitAmount `numeric(18,2)`, StartDate, EndDate |

### Diagrama

```mermaid
erDiagram
    ApplicationUser ||--o{ AspNetUserRoles : tiene
    AspNetRoles ||--o{ AspNetUserRoles : asigna
    ApplicationUser ||--o{ Category : "crea (personales)"
    ApplicationUser ||--o{ Transaction : registra
    ApplicationUser ||--o{ Budget : define
    Category ||--o{ Transaction : clasifica
    Category ||--o{ Budget : limita

    ApplicationUser {
        string Id PK
        string FullName
        string Email
        string PasswordHash
        bool IsActive
        datetime CreatedAt
    }
    Category {
        int Id PK
        string Name
        string Type
        bool IsGlobal
        string UserId FK "nulo = general"
        bool IsActive
    }
    Transaction {
        int Id PK
        string UserId FK
        int CategoryId FK
        string Type
        decimal Amount
        datetime Date
        string Description
    }
    Budget {
        int Id PK
        string UserId FK
        int CategoryId FK
        decimal LimitAmount
        datetime StartDate
        datetime EndDate
    }
```

### Relaciones

- Un usuario puede tener uno o varios roles (relación muchos a muchos de Identity).
- Un usuario tiene muchos movimientos, muchas categorías personales y muchos presupuestos.
- Una categoría tiene muchos movimientos y muchos presupuestos.
- Cada movimiento pertenece a un único usuario y a una única categoría.
- Cada presupuesto pertenece a un único usuario y a una única categoría.
- Todas las claves foráneas usan `DeleteBehavior.Restrict` para no perder historial (RN-09, RN-11).

### Cambios respecto a la primera definición

- La entidad **Rol** no es una tabla propia con `rol_id` en el usuario: se usan las tablas de roles de ASP.NET Core Identity (relación muchos a muchos).
- **Categoría** tiene el campo `IsGlobal`: las categorías generales (Salario, Alimentación, Transporte, etc.) las crea el sistema al iniciar y las comparten todos; las personales tienen `UserId`.
- El estado de usuario y categoría es un booleano (`IsActive`).

---

## 11. Pantallas y flujo

| Pantalla | Ruta | Rol | Para qué sirve |
| --- | --- | --- | --- |
| Bienvenida | `/` (sin sesión) | Visitante | Presentar la plataforma e invitar a registrarse o iniciar sesión. |
| Inicio de sesión | `/Account/Login` | Todos | Acceso con correo y contraseña. |
| Registro | `/Account/Register` | Visitante | Crear una cuenta con rol `User`. |
| Dashboard | `/` (con sesión) | Usuario | Saldo, total de ingresos y gastos, gastos del mes por categoría, presupuestos activos y movimientos recientes. |
| Movimientos | `/Transactions` | Usuario | Consultar, filtrar, registrar rápido y eliminar movimientos (usa la API con `fetch`). |
| Registrar / editar movimiento | `/Transactions/Create`, `/Transactions/Edit/{id}` | Usuario | Formulario validado en navegador y servidor. |
| Categorías | `/Categories` | Usuario | Crear, activar/desactivar y eliminar categorías personales. |
| Presupuestos | `/Budgets` | Usuario | Crear, eliminar y ver el progreso de los presupuestos. |
| Reportes | `/Reports` | Usuario | Gráfico mensual y tabla por categoría en un rango de fechas. |
| Gestión de usuarios | `/Users` | Administrador | Listar, crear, editar y activar/desactivar usuarios. |
| Acceso denegado | `/Account/AccessDenied` | Todos | Aviso cuando alguien sin el rol intenta entrar a una ruta restringida. |
| Error | `/Home/Error` | Todos | Página de error general en producción. |
| No encontrado | Cualquier ruta o registro inexistente | Todos | Página 404 clara con enlace al inicio. También aparece si se intenta abrir un registro de otro usuario. |

Las listas vacías (movimientos, presupuestos, reportes, dashboard) muestran un aviso con una acción sugerida en lugar de una pantalla en blanco.

### Flujo del usuario

Registro → Dashboard → Registrar movimiento → Movimientos (filtrar, editar, eliminar) → Categorías → Presupuestos → Reportes

### Flujo del administrador

Inicio de sesión → Gestión de usuarios → Crear / editar / activar o desactivar usuario

### Dashboard

Muestra: saldo disponible, total histórico de ingresos y gastos, gráfico de dona con la distribución de los gastos del mes por categoría, presupuestos activos con su progreso y los movimientos más recientes.

---

## 12. Mockup

Las imágenes están en [`docs/mockup/`](mockup/). Son los bocetos del primer entregable; la plataforma final mantiene la misma estructura de pantallas, con estas diferencias: se agregaron las pantallas de Bienvenida, Categorías, Acceso denegado, Error y No encontrado (404), y la gestión de usuarios usa "desactivar" en lugar de "eliminar".

| Archivo | Pantalla |
| --- | --- |
| `01-login.html` | Inicio de sesión: formulario de correo y contraseña. |
| `02-registro.png` | Registro: nombre, correo y contraseña. |
| `03-dashboard.png` | Dashboard: saldo, totales y gráficos. |
| `04-movimientos.png` | Movimientos: tabla con tipo, categoría, fecha y valor. |
| `05-registrar-movimiento.png` | Registrar movimiento: tipo, valor, categoría, fecha y descripción. |
| `06-presupuestos.png` | Presupuestos: lista con progreso por categoría. |
| `07-reportes.png` | Reportes: gráfico y tabla resumen. |
| `08-gestion-usuarios.png` | Gestión de usuarios (administrador). |

---

## 13. Historias de usuario, casos de uso, restricciones y supuestos

### Historias de usuario

1. **Registrar gasto.** Como usuario, quiero registrar mis gastos con valor, categoría y fecha, para controlar cuánto dinero estoy usando.
2. **Registrar ingreso.** Como usuario, quiero registrar mis ingresos con valor, categoría y fecha, para saber cuánto dinero recibo en un periodo.
3. **Consultar movimientos.** Como usuario, quiero consultar y filtrar mi historial, para saber cómo he usado mi dinero.
4. **Crear presupuesto.** Como usuario, quiero fijar un límite de gasto para una categoría, para controlar cuánto destino a ella.
5. **Consultar reportes.** Como usuario, quiero ver gráficos de mis ingresos y gastos, para entender la distribución de mis movimientos.
6. **Gestionar usuarios.** Como administrador, quiero gestionar las cuentas, para mantener actualizada la información de la plataforma.

### Caso de uso: Registrar un gasto

**Actor:** Usuario. **Precondición:** sesión iniciada.

1. El usuario entra a "Movimientos" y elige "Nuevo movimiento" (o "Registro rápido").
2. Selecciona el tipo "Gasto"; el selector solo muestra categorías de gasto.
3. Ingresa valor, categoría, fecha y una descripción opcional.
4. Selecciona "Guardar".
5. El navegador valida los campos; el servidor los valida de nuevo.
6. El sistema guarda el movimiento asociado al usuario de la sesión.
7. El saldo, los presupuestos y los reportes reflejan el nuevo gasto.

**Excepciones:** valor menor o igual a cero → mensaje "El valor debe ser mayor a cero."; campo obligatorio vacío → se pide completarlo sin borrar lo escrito; error del servidor o sin conexión → mensaje de que no fue posible guardar.

### Caso de uso: Crear presupuesto

**Actor:** Usuario. **Precondición:** sesión iniciada.

1. Entra a "Presupuestos" y elige "Nuevo presupuesto".
2. Selecciona una categoría de gasto, el valor límite y el periodo.
3. El sistema valida (límite > 0, fecha final no anterior a la inicial) y guarda.
4. El presupuesto aparece con su barra de progreso.

**Excepción:** límite menor o igual a cero o fechas inválidas → mensaje de validación.

### Caso de uso: Gestionar usuarios

**Actor:** Administrador. **Precondición:** sesión iniciada con rol `Admin`.

1. Entra a "Usuarios"; el sistema muestra la lista con rol, estado y fecha de registro.
2. Puede crear un usuario, editar su nombre, correo o rol, o activarlo/desactivarlo.
3. El sistema valida y actualiza la base de datos. Al desactivar, cambia el sello de seguridad para cerrar las sesiones abiertas de ese usuario.

**Excepciones:** una persona sin rol `Admin` que escribe `/Users` es enviada a "Acceso denegado"; el administrador no puede desactivarse a sí mismo ni quitarse su propio rol.

### Restricciones

- Aplicación web en ASP.NET Core MVC con base de datos relacional.
- Autenticación obligatoria y al menos dos roles con permisos distintos.
- Cada usuario solo accede a su propia información financiera.
- Sin conexión con bancos ni transacciones de dinero reales.
- Requiere conexión a Internet.
- El repositorio mantiene la estructura solicitada por el curso.

### Supuestos

- Los usuarios tienen acceso a Internet.
- Los usuarios registran información correcta.
- Todos los valores están en pesos colombianos (COP).
- La plataforma es para finanzas personales, no para contabilidad empresarial.
- El administrador es responsable de gestionar las cuentas.

---

## 14. Arquitectura, base de datos y API

**Entorno:** ASP.NET Core MVC 11 (.NET SDK 11.0.100), Razor, Entity Framework Core 11 con PostgreSQL 16 (proveedor Npgsql), ASP.NET Core Identity, Bootstrap 5 y Chart.js.

### Estructura del proyecto

| Carpeta | Contenido |
| --- | --- |
| `Controllers/` | Controladores MVC: `Account`, `Home`, `Transactions`, `Categories`, `Budgets`, `Reports`, `Users`. |
| `Controllers/Api/` | Controladores de la API REST: `TransactionsApiController`, `CategoriesApiController`. |
| `Models/` | Entidades: `ApplicationUser`, `Category`, `Transaction`, `Budget`. |
| `ViewModels/` | Datos que recibe cada vista o formulario, con sus validaciones. |
| `Services/` | Lógica de negocio inyectada por interfaz: `IDashboardService` (saldo, gráficos, reportes) e `IBudgetService` (progreso de presupuestos). |
| `Data/` | `ApplicationDbContext` y `DbInitializer` (migraciones, roles, administrador y categorías iniciales). |
| `Migrations/` | Una migración por cambio del modelo. |
| `Views/` | Vistas Razor, `_Layout` común y vistas parciales (`_TransactionRow`, `_BudgetProgress`, `_TransactionForm`, `_ValidationScriptsPartial`). |
| `wwwroot/js/` | `site.js` (funciones comunes) y `transactions-api.js` (consumo de la API con `fetch`). |

Los controladores reciben la petición, validan y delegan los cálculos a los servicios; las vistas solo muestran el modelo que reciben.

### Base de datos

Se eligió **PostgreSQL** porque es gratuita y de código abierto, tiene un proveedor maduro para EF Core (Npgsql), se ejecuta fácilmente en local con Docker y tiene un servicio administrado en Azure (Azure Database for PostgreSQL).

**Migraciones:**

| Migración | Cambio |
| --- | --- |
| `20261127184316_InitialCreate` | Tablas de Identity, categorías y movimientos. |
| `20261128012122_ChangeTransactionDateToTimestamp` | La fecha del movimiento pasa a `timestamp without time zone` para evitar errores de PostgreSQL con fechas locales. |
| `20261128012958_AddBudgets` | Tabla de presupuestos. |

Las migraciones se aplican automáticamente al iniciar la aplicación (`DbInitializer`), tanto en local como en producción.

**Consulta LINQ importante** (`DashboardService`): totales de ingresos y gastos por mes para el reporte. EF Core la traduce a un solo `GROUP BY` en SQL.

```csharp
var periodQuery = _db.Transactions
    .AsNoTracking()
    .Where(t => t.UserId == userId
        && t.Date >= from
        && t.Date < to.AddDays(1));

var monthly = await periodQuery
    .GroupBy(t => new { t.Date.Year, t.Date.Month })
    .Select(g => new
    {
        g.Key.Year,
        g.Key.Month,
        Income = g.Where(t => t.Type == "Income").Sum(t => t.Amount),
        Expenses = g.Where(t => t.Type == "Expense").Sum(t => t.Amount)
    })
    .OrderBy(m => m.Year)
    .ThenBy(m => m.Month)
    .ToListAsync();
```

### API REST

Documentada con OpenAPI en `/openapi/v1.json`. Usa la misma cookie de sesión que la página. Las operaciones que modifican datos exigen el token antifalsificación en el encabezado `RequestVerificationToken`. Sin sesión responde `401` (no redirige al login), y si el recurso no existe o es de otro usuario responde `404`.

| Método | Ruta | Para qué sirve | Rol |
| --- | --- | --- | --- |
| GET | `/api/categories?type=Income\|Expense` | Lista las categorías activas que el usuario puede usar (generales y propias). | User, Admin |
| GET | `/api/transactions` | Lista los movimientos del usuario. | User, Admin |
| GET | `/api/transactions/{id}` | Devuelve un movimiento propio. | User, Admin |
| POST | `/api/transactions` | Crea un movimiento; valida valor > 0 y categoría válida. | User, Admin |
| PUT | `/api/transactions/{id}` | Actualiza un movimiento propio. | User, Admin |
| DELETE | `/api/transactions/{id}` | Elimina un movimiento propio. | User, Admin |

**Consumo desde el frontend** (`wwwroot/js/transactions-api.js`, página Movimientos):

- **Registro rápido:** carga las categorías con `GET /api/categories` según el tipo elegido y guarda con `POST /api/transactions`.
- **Eliminar:** llama a `DELETE /api/transactions/{id}`, quita la fila y recalcula los totales sin recargar.
- **Manejo de errores:** sin conexión → "No hay conexión con el servidor"; `400` → muestra los mensajes de validación del servidor; `401` → envía al login; `403` → "No tienes permiso"; `404` → "El movimiento no existe o no te pertenece"; otros → mensaje genérico con el código.

### Rutas MVC protegidas

| Ruta | Protección |
| --- | --- |
| `/Transactions`, `/Categories`, `/Budgets`, `/Reports` | `[Authorize]`: requiere sesión. Sin sesión redirige al login. |
| `/Users` | `[Authorize(Roles = "Admin")]`: un usuario `User` es enviado a "Acceso denegado" aunque escriba la dirección. |

---

## 15. Despliegue y configuración

| Elemento | Local | Producción |
| --- | --- | --- |
| Dirección | `http://localhost:5100` / `https://localhost:7164` | ⚠️ COMPLETAR: `https://<app>.azurewebsites.net` |
| Entorno | `ASPNETCORE_ENVIRONMENT=Development` | `ASPNETCORE_ENVIRONMENT=Production` |
| Base de datos | PostgreSQL 16 en Docker (`compose.yaml`, puerto 5433) | ⚠️ COMPLETAR: Azure Database for PostgreSQL (servidor flexible) |
| Cadena de conexión | User Secrets: `ConnectionStrings:DefaultConnection` | Configuración de la aplicación en Azure: `ConnectionStrings__DefaultConnection` |
| Contraseña de la base local | Archivo `.env` (`POSTGRES_PASSWORD`), ignorado por Git | No aplica |
| Administrador inicial | User Secrets: `Admin:Email`, `Admin:Password` | Configuración de la aplicación: `Admin__Email`, `Admin__Password` |
| Errores | Página de excepciones para desarrolladores | Página de error general (`/Home/Error`) y HSTS |
| Migraciones | Se aplican al iniciar (`DbInitializer`) | Se aplican al iniciar (`DbInitializer`) |
| Publicación | No aplica | ⚠️ COMPLETAR: automática con GitHub Actions al integrar a `main` (`.github/workflows/...`) |

Ningún secreto está en el repositorio: `appsettings.example.json` y `.env.example` solo tienen los nombres de las variables, sin valores. `.env`, `bin/` y `obj/` están en `.gitignore`.

---

## 16. Aportes por integrante

> ⚠️ COMPLETAR por cada integrante con lo que realmente construyó. El docente contrasta esta tabla con el historial de GitHub.

| Integrante | Aportes principales | Evidencia |
| --- | --- | --- |
| Miguel Angel Holguin | ⚠️ COMPLETAR | PR #…, commits en … |
| Angie Juliana Vargas | ⚠️ COMPLETAR | PR #…, commits en … |
| Ana Sofía Henao Agudelo | ⚠️ COMPLETAR | PR #…, commits en … |

---

## Historial de cambios

| Fecha | Cambio | Por qué | Responsable |
| --- | --- | --- | --- |
| 2026-09-25 | Creación inicial de la definición del proyecto. | Primer entregable. | Equipo |
| 2026-11-27 | Modelo inicial: usuarios (Identity), categorías y movimientos (`InitialCreate`). | Base de la plataforma. | ⚠️ COMPLETAR |
| 2026-11-28 | Fecha de movimientos como `timestamp without time zone`. | PostgreSQL rechazaba fechas locales sin zona horaria. | ⚠️ COMPLETAR |
| 2026-11-28 | Presupuestos con alertas (`AddBudgets`). | RF-12, RF-13, RN-08. | ⚠️ COMPLETAR |
| 2026-11-28 | API: `PUT` y `DELETE` de movimientos, `GET /api/categories`, respuestas 401/403 en la API y consumo con `fetch` en Movimientos. | Requisito del entregable final: API propia consumida desde el frontend con manejo de errores. | ⚠️ COMPLETAR |
| 2026-11-28 | Página 404 para rutas y registros inexistentes (`UseStatusCodePagesWithReExecute`), excluyendo la API. | Requisito del entregable final: páginas de estado. | ⚠️ COMPLETAR |
| 2026-11-28 | Versión final del documento: estados de requerimientos, alcance y modelo de datos corregidos, secciones 14, 15 y 16. | El documento debe describir la plataforma entregada. | ⚠️ COMPLETAR |

---

## Referencias

- Microsoft. *Documentación de ASP.NET Core*. https://learn.microsoft.com/aspnet/core/
- Microsoft. *Entity Framework Core*. https://learn.microsoft.com/ef/core/
- Microsoft. *Introducción a Identity en ASP.NET Core*. https://learn.microsoft.com/aspnet/core/security/authentication/identity
- Microsoft. *Prevenir ataques de falsificación de solicitudes (XSRF/CSRF) en ASP.NET Core*. https://learn.microsoft.com/aspnet/core/security/anti-request-forgery
- Microsoft. *Azure App Service*. https://learn.microsoft.com/azure/app-service/
- Npgsql. *Proveedor de Entity Framework Core para PostgreSQL*. https://www.npgsql.org/efcore/
- PostgreSQL Global Development Group. *Documentación de PostgreSQL 16*. https://www.postgresql.org/docs/16/
- Mozilla Developer Network. *Using the Fetch API*. https://developer.mozilla.org/docs/Web/API/Fetch_API/Using_Fetch
- OWASP Foundation. *Application Security Verification Standard (ASVS)*. https://owasp.org/www-project-application-security-verification-standard/
- Bootstrap. https://getbootstrap.com/ · Chart.js. https://www.chartjs.org/

---

## Declaración de uso de inteligencia artificial

> ⚠️ REVISAR: ajustar con lo que el equipo realmente usó durante el semestre.

Durante el semestre el equipo usó asistentes de inteligencia artificial (ChatGPT y Claude) como herramienta de apoyo:

- **Primer entregable:** organizar ideas, estructurar las secciones del documento y revisar la redacción de algunos requerimientos.
- **Desarrollo:** revisar código, explicar errores (por ejemplo, el manejo de fechas en PostgreSQL) y sugerir mejoras.
- **Entregable final:** con Claude se implementaron los endpoints `PUT` y `DELETE` y `GET /api/categories`, el consumo de la API con `fetch` y su manejo de errores en la página de Movimientos, y se redactó el borrador de la versión final de este documento y del README.

El equipo revisó, probó y ajustó todo lo generado. Las decisiones de alcance, funcionalidades, modelo de datos, arquitectura, tecnologías y distribución del trabajo fueron tomadas por los integrantes, y cada integrante puede explicar las partes del proyecto.
