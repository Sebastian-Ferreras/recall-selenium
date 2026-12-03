<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="frontend/assets/logo-horizontal-dark.svg">
  <img src="frontend/assets/logo-horizontal.svg" alt="Recall" width="320">
</picture>

**Flashcards para organizar y repasar tus tarjetas de estudio por mazos.**

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-SQLite-003B57?logo=sqlite&logoColor=white)
![Tailwind CSS](https://img.shields.io/badge/Tailwind%20CSS-CDN-06B6D4?logo=tailwindcss&logoColor=white)
![JavaScript](https://img.shields.io/badge/JavaScript-m%C3%B3dulos%20ES-F7DF1E?logo=javascript&logoColor=black)
![Git Flow](https://img.shields.io/badge/Git%20Flow-main%20%C2%B7%20qa%20%C2%B7%20dev-F05032?logo=git&logoColor=white)

[Inicio rápido](#inicio-rápido) · [Endpoints](#endpoints) · [Datos de prueba](#datos-de-prueba) · [Pruebas E2E](#pruebas-e2e) · [Flujo de Git](#flujo-de-git)

</div>

---

## Índice

1. [Funcionalidades](#funcionalidades)
2. [Stack](#stack)
3. [Inicio rápido](#inicio-rápido)
4. [Endpoints](#endpoints)
5. [Datos de prueba](#datos-de-prueba)
6. [Pruebas E2E](#pruebas-e2e)
7. [Arquitectura](#arquitectura)
8. [Estructura del proyecto](#estructura-del-proyecto)
9. [Frontend por separado](#frontend-por-separado)
10. [Flujo de Git](#flujo-de-git)

---

## Funcionalidades

| Pantalla | Ruta | Qué se puede hacer |
|---|---|---|
| **Registro** | `/register.html` | Crear una cuenta con usuario y contraseña; al registrarse se inicia sesión |
| **Inicio de sesión** | `/login.html` | Entrar con usuario y contraseña; sin sesión, las demás pantallas redirigen aquí |
| **Mazos** | `/` | Crear, editar y borrar mazos con confirmación, buscar por nombre o descripción y ordenar por recientes, nombre o cantidad de tarjetas |
| **Tarjetas** | `/deck.html?id=1` | Crear, editar y borrar tarjetas, voltearlas para ver la respuesta, buscar, ordenar y editar el mazo desde la misma pantalla |
| **Repaso** | `/study.html?id=1` | Tarjetas en orden aleatorio, voltear cada una y marcarla como sabida o fallada, ver el resultado y repetir el repaso completo o solo las falladas |

Además:

- **Mazos privados:** cada usuario ve y modifica solo sus mazos y tarjetas; los de otro usuario responden como si no existieran (`404`)
- **Sesión:** el menú de la cabecera muestra el usuario y permite cerrar sesión; el token vive en `sessionStorage`, así que se pierde al cerrar la pestaña
- **Teclado en el repaso:** `Espacio` voltea la tarjeta, `1` la marca como no sabida y `2` como sabida
- **Modo claro y oscuro:** sigue el del sistema y se recuerda entre visitas
- **Estados completos:** carga, error con reintento, vacío y sin resultados en cada pantalla
- **Animaciones:** giro de las tarjetas y transición al cambiar de página, que respetan `prefers-reduced-motion`

> El resultado del repaso se calcula en el navegador y no se guarda.

## Stack

| Capa | Tecnología |
|---|---|
| Backend | ASP.NET Core Web API (.NET 10) |
| Acceso a datos | Entity Framework Core con migraciones |
| Base de datos | SQLite |
| Autenticación | Tokens JWT (HS256, 8 horas) y contraseñas con bcrypt (factor de trabajo 12) |
| Documentación de la API | Swagger (`/swagger`) |
| Frontend | HTML, JavaScript (módulos ES) y Tailwind CSS por CDN, sin framework ni paso de build |

El CDN de Tailwind compila los estilos en el navegador; para producción se usaría su CLI.

## Inicio rápido

**Requisitos:** [.NET 10 SDK](https://dotnet.microsoft.com/download), versión 10.0.100 o superior (cualquier 10.0.x sirve; .NET 9 o anterior no). No hace falta instalar nada más: la base de datos se crea sola y el frontend no tiene dependencias.

```powershell
git clone https://github.com/Sebastian-Ferreras/recall-selenium.git
cd recall-selenium/backend
dotnet run --project Recall.Api
```

La app queda en **http://localhost:5080** y Swagger en **http://localhost:5080/swagger**. La API sirve el frontend como archivos estáticos desde la carpeta `frontend/`, configurada en `Frontend:Path` de `appsettings.json`, así que todo corre con un solo comando. La base SQLite (`recall.db`) se crea sola al iniciar, no hay que ejecutar nada más. Las peticiones de ejemplo para probar la API están en `http/` (extensión REST Client de VS Code). Cada archivo registra sus propios usuarios, así que se puede repetir sin borrar la base.

**Clave del token (`Jwt:Key`).** No está en el repositorio. Si no se configura, la API genera una aleatoria al iniciar y avisa en el log; funciona, pero las sesiones caducan cada vez que se reinicia la API y hay que volver a iniciar sesión. Para una clave fija (32 caracteres o más), define la variable de entorno antes de arrancar:

```powershell
$env:Jwt__Key = "una-clave-larga-de-al-menos-32-caracteres"
dotnet run --project Recall.Api
```

También puede ir en `backend/Recall.Api/appsettings.Development.json`, que git ignora.

## Endpoints

Todos cuelgan de `/api`. Los de mazos y tarjetas exigen el encabezado `Authorization: Bearer <token>`, y el usuario siempre sale del token. Los errores se devuelven como `application/problem+json`. Swagger (`/swagger`, solo en desarrollo) tiene un botón **Authorize** para pegar el token.

### Autenticación

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| `POST` | `/api/auth/register` | Crea la cuenta e inicia sesión | `201` con token, `400` datos inválidos, `409` usuario ya existe |
| `POST` | `/api/auth/login` | Inicia sesión | `200` con token, `400` datos inválidos, `401` usuario o contraseña incorrectos |

Cuerpo de ambos: `{ "userName": "...", "password": "..." }`. Respuesta con éxito: `{ "token": "...", "userName": "...", "expiresAt": "..." }`.

- Usuario de 3 a 50 caracteres y contraseña de 8 a 100 (el login solo comprueba el máximo)
- El usuario es único sin distinguir mayúsculas: `Maria` y `maria` son el mismo
- El `401` del login lleva el mismo mensaje si el usuario no existe o la contraseña es incorrecta

### Mazos

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| `GET` | `/api/decks` | Lista los mazos del usuario con su cantidad de tarjetas | `200`, `401` |
| `GET` | `/api/decks/{id}` | Obtiene un mazo | `200`, `401`, `404` |
| `POST` | `/api/decks` | Crea un mazo | `201`, `400`, `401` |
| `PUT` | `/api/decks/{id}` | Edita nombre y descripción | `200`, `400`, `401`, `404` |
| `DELETE` | `/api/decks/{id}` | Borra el mazo y sus tarjetas | `204`, `401`, `404` |

Cuerpo de `POST` y `PUT`: `{ "name": "...", "description": "..." }`, con nombre obligatorio de hasta 100 caracteres y descripción opcional de hasta 500.

### Tarjetas

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| `GET` | `/api/decks/{deckId}/cards` | Lista las tarjetas de un mazo | `200`, `401`, `404` |
| `GET` | `/api/decks/{deckId}/study` | Tarjetas del mazo en orden aleatorio para el repaso | `200`, `401`, `404` |
| `POST` | `/api/decks/{deckId}/cards` | Crea una tarjeta en el mazo | `201`, `400`, `401`, `404` |
| `GET` | `/api/cards/{id}` | Obtiene una tarjeta | `200`, `401`, `404` |
| `PUT` | `/api/cards/{id}` | Edita pregunta y respuesta | `200`, `400`, `401`, `404` |
| `DELETE` | `/api/cards/{id}` | Borra una tarjeta | `204`, `401`, `404` |

Cuerpo de `POST` y `PUT`: `{ "question": "...", "answer": "..." }`, ambos obligatorios, con hasta 500 y 1000 caracteres.

- Un mazo o tarjeta de otro usuario da `404`, igual que uno inexistente
- Los textos se recortan al guardar, y uno en blanco cuenta como vacío (`400`)

## Datos de prueba

Con la API corriendo, en otra terminal y desde la raíz del repositorio:

```powershell
.\scripts\seed.ps1
```

Registra al usuario de prueba **demo** (contraseña `demo12345`), o inicia sesión con él si ya existe, y le crea siete mazos con 50 tarjetas: **Git Flow de Recall**, **Funcionalidades de Recall** y **Stack tecnologico de Recall** (el propio proyecto), **Ingles basico**, **Capitales del mundo**, un mazo con textos largos y caracteres especiales, y un mazo vacío para ver ese estado. Inicia sesión en http://localhost:5080 con ese usuario para verlos.

- Si el usuario ya tiene mazos, el script se detiene; con `-Force` agrega los datos igualmente
- Otro usuario: `.\scripts\seed.ps1 -UserName ana -Password clave1234`
- Si la API corre en otro puerto: `.\scripts\seed.ps1 -BaseUrl http://localhost:5000`
- Si PowerShell bloquea la ejecución de scripts: `powershell -ExecutionPolicy Bypass -File .\scripts\seed.ps1`
- Para empezar de cero, detén la API y borra `backend/Recall.Api/recall.db`; al iniciar de nuevo se recrea vacía

## Pruebas E2E

Las pruebas de punta a punta están en `tests/Recall.E2E/`: una app de consola en C# que maneja el navegador con **Selenium WebDriver**. No usa frameworks de pruebas (xUnit, NUnit, MSTest) ni librerías de reporte; el ejecutor, las aserciones y las capturas están escritos a mano, y la única dependencia es el paquete `Selenium.WebDriver`.

**Requisitos:** el mismo .NET 10 SDK y **Google Chrome**, o **Brave** con `--browser brave`. El driver del navegador lo descarga solo Selenium Manager la primera vez, así que no hay que instalar ChromeDriver.

1. Levanta la app en una terminal, desde `backend/`:

   ```powershell
   dotnet run --project Recall.Api
   ```

2. En otra terminal, también desde `backend/`, ejecuta las pruebas:

   ```powershell
   dotnet run --project ../tests/Recall.E2E
   ```

Antes de abrir el navegador se comprueba que la app responda en `http://localhost:5080`; si no, la ejecución termina con el mensaje de cómo levantarla. Cada caso abre un navegador nuevo, registra su propio usuario con un nombre único y borra al final los mazos que creó, así que los casos no dependen del orden ni de datos previos y se pueden repetir sin limpiar la base.

### Casos

Hay 7 historias de usuario con 21 casos: por historia, un camino feliz, un caso negativo y uno de límites. El ID de cada caso es el mismo en la consola, en las capturas y en Jira.

| Historia | Camino feliz | Negativa | Límites |
|---|---|---|---|
| HU-1 Registrarse | TC-1.1 Registro válido | TC-1.2 Usuario ya existente | TC-1.3 Contraseña de 7 y de 8 caracteres |
| HU-2 Iniciar sesión | TC-2.1 Credenciales válidas | TC-2.2 Contraseña incorrecta | TC-2.3 Usuario de 51 y de 50 caracteres |
| HU-3 Crear mazo | TC-3.1 Nombre y descripción válidos | TC-3.2 Nombre vacío | TC-3.3 Nombre de 100 y de 101 caracteres |
| HU-4 Editar mazo | TC-4.1 Nombre nuevo | TC-4.2 Nombre vacío | TC-4.3 Nombre de 100 y de 101 caracteres |
| HU-5 Eliminar mazo | TC-5.1 Confirmar el borrado | TC-5.2 Cancelar el borrado | TC-5.3 Borrar el único mazo |
| HU-6 Crear tarjeta | TC-6.1 Pregunta y respuesta válidas | TC-6.2 Pregunta vacía | TC-6.3 Pregunta de 500 y de 501 caracteres |
| HU-7 Editar y eliminar tarjeta | TC-7.1 Editar la respuesta y borrar | TC-7.2 Respuesta vacía | TC-7.3 Respuesta de 1000 y de 1001 caracteres |

Para correr una historia o un caso suelto:

```powershell
dotnet run --project ../tests/Recall.E2E -- --story HU-3
dotnet run --project ../tests/Recall.E2E -- --case TC-3.3
```

### Argumentos

Van después de `--`, por ejemplo `dotnet run --project ../tests/Recall.E2E -- --story HU-1 --headless`.

| Argumento | Descripción |
|---|---|
| `--story <id>` | Ejecuta solo los casos de una historia, por ejemplo `--story HU-3` |
| `--case <id>` | Ejecuta solo un caso, por ejemplo `--case TC-3.3` |
| `--browser <chrome\|brave>` | Navegador, `chrome` por defecto |
| `--browser-path <ruta>` | Ruta del ejecutable del navegador si no está en la ubicación habitual |
| `--headless` | Ejecuta sin ventana; por defecto la ventana se ve |
| `--base-url <url>` | URL de la app, `http://localhost:5080` por defecto |

Con un argumento desconocido o un navegador no soportado se muestra el uso y la ejecución termina con código `1`. Brave se maneja con el mismo ChromeDriver, porque es Chromium; su ejecutable se busca en `Program Files` y en `AppData\Local`.

### Resultados

- Cada caso imprime una línea en la consola, `[PASA]` o `[FALLA]` con su ID, nombre, duración y el motivo del fallo, y al final un resumen con el total
- Al terminar cada caso, pase o falle, se guarda una captura en `tests/Recall.E2E/Reports/<fecha-hora>/screenshots/<ID>.png`; la carpeta `Reports/` está ignorada por git, salvo la ejecución de ejemplo descrita abajo
- En cada ejecución, pasen o fallen los casos, se escribe `tests/Recall.E2E/Reports/<fecha-hora>/report.html` junto a `screenshots/`, y la consola imprime su ruta al final. Es un archivo autocontenido, sin CDN ni JavaScript, que se abre con doble clic
- El reporte muestra la fecha, el navegador, la URL y la duración total, tarjetas con el total, los que pasan, los que fallan y el porcentaje de éxito, y un índice con una sección por historia. Cada sección tiene su subtotal y una tabla con ID, tipo, nombre, duración, resultado, error y la miniatura de la captura, que abre la imagen completa; las filas fallidas salen resaltadas
- **Reporte de ejemplo:** el repositorio incluye el reporte de una ejecución real en [`tests/Recall.E2E/Reports/20261202-213606/report.html`](tests/Recall.E2E/Reports/20261202-213606/report.html), con sus capturas en `screenshots/`. Descarga la carpeta completa para verlo en el navegador
- El código de salida es `0` si todos los casos pasan y `1` si alguno falla o la app no responde

## Arquitectura

El backend usa capas ligeras con la dependencia siempre hacia adentro:

```
Recall.Api  ───►  Recall.Application  ───►  Recall.Domain
    │                           ▲
    └──►  Recall.Infrastructure ┘
```

- La API **nunca expone entidades**, solo DTOs
- La lógica vive en los **servicios**; los controllers son delgados
- Los métodos asíncronos llevan sufijo `Async` y reciben `CancellationToken`
- Un `User` tiene muchos `Deck` y un `Deck` tiene muchas `Card` (relaciones 1:N con borrado en cascada)
- Las consultas filtran siempre por el usuario del token; las contraseñas se guardan con bcrypt y nunca se devuelven

El frontend vive en `frontend/`, separado del backend, y solo se comunica con la API por HTTP. Todas las llamadas pasan por `js/api.js`, y el contenido que escribe el usuario se pinta con `textContent`, nunca con `innerHTML`.

## Estructura del proyecto

```
recall-selenium/
├── backend/     API en capas (Api, Application, Domain, Infrastructure)
├── frontend/    Archivos estáticos que sirve la API
├── tests/       Recall.E2E, pruebas de punta a punta con Selenium
├── scripts/     seed.ps1, datos de prueba
└── http/        Peticiones de ejemplo para REST Client
```

<details>
<summary><b>Estructura del backend</b></summary>

```
backend/
├── Recall.slnx
├── Recall.Api/                 Punto de entrada HTTP
│   ├── Controllers/            AuthController, DecksController, CardsController (delgados)
│   ├── Extensions/             Autenticación JWT, Swagger, CORS, archivos estáticos y usuario del token
│   ├── Middleware/             Manejo global de errores en JSON
│   ├── Program.cs              Solo compone los servicios y el pipeline
│   └── appsettings.json
├── Recall.Application/         Casos de uso, sin dependencias de infraestructura
│   ├── DTOs/                   Lo que entra y sale de la API
│   ├── Interfaces/             Contratos de servicios y repositorios
│   ├── Mappings/               Entidad ↔ DTO
│   └── Services/               AuthService, DeckService, CardService (la lógica)
├── Recall.Domain/              Entidades puras
│   └── Entities/               User, Deck, Card
└── Recall.Infrastructure/      Acceso a datos
    ├── Persistence/            AppDbContext y configuraciones de EF Core
    ├── Repositories/           UserRepository, DeckRepository, CardRepository
    ├── Security/               Hash bcrypt y emisión de tokens JWT
    ├── Migrations/             Migraciones de la base SQLite
    └── DependencyInjection.cs  Registro de servicios y repositorios
```

</details>

<details>
<summary><b>Estructura del frontend</b></summary>

```
frontend/
├── login.html        Inicio de sesión
├── register.html     Registro
├── index.html        Mazos
├── deck.html         Tarjetas de un mazo
├── study.html        Repaso de un mazo
├── assets/           Logo, favicon e iconos de la marca
├── css/
│   ├── brand.css         Variables de color, sombras, giro de tarjetas y estilos compartidos
│   └── components.css    Botones, campos, tarjetas e insignias
└── js/
    ├── api.js            Llamadas a la API, con el token en cada petición
    ├── auth.js           Sesión, protección de páginas y menú de usuario
    ├── login.js          Pantalla de inicio de sesión
    ├── register.js       Pantalla de registro
    ├── ui.js             Utilidades de interfaz (toast, errores de campo, confirmación)
    ├── themeInit.js      Fija el tema antes de pintar para evitar el parpadeo
    ├── tailwindTheme.js  Colores y modo oscuro de Tailwind, cargado antes del CDN
    ├── theme.js          Cambio entre modo claro y oscuro
    ├── pageTransition.js Animación de salida al cambiar de página
    ├── deckForm.js       Formulario de mazo, compartido por las pantallas
    ├── decks.js          Pantalla de mazos
    ├── deck.js           Pantalla de tarjetas
    └── study.js          Pantalla de repaso
```

</details>

<details>
<summary><b>Estructura de las pruebas</b></summary>

```
tests/Recall.E2E/
├── Program.cs          Argumentos, comprobación previa, ejecución, resumen y código de salida
├── Framework/
│   ├── Model/          TestCase y TestResult
│   ├── Checks/         Aserciones propias
│   ├── Config/         Argumentos, configuración y creación del navegador
│   ├── Execution/      Contexto de cada caso y ejecutor con captura automática
│   ├── Reporting/      Escritura del reporte HTML
│   └── Data/           Cliente de la API y datos únicos de prueba
├── Pages/              Page objects de cada pantalla y de los diálogos
├── Cases/              Casos agrupados por historia
└── Reports/            Reporte y capturas de cada ejecución, ignorada por git (se versionó solo una de ejemplo)
```

</details>

## Frontend por separado

Para servir el frontend aparte (`npx serve frontend` o Live Server):

1. Cambia `API_URL` en `frontend/js/api.js` a `http://localhost:5080/api`
2. Verifica que el origen del frontend esté en `Cors:Origins` de `appsettings.json` (por defecto `http://localhost:3000` y `http://127.0.0.1:5500`)

## Flujo de Git

El proyecto sigue Git Flow con tres ramas permanentes y una rama de trabajo por cada funcionalidad. Ramas de este repositorio: `feature/login`, `feature/selenium-base`, `feature/tests-crud` y `feature/reporte-html`.

```
dev ──► feature/*  ──► PR a dev

dev ──► PR a qa ──► PR a main
```

| Rama | Uso | Sale de | Se integra en |
|---|---|---|---|
| `main` | Código estable | | |
| `qa` | Verificación previa a `main` | | |
| `dev` | Integración de las funcionalidades | | |
| `feature/*` | Una funcionalidad | `dev` | `dev` |

- Cada rama de trabajo abre un Pull Request hacia `dev`; al final `dev` pasa a `qa` y `qa` a `main`
- Todos los Pull Requests se cierran con *merge commit* y las ramas no se borran después del merge
- Nunca se hace commit directo a `main`, `qa` ni `dev`
