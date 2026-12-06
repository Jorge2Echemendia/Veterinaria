# 🐾 VetCare

**Sistema de gestión para clínica veterinaria** — Blazor Server + ASP.NET Core + PostgreSQL

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-Server-512BD4?logo=blazor&logoColor=white)
![MudBlazor](https://img.shields.io/badge/MudBlazor-9.8-594AE2)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-15-4169E1?logo=postgresql&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10-512BD4)
![JWT](https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens&logoColor=white)

VetCare centraliza la operación diaria de una clínica veterinaria: clientes y sus mascotas, citas, consultas, historial médico, vacunas, control de peso, medicación, mensajería interna y notificaciones en tiempo real, con experiencias diferenciadas para **Cliente**, **Veterinario** y **Administrador**.

---

## 🖼️ Vista previa

**Recorrido rápido** por el inicio de sesión, el panel del cliente y la gestión de mascotas:

![Recorrido por VetCare](docs/preview/demo.gif)

| Inicio de sesión | Panel del cliente |
|---|---|
| ![Inicio de sesión](docs/preview/login.png) | ![Panel del cliente](docs/preview/dashboard-cliente.png) |

![Gestión de mascotas](docs/preview/mascotas.png)

---

## ✨ Funcionalidades

### Cliente
- Registro e inicio de sesión con JWT.
- Gestión de mascotas (alta, edición, ficha con especie, raza, sexo, edad y peso).
- Solicitud de citas y seguimiento de su estado (pendiente, confirmada, rechazada, cancelada).
- Consulta del historial médico, vacunas y evolución de peso de cada mascota.
- Mensajería con los veterinarios y notificaciones en tiempo real.
- Edición de perfil y cambio de contraseña verificando la actual.

### Veterinario
- Panel con citas pendientes, consultas del día, mascotas atendidas y mensajes sin leer.
- Gestión de la agenda: confirmar o rechazar citas.
- Registro de consultas con motivo, diagnóstico, tratamiento, observaciones y precio.
- Prescripción de medicamentos y registro de vacunas y pesos.
- Historial médico con subida de archivos y **exportación a PDF**.
- Respuesta a los mensajes de los clientes.

### Administrador
- Alta de veterinarios y generación de contraseñas temporales.
- Edición, activación y desactivación de veterinarios.

### Transversal
- **Notificaciones en tiempo real** con SignalR.
- Interfaz responsive con **MudBlazor** y un sistema de diseño propio.
- **Tema oscuro por defecto** con conmutador persistido en `localStorage`.
- Navegación y rutas protegidas según el rol del usuario.

---

## 🏗️ Arquitectura

Solución en capas dentro de un mismo repositorio, con el cliente Blazor consumiendo la API por HTTP y un hub de SignalR para los eventos:

```text
┌───────────────────────────┐        HTTPS / JSON        ┌───────────────────────────┐
│  Veterinaria.Client       │ ─────────────────────────▶ │  Veterinaria.Api          │
│  Blazor Server + Mud      │ ◀──── SignalR (/hubs) ──── │  ASP.NET Core Web API     │
└───────────────────────────┘                            └─────────────┬─────────────┘
                                                                       │
                                                         ┌─────────────▼─────────────┐
                                                         │  Veterinaria.Application  │
                                                         │  servicios y DTOs         │
                                                         └─────────────┬─────────────┘
                                                                       │
                                                         ┌─────────────▼─────────────┐
                                                         │  Infrastructure           │
                                                         │  EF Core · PostgreSQL     │
                                                         └───────────────────────────┘
```

| Proyecto | Responsabilidad |
|---|---|
| `Veterinaria.Domain` | Entidades, enums e interfaces de repositorio. |
| `Veterinaria.Application` | Casos de uso, DTOs, mapeos y reglas de negocio. |
| `Veterinaria.Infrastructure` | EF Core, repositorios, hashing de contraseñas y migraciones. |
| `Veterinaria.Api` | API REST, autenticación JWT, autorización por rol, SignalR, Swagger, ImageKit y PDF. |
| `Veterinaria.Client` | Aplicación Blazor Server con MudBlazor. |

---

## 🔐 Seguridad

- **JWT** con claims de rol; validación de emisor, audiencia, vida útil y firma.
- **Autorización en dos niveles**: la API es la fuente de verdad y el cliente solo controla la experiencia (rutas y navegación).
- **Protección contra IDOR**: cada recurso (mascotas, citas, consultas, historial, pesos, vacunas, medicamentos, mensajes y notificaciones) valida la propiedad del usuario autenticado antes de responder.
- **Contraseñas con BCrypt**; el cambio de contraseña exige la actual y el restablecimiento solo lo puede hacer un administrador.
- **Registro público limitado a Cliente**: los veterinarios únicamente los crea un administrador.
- **Secretos fuera del repositorio**: User Secrets en desarrollo y variables de entorno en producción, con validación al arrancar la API.
- **Base de datos con rol dedicado** para la aplicación, sin privilegios de superusuario, y contraseñas rotadas.
- **CORS restringido** y Swagger disponible solo en desarrollo.

---

## 🧰 Stack

| Tecnología | Uso |
|---|---|
| .NET 10 / C# | Plataforma y lenguaje. |
| ASP.NET Core Web API | Endpoints REST, autenticación y autorización. |
| Blazor Server | Interfaz interactiva del lado del servidor. |
| MudBlazor 9.8 | Componentes y theming. |
| Entity Framework Core 10 | Acceso a datos y migraciones. |
| PostgreSQL 15 | Base de datos relacional. |
| JWT Bearer | Autenticación stateless. |
| SignalR | Notificaciones en tiempo real. |
| BCrypt.Net | Hashing de contraseñas. |
| ImageKit | Almacenamiento de archivos del historial. |
| QuestPDF | Generación de historiales en PDF. |
| Swashbuckle | Documentación OpenAPI. |

---

## 🚀 Puesta en marcha

### Requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL 15 o superior

### 1. Clonar el repositorio

```bash
git clone https://github.com/Jorge2Echemendia/Veterinaria.git
cd Veterinaria
```

### 2. Configurar los secretos

Las credenciales no se guardan en el repositorio. En desarrollo se configuran con User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=ClinicaVeterinaria;Username=vetcare_app;Password=<password>" --project Veterinaria.Api
dotnet user-secrets set "Jwt:Key" "<clave-aleatoria-de-64-bytes>" --project Veterinaria.Api
dotnet user-secrets set "ImageKit:PublicKey" "public_..." --project Veterinaria.Api
dotnet user-secrets set "ImageKit:PrivateKey" "private_..." --project Veterinaria.Api
```

El endpoint público de ImageKit (`ImageKit:UrlEndpoint`) se configura en `Veterinaria.Api/appsettings.json`.

### 3. Crear o actualizar la base de datos

```bash
dotnet ef database update --project Veterinaria.Infrastructure --startup-project Veterinaria.Api
```

### 4. Ejecutar

En dos terminales:

```bash
dotnet run --project Veterinaria.Api
dotnet run --project Veterinaria.Client
```

| Servicio | URL |
|---|---|
| Cliente | https://localhost:5000 |
| API | https://localhost:5237 |
| Swagger (solo desarrollo) | https://localhost:5237/swagger |

---

## ☁️ Despliegue

La versión pública corre en una VM **Oracle Cloud Always Free**, con PostgreSQL en **Neon** y TLS automático mediante **Caddy**. La API y el cliente se comunican por la red interna de Docker; solo el proxy publica los puertos 80 y 443.

```text
Navegador ──HTTPS/WSS──▶ Caddy ──▶ Blazor Server ──HTTP/SignalR──▶ API ──▶ Neon
```

Los pasos completos (Neon, DuckDNS, firewall de Oracle, Docker, variables de entorno, migraciones y monitorización) están en **[docs/DEPLOY.md](docs/DEPLOY.md)**.

---

## 🗃️ Modelo de datos

`User` · `Cliente` · `Veterinario` · `Mascota` · `Especie` · `Cita` · `Consulta` · `TipoConsulta` · `HistorialMedico` · `Vacuna` · `PesoHistorial` · `Medicamento` · `Mensaje` · `Notificacion`

Relaciones principales:

- `User` 1‑a‑1 con `Cliente` y con `Veterinario`.
- `Cliente` 1‑a‑muchos con `Mascota`; cada mascota pertenece a una `Especie`.
- `Mascota` 1‑a‑muchos con `Consulta`, `HistorialMedico`, `Vacuna` y `PesoHistorial`.
- `Cita` conecta cliente, mascota y veterinario; puede originar una `Consulta`.
- `Consulta` 1‑a‑muchos con `Medicamento`.
- `Notificacion` y `Mensaje` relacionan usuarios.

---

## 🎯 Decisiones y retos

- **Autorización en Blazor Server sin prerender**: se implementó un `AuthenticationStateProvider` basado en JWT y un atributo `[RequiresLogin]`, con redirección al login conservando `redirectUri`, para evitar los problemas de autenticación del renderizado previo.
- **Anti‑IDOR centralizado**: las comprobaciones de propiedad se agruparon en `CurrentUserAccess`, de modo que cada controlador valida el recurso antes de operar sobre él.
- **Gestión y rotación de secretos**: se sacaron las credenciales de `appsettings*.json`, se añadió validación al arranque y se migró la API a un rol de base de datos dedicado.
- **Sistema de diseño propio**: además de MudBlazor, se creó una capa de estilos, componentes reutilizables y un tema oscuro persistido para dar identidad a la aplicación.

---

## 👤 Autor

**Jorge Echemendia**
[GitHub](https://github.com/Jorge2Echemendia)

Proyecto desarrollado como parte de mi portafolio personal.
