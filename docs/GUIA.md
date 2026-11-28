# Guía completa de FinanzApp (explicada desde cero)

Esta guía explica **todo** el proyecto como si nunca hubieras programado. Si la lees en orden, al final vas a poder:

- Encender el proyecto en tu computador.
- Explicar qué hace cada carpeta y cada archivo importante.
- Seguir con el dedo el camino que hace un clic desde el navegador hasta la base de datos y de vuelta.
- Responder las preguntas del profesor en la sustentación.

No hace falta memorizar. Lee despacio, y cuando veas código, lee primero el comentario que lo explica.

---

## Índice

1. [¿Qué es FinanzApp?](#1-qué-es-finanzapp)
2. [Conceptos básicos que necesitas](#2-conceptos-básicos-que-necesitas)
3. [Las herramientas que usamos](#3-las-herramientas-que-usamos)
4. [Cómo encender el proyecto](#4-cómo-encender-el-proyecto)
5. [Mapa de carpetas](#5-mapa-de-carpetas)
6. [MVC: el viaje de un clic](#6-mvc-el-viaje-de-un-clic)
7. [Program.cs: cómo arranca la aplicación](#7-programcs-cómo-arranca-la-aplicación)
8. [La base de datos](#8-la-base-de-datos)
9. [Login, roles y seguridad](#9-login-roles-y-seguridad)
10. [Cada pantalla y su código](#10-cada-pantalla-y-su-código)
11. [Validación de formularios](#11-validación-de-formularios)
12. [Los servicios: dashboard, reportes y presupuestos](#12-los-servicios-dashboard-reportes-y-presupuestos)
13. [La API y fetch](#13-la-api-y-fetch)
14. [Configuración, secretos y Azure](#14-configuración-secretos-y-azure)
15. [Preparar la sustentación](#15-preparar-la-sustentación)
16. [Glosario](#16-glosario)

---

## 1. ¿Qué es FinanzApp?

FinanzApp es una **página web para llevar las cuentas de tu plata**.

Imagina una libreta donde anotas:

- "Me pagaron 2.000.000 de salario" → eso es un **ingreso**.
- "Gasté 45.000 en almuerzo" → eso es un **gasto**.

FinanzApp es esa libreta, pero en internet y con superpoderes:

| La libreta normal | FinanzApp |
| --- | --- |
| Tienes que sumar a mano | Suma sola y te dice tu **saldo** (ingresos − gastos) |
| Escribes "comida", "bus"... como quieras | Cada movimiento tiene una **categoría** (Alimentación, Transporte...) |
| No te avisa si gastas mucho | Creas un **presupuesto** ("máximo 300.000 en comida este mes") y te avisa al 80 % y cuando te pasas |
| No hay dibujos | Tiene **gráficos** de en qué se te va la plata |
| Cualquiera la puede leer | Necesitas **usuario y contraseña**; nadie ve tus datos |

Hay **dos tipos de personas** (roles):

- **User (usuario normal):** maneja su propia plata.
- **Admin (administrador):** además puede ver, crear, editar y desactivar las cuentas de los demás usuarios.

---

## 2. Conceptos básicos que necesitas

### 2.1 Navegador y servidor

- El **navegador** (Chrome, Safari...) es el programa donde ves las páginas. Es el **cliente**.
- El **servidor** es un programa que está esperando que alguien le pida algo. FinanzApp es un servidor.

Piensa en un **restaurante**:

- Tú (el navegador) haces un **pedido**: "quiero ver mis movimientos".
- La cocina (el servidor) prepara el plato y te lo **entrega**: una página con tus movimientos.

En internet al pedido se le llama **petición (request)** y a la entrega **respuesta (response)**.

### 2.2 URL y rutas

Una **URL** es la dirección de lo que pides: `http://localhost:5100/Transactions`.

- `localhost` significa "este mismo computador".
- `5100` es el **puerto**, como el número de la puerta por donde entra el pedido.
- `/Transactions` es la **ruta**: qué parte de la aplicación quieres.

### 2.3 Métodos HTTP: GET, POST, PUT, DELETE

Cada petición dice **qué quiere hacer**:

| Método | Significa | Ejemplo en FinanzApp |
| --- | --- | --- |
| GET | "Dame / muéstrame" | Ver la lista de movimientos |
| POST | "Crea esto / envío un formulario" | Guardar un movimiento nuevo |
| PUT | "Reemplaza esto con estos datos nuevos" | Editar un movimiento desde la API |
| DELETE | "Borra esto" | Eliminar un movimiento desde la API |

### 2.4 Códigos de respuesta

El servidor siempre responde con un número que dice cómo le fue:

| Código | Significa |
| --- | --- |
| 200 | Todo bien, aquí está |
| 201 | Creado (se guardó algo nuevo) |
| 204 | Hecho, no tengo nada más que decirte |
| 302 | Ve a otra dirección (redirección, por ejemplo al login) |
| 400 | Me mandaste datos malos |
| 401 | No sé quién eres (no iniciaste sesión) |
| 403 | Sé quién eres, pero no tienes permiso |
| 404 | Eso no existe |
| 500 | Se rompió algo en el servidor |

### 2.5 Base de datos

Es el **cuaderno donde se guarda todo de forma permanente**. Si apagas el servidor, los datos siguen ahí.

Una base de datos **relacional** guarda la información en **tablas**, como hojas de Excel:

| Id | Tipo | Valor | Fecha |
| --- | --- | --- | --- |
| 1 | Expense | 45000 | 2026-11-27 |
| 2 | Income | 2000000 | 2026-11-01 |

"Relacional" significa que las tablas **se conectan** entre sí. Por ejemplo, cada movimiento dice a qué usuario pertenece guardando el **Id** del usuario.

### 2.6 API y JSON

Normalmente el servidor responde con una **página bonita (HTML)** para que la lea una persona.

Una **API** es una puerta del servidor que responde con **datos puros**, para que los lea un programa. Esos datos van en un formato llamado **JSON**, que se ve así:

```json
{ "id": 8, "type": "Expense", "amount": 45000, "category": "Alimentación" }
```

Es como una ficha con etiquetas (`"amount"`) y valores (`45000`).

### 2.7 fetch

`fetch` es una función de **JavaScript** (el lenguaje que corre dentro del navegador) para **llamar a la API sin recargar la página**. Es como mandar un mensajero a la cocina mientras tú sigues sentado en la mesa.

---

## 3. Las herramientas que usamos

| Herramienta | ¿Qué es? | ¿Para qué la usamos? |
| --- | --- | --- |
| **C#** | Lenguaje de programación de Microsoft | Todo el código del servidor está escrito en C# (archivos `.cs`) |
| **.NET 11** | La "plataforma" que ejecuta programas en C# | Sin .NET el código C# no corre. Usamos el SDK 11.0.100 |
| **ASP.NET Core MVC** | Parte de .NET para hacer páginas web | Recibe peticiones y arma las respuestas, organizado en Modelos, Vistas y Controladores |
| **Razor** | HTML mezclado con C# (archivos `.cshtml`) | Las pantallas. Permite escribir `@Model.Balance` dentro del HTML |
| **Entity Framework Core (EF Core)** | Un "traductor" entre C# y la base de datos | Escribimos C# y él lo convierte en SQL (el idioma de la base de datos) |
| **PostgreSQL 16** | El motor de base de datos | Donde se guardan usuarios, categorías, movimientos y presupuestos |
| **Npgsql** | El "cable" entre EF Core y PostgreSQL | Paquete que permite a EF Core hablar con PostgreSQL |
| **ASP.NET Core Identity** | Sistema de usuarios ya hecho | Registro, login, contraseñas cifradas, roles, bloqueo por intentos fallidos |
| **Docker** | Programa que corre otros programas en "cajitas" (contenedores) | Para tener PostgreSQL en tu computador sin instalarlo a mano |
| **Bootstrap 5** | Librería de estilos CSS | Que la página se vea bien y se adapte al celular |
| **Chart.js** | Librería de gráficos en JavaScript | El gráfico de dona del dashboard y el de barras de reportes |
| **jQuery Validation** | Librería de JavaScript | Valida los formularios en el navegador antes de enviarlos |
| **OpenAPI** | Un estándar para describir APIs | Genera `/openapi/v1.json`, el "manual" de nuestra API |

---

## 4. Cómo encender el proyecto

Necesitas instalado: **.NET SDK 11** y **Docker Desktop**. Y una vez, la herramienta de EF Core:

```bash
dotnet tool install --global dotnet-ef
```

Abre una terminal **dentro de la carpeta del proyecto** y sigue estos pasos.

**Paso 1. Crear el archivo con la contraseña de la base de datos.**

```bash
cp .env.example .env
```

Abre `.env` y cambia el valor:

```
POSTGRES_PASSWORD=mi_password_secreta
```

> ¿Por qué? Docker necesita saber qué contraseña ponerle a la base de datos. El archivo `.env` **no se sube a GitHub** (está en `.gitignore`), así la contraseña no queda pública.

**Paso 2. Encender PostgreSQL con Docker.**

```bash
docker compose up -d
```

> Esto lee `compose.yaml`, descarga PostgreSQL 16 y lo deja corriendo en el puerto **5433**. El `-d` significa "en segundo plano".

**Paso 3. Decirle a la aplicación cómo conectarse a la base de datos.**

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5433;Database=finanzapp;Username=finanzapp_user;Password=mi_password_secreta"
```

> Eso es la **cadena de conexión**: dirección, puerto, nombre de la base, usuario y contraseña. Se guarda en los **User Secrets**, un archivo que vive en tu computador **fuera** de la carpeta del proyecto, así nunca llega a GitHub.

**Paso 4. Crear el administrador.**

```bash
dotnet user-secrets set "Admin:Email" "admin@finanzapp.local"
dotnet user-secrets set "Admin:Password" "UnaClaveSegura123"
```

**Paso 5. Encender la aplicación.**

```bash
dotnet restore             # descarga los paquetes (librerías) del proyecto
dotnet ef database update  # crea las tablas en la base de datos
dotnet run                 # enciende el servidor
```

Abre `http://localhost:5100` en el navegador. ¡Listo!

> Al arrancar, la app también hace sola: aplica migraciones pendientes, crea los roles `User` y `Admin`, crea el administrador y crea las categorías generales (Salario, Alimentación, etc.).

**Para apagar:** `Ctrl + C` en la terminal. La base de datos se apaga con `docker compose down` (los datos no se pierden).

---

## 5. Mapa de carpetas

```
FinanzApp/
├── Program.cs                 ← El "botón de encendido". Configura todo.
├── FinanzApp.csproj           ← Lista de paquetes y versión de .NET.
├── global.json                ← Fija la versión exacta del SDK (11.0.100).
├── appsettings.json           ← Configuración general (sin secretos).
├── appsettings.example.json   ← Nombres de la configuración, sin valores.
├── compose.yaml               ← Receta de Docker para PostgreSQL.
├── .env / .env.example        ← Contraseña de la base local (el .env no se sube).
├── .gitignore                 ← Lista de cosas que Git NO debe subir.
│
├── Models/                    ← Las "fichas" de datos = tablas de la base de datos.
├── ViewModels/                ← Los datos que necesita cada pantalla o formulario.
├── Controllers/               ← Los "meseros": reciben pedidos y responden.
│   └── Api/                   ← Meseros de la API (responden JSON).
├── Services/                  ← Los "cocineros": hacen los cálculos difíciles.
├── Data/                      ← Conexión con la base de datos y datos iniciales.
├── Migrations/                ← Historial de cambios en la estructura de la base.
├── Views/                     ← Las pantallas (HTML + C#).
│   └── Shared/                ← Partes compartidas: plantilla general, errores...
├── wwwroot/                   ← Archivos que van directo al navegador: CSS, JS, librerías.
├── Properties/launchSettings.json ← En qué puerto arranca en local.
└── docs/                      ← Documentación, mockups, presentación.
```

Las carpetas `bin/` y `obj/` las crea .NET al compilar. **No se tocan y no se suben a Git.**

---

## 6. MVC: el viaje de un clic

### 6.1 ¿Qué es MVC?

MVC son las iniciales de las tres partes en que se divide el código:

| Parte | En el restaurante | En FinanzApp |
| --- | --- | --- |
| **M**odelo | Los ingredientes | Las clases de `Models/` (Transaction, Category...) |
| **V**ista | El plato servido, bonito | Los archivos `.cshtml` de `Views/` |
| **C**ontrolador | El mesero | Las clases de `Controllers/` |

Y agregamos una cuarta parte:

| **Servicios** | El cocinero | Las clases de `Services/`, hacen los cálculos |

**¿Por qué separar?** Para que cada cosa haga una sola tarea. Si mañana cambia el diseño de la página, solo tocas la vista. Si cambia cómo se calcula el saldo, solo tocas el servicio. El profesor revisa que **la lógica no esté en las vistas**.

### 6.2 El viaje completo: "Guardar un gasto"

Vamos a seguir lo que pasa cuando llenas el formulario de nuevo movimiento y presionas **Guardar**.

```mermaid
sequenceDiagram
    participant N as Navegador
    participant C as TransactionsController
    participant DB as PostgreSQL
    N->>C: POST /Transactions/Create (tipo, valor, categoría, fecha...)
    C->>C: ¿Inició sesión? ¿Token válido? ¿Datos válidos?
    C->>DB: ¿La categoría es válida para este usuario?
    DB-->>C: Sí
    C->>DB: INSERT del movimiento nuevo
    C-->>N: 302 → ve a /Transactions
    N->>C: GET /Transactions
    C->>DB: SELECT de los movimientos del usuario
    DB-->>C: Lista de movimientos
    C-->>N: Página HTML con la lista
```

Paso a paso, con el código real:

**1. El navegador envía el formulario.** El formulario está en `Views/Transactions/_TransactionForm.cshtml`:

```html
<form asp-action="Create" method="post">
    <select asp-for="Type">...</select>
    <input asp-for="Amount" />
    ...
</form>
```

`asp-for="Amount"` es un **Tag Helper**: Razor lo convierte en un `<input name="Amount" ...>` con las reglas de validación incluidas.

**2. ASP.NET busca qué método debe atender.** La regla de rutas (en `Program.cs`) es `{controller}/{action}/{id?}`. Entonces `/Transactions/Create` → clase `TransactionsController`, método `Create`. Como es POST, usa el `Create` que tiene `[HttpPost]`.

**3. Antes de entrar, se revisan los "porteros".**

```csharp
[Authorize]                        // ← ¿Inició sesión? Si no, al login.
public class TransactionsController : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]     // ← ¿El formulario vino de nuestra página?
    public async Task<IActionResult> Create(TransactionFormViewModel model)
```

**4. ASP.NET llena el `model` solo.** Toma los campos del formulario (`Amount`, `Type`...) y los pone en un objeto `TransactionFormViewModel`. Esto se llama **model binding**. Al mismo tiempo revisa las reglas (`[Range]`, `[Required]`) y guarda los errores en `ModelState`.

**5. El controlador valida y guarda.**

```csharp
await ValidateCategoryAsync(model);       // ¿La categoría es del usuario y del tipo correcto?

if (!ModelState.IsValid)                  // ¿Hubo algún error?
{
    model.Categories = await GetCategoryOptionsAsync();
    return View(model);                   // Devuelve el formulario CON lo que escribió y los errores
}

var transaction = new Transaction
{
    UserId = UserId,                      // ¡El dueño lo pone el servidor, no el formulario!
    CategoryId = model.CategoryId,
    Type = model.Type,
    Amount = model.Amount,
    Date = model.Date.Date,
    Description = model.Description?.Trim() ?? string.Empty
};

_db.Transactions.Add(transaction);        // Prepara el INSERT
await _db.SaveChangesAsync();             // Lo ejecuta en la base de datos

TempData["Success"] = "Movimiento registrado correctamente.";
return RedirectToAction(nameof(Index));   // Responde 302: ve a la lista
```

> **Detalle importante:** `UserId` sale de la sesión (`User.FindFirstValue(ClaimTypes.NameIdentifier)`), **nunca** del formulario. Así nadie puede crear movimientos a nombre de otro.

**6. El navegador va a la lista.** Ahora hace `GET /Transactions` → método `Index` → consulta la base → devuelve la vista `Views/Transactions/Index.cshtml` con los datos.

**7. La vista arma el HTML.**

```html
@foreach (var item in Model.Transactions)
{
    <tr>
        <td>@item.Description</td>
        <td>$ @item.Amount.ToString("N0")</td>
    </tr>
}
```

Todo lo que empieza con `@` es C# que Razor ejecuta en el servidor antes de enviar la página.

**8. El mensaje verde.** `TempData["Success"]` es una "notita" que sobrevive a **una** redirección. El layout (`_Layout.cshtml`) la muestra arriba de la página y luego desaparece.

### 6.3 Inyección de dependencias (las "piezas que te pasan")

Fíjate en el constructor del controlador:

```csharp
public TransactionsController(ApplicationDbContext db)
{
    _db = db;
}
```

El controlador **no crea** la conexión a la base de datos; **la pide** y ASP.NET se la entrega. Esto se llama **inyección de dependencias**. Funciona porque en `Program.cs` registramos esas piezas:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(...);
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();
```

Traducción: "cuando alguien pida un `IDashboardService`, entrégale un `DashboardService` nuevo para cada petición" (`Scoped` = uno por petición).

¿Por qué una **interfaz** (`IDashboardService`) y no la clase directa? Porque así el controlador depende de un "contrato" (qué hace) y no de la implementación (cómo lo hace). Se podría cambiar la implementación sin tocar el controlador.

---

## 7. Program.cs: cómo arranca la aplicación

`Program.cs` se ejecuta **una vez** al encender. Tiene dos mitades:

1. **`builder.Services...`** → registrar las piezas (servicios).
2. **`app.Use...` / `app.Map...`** → armar la "fila de porteros" (middleware) por la que pasa cada petición.

### Primera mitad: registrar piezas

```csharp
var builder = WebApplication.CreateBuilder(args);
```
Crea el "constructor" de la app. Aquí ya lee `appsettings.json`, los User Secrets (en desarrollo) y las variables de entorno.

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión.");
```
Busca la cadena de conexión. Si no existe, la app se detiene con un error claro.

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));
```
Registra la conexión a PostgreSQL.

```csharp
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;       // mínimo 8 caracteres
    options.Password.RequireDigit = true;      // al menos un número
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;    // un correo = una cuenta (RN-01)
})
.AddEntityFrameworkStores<ApplicationDbContext>()   // guarda usuarios en nuestra base
.AddDefaultTokenProviders();
```
Enciende el sistema de usuarios con sus reglas de contraseña.

```csharp
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";              // a dónde mandar si no hay sesión
    options.AccessDeniedPath = "/Account/AccessDenied"; // a dónde mandar si no hay permiso
    options.Cookie.HttpOnly = true;                    // JavaScript no puede leer la cookie
    options.Events.OnRedirectToLogin = ...             // en /api: responder 401 en vez de redirigir
    options.Events.OnRedirectToAccessDenied = ...      // en /api: responder 403
});
```
Configura la **cookie de sesión** (ver sección 9). Los dos `Events` son para la API: un programa que llama a la API no quiere una página de login, quiere un número claro (401 o 403).

```csharp
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromMinutes(1);
});
```
Cada minuto revisa si la cuenta cambió (por ejemplo, si el admin la desactivó) y en ese caso cierra la sesión.

```csharp
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();
builder.Services.AddControllersWithViews();   // MVC
builder.Services.AddOpenApi();                // documentación de la API
```

### Segunda mitad: la fila de porteros

```csharp
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");  // en producción: página de error amable
    app.UseHsts();                           // obliga al navegador a usar HTTPS
}

app.UseHttpsRedirection();   // si llega por http, redirige a https
app.UseRouting();            // decide qué controlador atiende
app.UseAuthentication();     // ¿quién eres? (lee la cookie)
app.UseAuthorization();      // ¿puedes entrar? (revisa [Authorize])
app.MapStaticAssets();       // sirve CSS, JS e imágenes de wwwroot
app.MapOpenApi();            // publica /openapi/v1.json
app.MapControllers();        // activa las rutas de la API ([Route("api/...")])
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");  // rutas MVC normales
```

**El orden importa.** Primero se averigua quién eres (`UseAuthentication`) y después si puedes pasar (`UseAuthorization`). Al revés no funcionaría.

El patrón `{controller=Home}/{action=Index}/{id?}` significa:

| URL | Controlador | Método | id |
| --- | --- | --- | --- |
| `/` | Home | Index | — |
| `/Transactions` | Transactions | Index | — |
| `/Transactions/Edit/5` | Transactions | Edit | 5 |

```csharp
using (var scope = app.Services.CreateScope())
{
    await DbInitializer.InitializeAsync(scope.ServiceProvider, app.Configuration);
}
app.Run();
```
Antes de abrir la puerta, prepara la base de datos (sección 8.5). `app.Run()` deja el servidor escuchando para siempre.

---

## 8. La base de datos

### 8.1 Las tablas

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : tiene
    AspNetRoles ||--o{ AspNetUserRoles : asigna
    AspNetUsers ||--o{ Categories : "crea (personales)"
    AspNetUsers ||--o{ Transactions : registra
    AspNetUsers ||--o{ Budgets : define
    Categories ||--o{ Transactions : clasifica
    Categories ||--o{ Budgets : limita
```

Léelo así: "un usuario **registra muchos** movimientos", "una categoría **clasifica muchos** movimientos".

| Tabla | Clase C# | Qué guarda | Columnas importantes |
| --- | --- | --- | --- |
| `AspNetUsers` | `ApplicationUser` | Las cuentas | Id, FullName, Email, PasswordHash, IsActive, CreatedAt |
| `AspNetRoles` | `IdentityRole` | Los roles | Id, Name (`User` o `Admin`) |
| `AspNetUserRoles` | — | Qué usuario tiene qué rol | UserId, RoleId |
| `Categories` | `Category` | Las categorías | Name, Type, IsGlobal, UserId, IsActive |
| `Transactions` | `Transaction` | Ingresos y gastos | UserId, CategoryId, Type, Amount, Date, Description |
| `Budgets` | `Budget` | Presupuestos | UserId, CategoryId, LimitAmount, StartDate, EndDate |

Las tablas `AspNet...` las crea **Identity** automáticamente. Nosotros solo agregamos campos a `ApplicationUser`:

```csharp
public class ApplicationUser : IdentityUser   // "hereda" todo lo de Identity
{
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;          // false = desactivado
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

**Categorías generales vs personales:**

- **Generales** (`IsGlobal = true`, `UserId = null`): las crea el sistema y las ven todos. Ej: Salario, Alimentación.
- **Personales** (`IsGlobal = false`, `UserId = <tu id>`): las creas tú y solo las ves tú.

**`Type`** siempre es `"Income"` (ingreso) o `"Expense"` (gasto).

### 8.2 Entity Framework Core: el traductor

Sin EF Core tendrías que escribir SQL a mano:

```sql
SELECT * FROM "Transactions" WHERE "UserId" = 'abc' ORDER BY "Date" DESC;
```

Con EF Core escribes C#:

```csharp
_db.Transactions
    .Where(t => t.UserId == UserId)
    .OrderByDescending(t => t.Date)
    .ToListAsync();
```

y él genera el SQL. El "puente" es `Data/ApplicationDbContext.cs`:

```csharp
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Category> Categories { get; set; }       // tabla Categories
    public DbSet<Transaction> Transactions { get; set; }  // tabla Transactions
    public DbSet<Budget> Budgets { get; set; }            // tabla Budgets
```

Cada `DbSet` es una tabla. En `OnModelCreating` se dan reglas extra:

```csharp
entity.Property(t => t.Amount).HasPrecision(18, 2);
// Dinero con 2 decimales exactos. Nunca usar float/double para plata (RNF-09).

entity.HasOne(t => t.Category)
    .WithMany(c => c.Transactions)
    .HasForeignKey(t => t.CategoryId)
    .OnDelete(DeleteBehavior.Restrict);
// Un movimiento tiene UNA categoría; una categoría tiene MUCHOS movimientos.
// Restrict: la base de datos NO deja borrar una categoría que tiene movimientos (RN-09).

entity.HasIndex(t => t.UserId);
// Un "índice" es como el índice de un libro: hace más rápido buscar por usuario.
```

### 8.3 LINQ: preguntarle cosas a la base

**LINQ** es la forma de hacer consultas en C#. Las palabras más usadas:

| LINQ | Significa | SQL equivalente |
| --- | --- | --- |
| `.Where(t => ...)` | filtrar | `WHERE` |
| `.OrderBy(...)` / `.OrderByDescending(...)` | ordenar | `ORDER BY` |
| `.Select(t => new ...)` | elegir qué columnas devolver | `SELECT columnas` |
| `.Include(t => t.Category)` | traer también la categoría relacionada | `JOIN` |
| `.GroupBy(...)` | agrupar | `GROUP BY` |
| `.Sum(...)`, `.Count()`, `.Any()` | sumar, contar, ¿existe alguno? | `SUM`, `COUNT`, `EXISTS` |
| `.Take(5)` | solo los primeros 5 | `LIMIT 5` |
| `.ToListAsync()` | **ejecutar** y traer la lista | (aquí se manda a la base) |
| `.AsNoTracking()` | "solo voy a leer, no a modificar" (más rápido) | — |

`t => t.UserId == UserId` es una **lambda**: una mini-función. Léela como "para cada movimiento `t`, quédate con los que su `UserId` sea igual al mío".

**La consulta LINQ estrella del proyecto** (en `Services/DashboardService.cs`): totales por mes para los reportes.

```csharp
var monthly = await periodQuery                       // movimientos del usuario en el rango
    .GroupBy(t => new { t.Date.Year, t.Date.Month })  // agrúpalos por año y mes
    .Select(g => new
    {
        g.Key.Year,
        g.Key.Month,
        Income   = g.Where(t => t.Type == "Income").Sum(t => t.Amount),   // suma ingresos del mes
        Expenses = g.Where(t => t.Type == "Expense").Sum(t => t.Amount)   // suma gastos del mes
    })
    .OrderBy(m => m.Year).ThenBy(m => m.Month)        // de enero a diciembre
    .ToListAsync();
```

Lo bueno: EF Core lo convierte en **una sola consulta SQL con `GROUP BY`**. La base de datos hace la suma; no traemos miles de filas para sumarlas en C#.

### 8.4 Migraciones: el historial de la estructura

Cuando cambias una clase de `Models/` (por ejemplo, agregas `Budget`), la base de datos no se entera sola. Una **migración** es un archivo que dice "cómo pasar de la estructura vieja a la nueva".

```bash
dotnet ef migrations add AddBudgets   # crea el archivo de migración comparando el modelo con el anterior
dotnet ef database update             # aplica las migraciones pendientes a la base
```

Nuestras migraciones (carpeta `Migrations/`):

| Migración | Qué hizo |
| --- | --- |
| `InitialCreate` | Creó las tablas de Identity, categorías y movimientos |
| `ChangeTransactionDateToTimestamp` | Cambió el tipo de la fecha a `timestamp without time zone` porque PostgreSQL daba error con fechas sin zona horaria |
| `AddBudgets` | Creó la tabla de presupuestos |

Cada migración tiene un método `Up` (aplicar el cambio) y `Down` (deshacerlo). El archivo `ApplicationDbContextModelSnapshot.cs` es la "foto" actual del modelo; EF Core lo usa para saber qué cambió la próxima vez.

**Regla:** nunca edites una migración que ya se aplicó; crea una nueva.

### 8.5 DbInitializer: preparar la base al arrancar

`Data/DbInitializer.cs` se ejecuta cada vez que la app enciende:

1. `db.Database.MigrateAsync()` → aplica migraciones pendientes (por eso en Azure no hay que correr `dotnet ef` a mano).
2. Crea los roles `User` y `Admin` si no existen.
3. Si están configurados `Admin:Email` y `Admin:Password`, crea esa cuenta y le da el rol `Admin`.
4. Si no hay categorías generales, crea las 11 iniciales (3 de ingreso, 8 de gasto).

Todo usa "si no existe, créalo", así que correrlo muchas veces no duplica nada.

---

## 9. Login, roles y seguridad

### 9.1 ¿Cómo sabe el servidor quién eres? La cookie

1. Inicias sesión con correo y contraseña.
2. Si son correctos, el servidor te entrega una **cookie**: una "manilla de discoteca" cifrada que el navegador guarda.
3. En cada petición siguiente, el navegador muestra la manilla automáticamente.
4. `UseAuthentication()` la lee y sabe quién eres, sin volver a pedir contraseña.

La cookie es `HttpOnly`: JavaScript no la puede leer, así un script malicioso no la puede robar.

### 9.2 Registro (`AccountController.Register`)

```csharp
var user = new ApplicationUser { UserName = model.Email, Email = model.Email, FullName = ... };
var result = await _userManager.CreateAsync(user, model.Password);   // guarda el HASH de la contraseña
await _userManager.AddToRoleAsync(user, DbInitializer.UserRole);     // todo registro público = rol User
await _signInManager.SignInAsync(user, isPersistent: false);         // inicia sesión de una vez
```

**¿Qué es un hash?** Una "licuadora" de un solo sentido: `"Prueba1234"` → `"AQAAAAIAAYagAAAAE..."`. No se puede volver atrás. Al iniciar sesión, se licúa lo que escribiste y se compara con lo guardado. Así, **ni siquiera nosotros podemos ver tu contraseña** (RNF-02). Identity usa el algoritmo PBKDF2.

### 9.3 Inicio de sesión (`AccountController.Login`)

Lo que hace, en orden:

1. Busca el usuario por correo.
2. Si existe pero está **desactivado** (`IsActive == false`) → "Tu cuenta está desactivada" (RN-10).
3. Revisa la contraseña con `PasswordSignInAsync(..., lockoutOnFailure: true)`. Si fallas varias veces seguidas, **bloquea la cuenta unos minutos** (contra ataques de adivinar contraseñas).
4. Si todo está bien y venías de otra página (`returnUrl`), te devuelve ahí, **pero solo si es una dirección de nuestra propia app** (`Url.IsLocalUrl`), para que nadie te mande a un sitio falso.
5. Si el correo no existe **o** la contraseña está mal, muestra el **mismo** mensaje: "Correo o contraseña incorrectos". Así nadie puede averiguar qué correos están registrados.

### 9.4 Roles y protección de rutas

| Atributo | Dónde | Efecto |
| --- | --- | --- |
| `[Authorize]` | Transactions, Categories, Budgets, Reports, API | Sin sesión → al login (o 401 en la API) |
| `[Authorize(Roles = "Admin")]` | UsersController | Sin rol Admin → "Acceso denegado" (o 403) |

**Lo importante:** el menú esconde "Usuarios" a quien no es admin (`@if (User.IsInRole("Admin"))` en `_Layout.cshtml`), pero **esconder no es proteger**. La protección real es el atributo en el **servidor**: aunque un usuario normal escriba `/Users` en la barra de direcciones, el servidor lo rechaza. Eso es justo lo que pide el profesor demostrar.

### 9.5 "Cada quien ve lo suyo" (RF-20)

Todas las consultas filtran por el usuario de la sesión:

```csharp
private Task<Transaction?> FindOwnTransactionAsync(int id)
{
    return _db.Transactions
        .FirstOrDefaultAsync(t => t.Id == id && t.UserId == UserId);
}
```

Si Ana intenta abrir `/Transactions/Edit/8` y el movimiento 8 es de Luis, la consulta no encuentra nada → **404**. Ni siquiera le decimos "existe pero no es tuyo".

### 9.6 Token antifalsificación (CSRF)

**El ataque:** estás logueado en FinanzApp. Entras a una página maliciosa que tiene un formulario escondido que envía "elimina el movimiento 5" a FinanzApp. Como tu navegador manda la cookie automáticamente, ¡funcionaría!

**La defensa:** cada formulario de nuestra página lleva un **token secreto** escondido (Razor lo agrega solo con `<form method="post">`). El servidor lo revisa con `[ValidateAntiForgeryToken]`. La página maliciosa no conoce el token → la petición se rechaza.

En la API pasa lo mismo: `fetch` envía el token en el encabezado `RequestVerificationToken` y el controlador tiene `[AutoValidateAntiforgeryToken]`.

### 9.7 Desactivar usuarios y cerrar sesiones

Cuando el admin desactiva a alguien (`UsersController.ToggleActive`):

```csharp
user.IsActive = !user.IsActive;
await _userManager.UpdateAsync(user);
await _userManager.UpdateSecurityStampAsync(user);  // cambia el "sello de seguridad"
```

El **sello de seguridad** es como cambiar la cerradura. Como en `Program.cs` configuramos revisarlo cada minuto, la cookie vieja de ese usuario deja de servir en menos de 1 minuto. Además:

- El admin **no puede desactivarse a sí mismo** ni quitarse su propio rol de Admin (para no quedar sin administradores).
- No existe "eliminar usuario": solo desactivar, para **conservar el historial** (RN-11).

### 9.8 Resumen de seguridad

| Amenaza | Defensa |
| --- | --- |
| Roban la base de datos y leen contraseñas | Solo hay hashes (Identity) |
| Adivinar contraseñas probando muchas | Bloqueo tras varios intentos |
| Averiguar qué correos existen | Mismo mensaje de error siempre |
| Entrar a rutas sin permiso escribiendo la URL | `[Authorize]` en el servidor |
| Ver datos de otro usuario cambiando el id | Filtro por `UserId` en todas las consultas → 404 |
| Formularios falsos desde otro sitio (CSRF) | Token antifalsificación |
| Robar la cookie con JavaScript | Cookie `HttpOnly` |
| Redirigir a un sitio falso después del login | `Url.IsLocalUrl` |
| Contraseñas de la base en GitHub | User Secrets, `.env` y variables de Azure; `.gitignore` |

---

## 10. Cada pantalla y su código

Regla para encontrar el código de cualquier pantalla: **URL `/Algo/Accion` → `Controllers/AlgoController.cs`, método `Accion` → `Views/Algo/Accion.cshtml`.**

### 10.1 La plantilla común: `Views/Shared/_Layout.cshtml`

Es el "marco" de todas las páginas: menú de arriba, mensajes verdes/rojos (`TempData`) y pie de página. Donde dice `@RenderBody()` se inserta el contenido de cada pantalla. `Views/_ViewStart.cshtml` le dice a todas las vistas que usen este layout.

`Views/_ViewImports.cshtml` activa los **Tag Helpers** (`asp-for`, `asp-action`...) en todas las vistas.

### 10.2 Vistas parciales (pedazos reutilizables)

| Parcial | Qué es | Dónde se usa |
| --- | --- | --- |
| `_TransactionForm.cshtml` | El formulario de movimiento | Crear **y** Editar (mismo formulario, no se repite código) |
| `_TransactionRow.cshtml` | Una fila de movimiento | Dashboard, movimientos recientes |
| `_BudgetProgress.cshtml` | La barra de progreso de un presupuesto | Dashboard y Presupuestos |
| `_ValidationScriptsPartial.cshtml` | Carga jQuery Validation | Todas las páginas con formulario |

Se usan así: `<partial name="_TransactionForm" model="Model" />`.

### 10.3 Pantalla por pantalla

| Pantalla | URL | Controlador → método | Qué hace |
| --- | --- | --- | --- |
| Bienvenida | `/` sin sesión | `HomeController.Index` → vista `Landing` | Presentación para visitantes |
| Dashboard | `/` con sesión | `HomeController.Index` + `DashboardService` | Saldo, totales, dona de gastos del mes, presupuestos activos, últimos 5 movimientos |
| Registro | `/Account/Register` | `AccountController.Register` | Crear cuenta |
| Login | `/Account/Login` | `AccountController.Login` | Iniciar sesión |
| Movimientos | `/Transactions` | `TransactionsController.Index` | Lista con filtros, totales, registro rápido y eliminar (con fetch) |
| Nuevo / Editar | `/Transactions/Create`, `/Transactions/Edit/5` | `Create`, `Edit` | Formulario validado |
| Categorías | `/Categories` | `CategoriesController` | Crear, activar/desactivar, eliminar las personales |
| Presupuestos | `/Budgets` | `BudgetsController` + `BudgetService` | Crear, eliminar, ver progreso |
| Reportes | `/Reports` | `ReportsController` + `DashboardService` | Barras por mes + tabla por categoría (por defecto últimos 6 meses) |
| Usuarios | `/Users` | `UsersController` (solo Admin) | Listar, crear, editar, activar/desactivar |
| Acceso denegado | `/Account/AccessDenied` | `AccountController.AccessDenied` | Aviso de "no tienes permiso" |
| Error | `/Home/Error` | `HomeController.Error` | Página de error amable en producción |
| No encontrado (404) | Cualquier ruta que no existe | `HomeController.Status` → vista `NotFound` | "No encontramos lo que buscas" + botón al inicio |

### 10.4 Detalles que vale la pena saber

**Filtros de movimientos.** El formulario de filtros usa `method="get"`, así los filtros quedan en la URL (`/Transactions?Type=Expense&CategoryId=4`). El controlador va agregando `.Where(...)` solo si cada filtro viene lleno. En el filtro "Hasta" se suma un día (`AddDays(1)`) para incluir todo el último día.

**Categorías según el tipo.** En el formulario de movimiento, si eliges "Ingreso" solo ves categorías de ingreso. Lo hace `wwwroot/js/site.js` usando el atributo `data-type` de cada opción. (Y el servidor lo vuelve a revisar, por si acaso.)

**Categorías.** Solo puedes borrar una categoría personal **sin** movimientos ni presupuestos (RN-09). Si tiene, te sugiere desactivarla: una categoría inactiva no aparece al crear movimientos nuevos, pero los viejos la conservan. No se permiten nombres repetidos.

**Gráficos.** En el dashboard, la vista convierte datos de C# a JavaScript con `@Json.Serialize(...)` y se los pasa a Chart.js:

```javascript
const labels = @Json.Serialize(Model.ExpensesByCategory.Select(c => c.CategoryName));
const values = @Json.Serialize(Model.ExpensesByCategory.Select(c => c.Total));
new Chart(document.getElementById("expensesChart"), { type: "doughnut", ... });
```

**Listas vacías.** Cada lista revisa `@if (Model.Count == 0)` y muestra un aviso con un botón ("Aún no tienes movimientos → Registrar movimiento") en lugar de una pantalla en blanco.

**Página 404.** En `Program.cs`:

```csharp
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    branch => branch.UseStatusCodePagesWithReExecute("/Home/Status/{0}"));
```

Traducción: "si una respuesta sale con código de error (404, 400...) y **sin contenido**, vuelve a ejecutar la petición en `/Home/Status/404` para mostrar una página bonita, conservando el código 404". Así, cuando un controlador hace `return NotFound();` (por ejemplo, al abrir un movimiento de otro usuario) o alguien escribe una dirección que no existe, ve la vista `Views/Shared/NotFound.cshtml`. Otros códigos muestran `StatusCode.cshtml`.

La API (`/api`) se **excluye** con `UseWhen`: allá `fetch` necesita el número limpio (401, 404), no una página HTML.

**Formato de plata.** En C#: `Amount.ToString("N0")` → `45.000`. En JavaScript: la función `formatMoney` de `site.js`.

---

## 11. Validación de formularios

El profesor pide validar **dos veces**: en el navegador y en el servidor.

### ¿Por qué dos veces?

- **Navegador:** para que el usuario vea el error **al instante**, sin esperar al servidor. Es comodidad.
- **Servidor:** porque la validación del navegador **se puede saltar** (desactivando JavaScript, editando el HTML con F12, o enviando la petición con otro programa). **La validación del servidor es la que protege de verdad.**

### Cómo funciona

**1. Las reglas se escriben UNA vez, en el ViewModel**, con atributos (DataAnnotations):

```csharp
public class TransactionFormViewModel
{
    [Required(ErrorMessage = "Selecciona el tipo.")]
    [RegularExpression("^(Income|Expense)$", ErrorMessage = "Tipo no válido.")]
    public string Type { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999",
        ErrorMessage = "El valor debe ser mayor a cero.")]           // RN-03
    public decimal Amount { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateTime Date { get; set; }

    [StringLength(250)]
    public string? Description { get; set; }
}
```

Otros ejemplos: `[EmailAddress]` (correo válido), `[MinLength(8)]` (contraseña), `[Compare(nameof(Password))]` (confirmar contraseña igual).

**2. En el navegador:** `asp-for` convierte esas reglas en atributos HTML (`data-val-range="El valor debe ser mayor a cero."`). La librería **jQuery Validation** (cargada con `_ValidationScriptsPartial`) los lee y muestra el error en el `<span asp-validation-for="Amount">` sin enviar nada.

**3. En el servidor:** ASP.NET revisa las mismas reglas y llena `ModelState`. Además, el controlador agrega reglas que solo el servidor puede saber (necesitan la base de datos):

```csharp
await ValidateCategoryAsync(model);  // ¿la categoría existe, está activa, es del tipo correcto y es mía?

// En presupuestos:
if (model.EndDate < model.StartDate)
    ModelState.AddModelError(nameof(model.EndDate), "La fecha final debe ser igual o posterior a la inicial.");
```

**4. Si hay errores**, el controlador hace `return View(model);`: devuelve **el mismo formulario con lo que el usuario escribió** y los mensajes de error. No se borra nada (esto lo pide el profesor).

### Cómo demostrarlo

1. Escribe valor `0` y presiona Guardar → el error aparece al instante (navegador).
2. Abre F12, borra el atributo `min` y los `data-val` del campo valor, o desactiva JavaScript, y vuelve a enviar → el **servidor** responde con el mismo error y el formulario conserva lo escrito.

---

## 12. Los servicios: dashboard, reportes y presupuestos

Los servicios tienen los **cálculos**, para que los controladores queden cortos y las vistas solo muestren.

### 12.1 `DashboardService`

**`GetForUserAsync(userId)`** arma todo el dashboard:

- **Saldo** = suma de ingresos − suma de gastos (RN-05). Las sumas se hacen en la base de datos con `SumAsync`.
  - Detalle: `SumAsync(t => (decimal?)t.Amount) ?? 0m`. El `(decimal?)` y el `?? 0m` evitan un error cuando el usuario no tiene ningún movimiento (la suma de "nada" es `null`, y la convertimos en 0).
- **Últimos 5 movimientos** con `.Take(5)`.
- **Gastos del mes por categoría** para la dona.
- **Presupuestos activos** (le pide a `BudgetService`).

**`GetReportAsync(userId, from, to)`** arma los reportes: la consulta por mes (sección 8.3) y totales por categoría con `GroupBy(t => new { t.Category!.Name, t.Type })`.

### 12.2 `BudgetService`

Calcula cuánto llevas gastado en cada presupuesto:

```csharp
Spent = _db.Transactions
    .Where(t => t.UserId == userId
        && t.Type == "Expense"
        && t.CategoryId == b.CategoryId       // misma categoría del presupuesto
        && t.Date >= b.StartDate               // dentro del periodo
        && t.Date < b.EndDate.AddDays(1))
    .Sum(t => (decimal?)t.Amount) ?? 0m
```

Esta subconsulta va **dentro** del `Select` de presupuestos, y EF Core lo convierte en **una sola consulta SQL** (no una por presupuesto).

El `BudgetStatusViewModel` calcula el resto:

```csharp
public decimal Remaining => LimitAmount - Spent;                       // cuánto queda
public int Percentage => (int)Math.Round(Spent * 100 / LimitAmount);  // % usado
public bool IsExceeded => Spent > LimitAmount;                         // rojo (RN-08)
public bool IsNearLimit => !IsExceeded && Percentage >= 80;            // amarillo
```

La vista parcial `_BudgetProgress` pinta la barra verde, amarilla o roja según esos valores.

---

## 13. La API y fetch

### 13.1 Los endpoints

Están en `Controllers/Api/`. Se diferencian de los controladores normales en que:

- Heredan de `ControllerBase` (no de `Controller`), porque **no tienen vistas**.
- Tienen `[ApiController]`: valida los datos solo y, si están mal, responde 400 automáticamente.
- Tienen `[Route("api/transactions")]`: la ruta se escribe a mano.
- Devuelven objetos que se convierten en JSON (`Ok(result)`, `NotFound()`, `CreatedAtAction(...)`).

| Método | Ruta | Respuesta si sale bien | Errores posibles |
| --- | --- | --- | --- |
| GET | `/api/categories?type=Expense` | 200 + lista de categorías | 400 si el tipo no es válido |
| GET | `/api/transactions` | 200 + lista | 401 |
| GET | `/api/transactions/{id}` | 200 + un movimiento | 401, 404 |
| POST | `/api/transactions` | 201 + `{ "id": 8 }` | 400 (datos o token), 401 |
| PUT | `/api/transactions/{id}` | 204 | 400, 401, 404 |
| DELETE | `/api/transactions/{id}` | 204 | 400 (token), 401, 404 |

**Records como "fichas" de entrada y salida:**

```csharp
public record TransactionResponse(int Id, string Type, decimal Amount,
    DateTime Date, string Description, string Category);   // lo que la API devuelve

public record TransactionRequest(
    [Required] [RegularExpression("^(Income|Expense)$")] string Type,
    [Range(typeof(decimal), "0.01", "9999999999999999", ErrorMessage = "El valor debe ser mayor a cero.")] decimal Amount,
    ...);                                                   // lo que la API recibe, con validaciones
```

¿Por qué no devolver directamente la clase `Transaction`? Porque tiene cosas que no queremos exponer (el `UserId`, el objeto `User` completo...). El record devuelve **solo lo necesario**.

**OpenAPI:** `builder.Services.AddOpenApi()` + `app.MapOpenApi()` generan automáticamente `/openapi/v1.json`, un archivo que describe todos los endpoints, qué reciben y qué devuelven. Es el "manual" de la API.

### 13.2 El frontend que la usa: `wwwroot/js/transactions-api.js`

Se carga solo en la página de Movimientos (`@section Scripts { ... }` al final de `Index.cshtml`). Hace dos cosas.

**A) Registro rápido** (botón "Registro rápido"):

1. Al abrirlo o cambiar el tipo, pide las categorías: `GET /api/categories?type=Expense`, y llena el `<select>`.
2. Al presionar Guardar:
   - `form.checkValidity()` → validación del navegador.
   - Envía `POST /api/transactions` con los datos en JSON.
   - Si sale bien → recarga la página para ver el nuevo movimiento.
   - Si falla → muestra el error en una caja roja.

**B) Eliminar sin recargar:**

1. Intercepta el formulario "Eliminar" (`event.preventDefault()` = "no hagas lo normal").
2. Pregunta "¿Eliminar este movimiento?".
3. Envía `DELETE /api/transactions/{id}`.
4. Si sale bien → quita la fila de la tabla y **recalcula los totales en el navegador** leyendo los atributos `data-type` y `data-amount` de las filas que quedan.

### 13.3 La función `apiFetch`: el manejo de errores

Todas las llamadas pasan por una sola función que se encarga de los errores:

```javascript
async function apiFetch(url, options = {}) {
    // 1. Encabezados: aceptamos JSON y mandamos el token antifalsificación
    headers["RequestVerificationToken"] = tokenInput.value;

    // 2. Si ni siquiera hay conexión, fetch lanza un error
    try {
        response = await fetch(url, { ...options, headers, credentials: "same-origin" });
    } catch {
        throw new Error("No hay conexión con el servidor...");
    }

    // 3. Si salió bien (código 200-299), devolver los datos
    if (response.ok) return response.status === 204 ? null : response.json();

    // 4. Si no, traducir el código a un mensaje para humanos
    401 → manda al login
    403 → "No tienes permiso para hacer esta operación."
    404 → "El movimiento no existe o no te pertenece."
    400 → lee los errores de validación que mandó el servidor
    otro → "Ocurrió un error en el servidor (500)..."
}
```

Palabras clave:

- **`async` / `await`:** `fetch` tarda (va hasta el servidor y vuelve). `await` significa "espera aquí la respuesta sin congelar la página".
- **`credentials: "same-origin"`:** manda la cookie de sesión, así la API sabe quién eres.
- **`try` / `catch`:** "intenta esto; si explota, haz esto otro".
- **`throw new Error(...)`:** lanza el error hacia arriba, donde el `catch` lo muestra en pantalla.

**¿De dónde sale el token?** La vista tiene `@Html.AntiForgeryToken()`, que crea un `<input type="hidden" name="__RequestVerificationToken">`. El JavaScript lo lee de ahí.

**¿Cómo lee los errores 400?** Cuando `[ApiController]` encuentra datos malos, responde algo así:

```json
{ "status": 400, "errors": { "Amount": ["El valor debe ser mayor a cero."] } }
```

`readValidationErrors` toma todos los mensajes de `errors` y los junta en un texto.

### 13.4 Por qué la API responde 401 y no redirige al login

Sin el cambio en `Program.cs`, si la sesión expira, la API respondería "302, ve al login", `fetch` seguiría la redirección y recibiría **una página HTML de login** en vez de JSON. El código se confundiría. Con `OnRedirectToLogin`, las rutas que empiezan por `/api` responden simplemente **401**, y `apiFetch` sabe qué hacer.

---

## 14. Configuración, secretos y Azure

### 14.1 ¿Dónde lee la configuración la app?

ASP.NET junta la configuración de varios lugares, y **el último gana**:

1. `appsettings.json` (general, se sube a Git, **sin secretos**)
2. `appsettings.Development.json` (solo en desarrollo)
3. **User Secrets** (solo en desarrollo, en tu computador, fuera del proyecto)
4. **Variables de entorno** (en Azure: "Configuración de la aplicación")

El código siempre pide lo mismo: `GetConnectionString("DefaultConnection")`. Lo que cambia es **de dónde** sale el valor según el entorno.

**El nombre con `:` o `__`:** en User Secrets se escribe `ConnectionStrings:DefaultConnection`; en variables de entorno los `:` no se permiten, así que se escribe `ConnectionStrings__DefaultConnection` (dos guiones bajos). Es lo mismo.

### 14.2 Local vs producción

| | Local (tu computador) | Producción (Azure) |
| --- | --- | --- |
| Entorno | `Development` | `Production` |
| Dirección | `http://localhost:5100` | `https://<app>.azurewebsites.net` |
| Base de datos | PostgreSQL en Docker | Azure Database for PostgreSQL |
| Cadena de conexión | User Secrets | Configuración de la aplicación en Azure |
| Si algo explota | Página de error detallada (para programadores) | Página de error amable (`/Home/Error`) |
| Publicación | `dotnet run` | Automática desde GitHub al integrar a `main` |

### 14.3 Lo que NUNCA va a GitHub

`.gitignore` excluye `bin/`, `obj/`, `.env`, archivos de editores. Los User Secrets ni siquiera están en la carpeta. `appsettings.example.json` y `.env.example` solo tienen **nombres** de variables, sin valores, para que otra persona sepa qué configurar.

**Si se sube una contraseña por error:** hay que **cambiarla de inmediato**. Borrar el commit no basta, porque queda en el historial de Git.

### 14.4 Azure (cómo se publica)

- **Azure App Service:** un computador en la nube de Microsoft que ejecuta nuestra app 24/7 con una dirección pública.
- **Azure Database for PostgreSQL:** la base de datos en la nube.
- **GitHub Actions:** un robot de GitHub que, cada vez que se integra algo a `main`, compila el proyecto y lo sube a Azure automáticamente (**despliegue continuo**).
- Las migraciones se aplican solas al arrancar (gracias a `DbInitializer`).

---

## 15. Preparar la sustentación

### 15.1 Qué mostrar (en este orden)

**Parte no técnica (para alguien que no programa):**

1. **Problema:** la gente anota sus gastos en papel o en la cabeza y no sabe cuánto le queda.
2. **Solución:** FinanzApp suma sola, clasifica, avisa con presupuestos y muestra gráficos.
3. **Demo de cada rol** en la dirección pública:
   - Usuario: registrar un gasto → verlo en Movimientos → ver el saldo y la dona en el dashboard → crear presupuesto → ver la alerta.
   - Admin: ver usuarios → desactivar uno → mostrar que ya no puede entrar.
4. **Lo que quedó fuera:** eliminar usuarios (se cambió por desactivar para conservar el historial).

**Parte técnica (para programadores):**

1. **Validación:** valor 0 → error en el navegador; saltarse el navegador (F12) → error del servidor sin perder lo escrito.
2. **Roles:** con un usuario normal, escribir `/Users` en la barra → "Acceso denegado".
3. **Base de datos:** por qué PostgreSQL, el diagrama de tablas, las migraciones, la consulta LINQ `GroupBy` por mes.
4. **API:** mostrar `/openapi/v1.json`; en Movimientos, F12 → pestaña **Red (Network)** → hacer un registro rápido y eliminar → ver las peticiones POST y DELETE con su código.
5. **Publicación:** GitHub Actions y la tabla local vs producción.
6. **Git:** ramas, Pull Requests y aportes de cada uno.

> Recuerda: **no se puede mostrar el README ni `definicion.md` en pantalla.** Solo diapositivas, la demo, GitHub y, si preguntan, el código.

### 15.2 Preguntas probables y respuestas cortas

**¿Qué es MVC y por qué lo usan?**
Separar el código en Modelos (datos), Vistas (pantallas) y Controladores (reciben peticiones y deciden). Así cada parte tiene una sola tarea y es fácil de cambiar. Además, los cálculos están en Servicios.

**¿Qué es la inyección de dependencias?**
El controlador no crea sus herramientas, las pide en el constructor y ASP.NET se las entrega. Las registramos en `Program.cs` con `AddScoped`.

**¿Por qué PostgreSQL?**
Es gratis, de código abierto, funciona bien con EF Core mediante Npgsql, se corre fácil en Docker y Azure tiene un servicio administrado.

**¿Qué es una migración?**
Un archivo que describe un cambio en la estructura de la base. Se crea con `dotnet ef migrations add` y se aplica con `dotnet ef database update`. Nosotros también las aplicamos al arrancar.

**¿Cómo se guardan las contraseñas?**
Como hash con Identity (PBKDF2). No se pueden revertir. Ni nosotros podemos verlas.

**¿Qué pasa si un usuario normal escribe `/Users`?**
El atributo `[Authorize(Roles = "Admin")]` lo bloquea en el servidor y lo manda a "Acceso denegado". Esconder el menú no es suficiente; la protección está en el servidor.

**¿Cómo evitan que un usuario vea los datos de otro?**
Todas las consultas filtran por el `UserId` de la sesión. Si alguien pide un id ajeno, no se encuentra y responde 404.

**¿Por qué validar en el servidor si ya se valida en el navegador?**
Porque la del navegador se puede saltar. La del navegador es comodidad; la del servidor es seguridad.

**¿Qué es el token antifalsificación?**
Un valor secreto en cada formulario (y en el encabezado de `fetch`). Evita que otra página envíe formularios a nuestro nombre usando nuestra cookie (ataque CSRF).

**¿Cómo consume el frontend la API?**
Con `fetch` en `transactions-api.js`: GET de categorías, POST para registrar y DELETE para eliminar. La función `apiFetch` maneja los errores: sin conexión, 400, 401, 403, 404 y 500.

**¿Por qué la API responde 401 en vez de mandar al login?**
Porque `fetch` espera JSON. Si lo redirigimos, recibiría una página HTML. Lo configuramos en `Program.cs` con `OnRedirectToLogin`.

**¿Qué es `AsNoTracking()`?**
Le dice a EF Core que solo vamos a leer, así no guarda copia para detectar cambios. Es más rápido.

**¿Por qué `decimal` para el dinero?**
`float` y `double` tienen errores de redondeo (0.1 + 0.2 ≠ 0.3). `decimal` es exacto. En la base es `numeric(18,2)`.

**¿Dónde está la cadena de conexión?**
En local en User Secrets; en Azure en la Configuración de la aplicación. Nunca en el repositorio.

**¿Qué pasa si borran una categoría con movimientos?**
No se puede (RN-09): el controlador lo revisa y la base de datos tiene `DeleteBehavior.Restrict`. Se puede desactivar.

**¿Qué pasa cuando el admin desactiva a alguien con sesión abierta?**
Se cambia su sello de seguridad y como se revisa cada minuto, su sesión se cierra en menos de 1 minuto.

**¿Qué es `TempData`?**
Una notita que sobrevive a una redirección. La usamos para los mensajes verdes y rojos después de guardar.

**¿Qué es una vista parcial?**
Un pedazo de vista reutilizable, como `_TransactionForm` que usan Crear y Editar.

---

## 16. Glosario

| Palabra | Significado sencillo |
| --- | --- |
| **API** | Puerta del servidor que responde datos (JSON) en vez de páginas |
| **async / await** | Forma de esperar algo lento (base de datos, red) sin bloquear todo |
| **Atributo** (`[Authorize]`) | Etiqueta encima de una clase o método que le agrega un comportamiento |
| **Cadena de conexión** | La "dirección + llave" para entrar a la base de datos |
| **Claim** | Un dato sobre el usuario guardado en la cookie (su id, su rol) |
| **Cookie** | Archivito que el navegador guarda y envía en cada petición; aquí, la "manilla" de sesión |
| **CRUD** | Crear, Leer, Actualizar, Borrar (Create, Read, Update, Delete) |
| **CSRF** | Ataque donde otra página envía formularios a tu nombre |
| **DbContext** | La clase que representa la base de datos en C# |
| **DbSet** | Una tabla dentro del DbContext |
| **Docker** | Programa que corre otros programas en contenedores aislados |
| **Endpoint** | Una dirección concreta de la API (ej. `DELETE /api/transactions/5`) |
| **Entidad** | Una clase que se guarda como tabla (Transaction, Category...) |
| **fetch** | Función de JavaScript para hacer peticiones sin recargar la página |
| **Hash** | Transformación de un solo sentido; así se guardan las contraseñas |
| **HTTP** | El "idioma" con que hablan navegador y servidor |
| **Identity** | El sistema de usuarios, contraseñas y roles de ASP.NET |
| **Índice** | Estructura que acelera las búsquedas en una tabla |
| **Inyección de dependencias** | Recibir las piezas que necesitas en vez de crearlas tú |
| **JSON** | Formato de texto para datos: `{ "clave": valor }` |
| **Lambda** | Mini-función: `t => t.Amount > 0` |
| **Layout** | Plantilla común de todas las páginas |
| **LINQ** | Forma de hacer consultas en C# (`Where`, `Select`, `GroupBy`...) |
| **Middleware** | Cada "portero" por el que pasa una petición en `Program.cs` |
| **Migración** | Archivo con un cambio en la estructura de la base de datos |
| **Model binding** | ASP.NET llena solo un objeto C# con los datos del formulario |
| **ModelState** | Donde ASP.NET guarda si los datos recibidos son válidos y sus errores |
| **OpenAPI** | Estándar para describir una API; genera `/openapi/v1.json` |
| **ORM** | Traductor entre objetos y tablas (EF Core es uno) |
| **Rol** | Grupo de permisos (`User`, `Admin`) |
| **Ruta** | La parte de la URL que dice qué quieres (`/Transactions/Edit/5`) |
| **SDK** | El kit de herramientas para compilar y ejecutar .NET |
| **Servicio** | Clase con lógica de negocio (cálculos) que se inyecta |
| **SQL** | El idioma de las bases de datos relacionales |
| **Tag Helper** | Atributos `asp-...` que Razor convierte en HTML correcto |
| **TempData** | Mensaje que sobrevive a una redirección |
| **User Secrets** | Archivo de secretos en tu computador, fuera del proyecto |
| **ViewModel** | Clase con exactamente los datos que necesita una pantalla o formulario |
| **Vista parcial** | Pedazo de vista reutilizable |
