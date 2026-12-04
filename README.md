<p align="center">
  <img src="https://gramirezsunet.github.io/desarrolloAplicacionesWeb/REAF-F4/Banner_Google_Classroom_GR.jpeg" alt="Banner Asignatura DAW" width="100%" />
</p>

---

<table>
  <tr>
    <td width="95" align="center" style="border:none;">
      <img src="https://gramirezsunet.github.io/desarrolloAplicacionesWeb/REAF-F4/unet-logo.png" alt="Logo UNET" width="80" />
    </td>
    <td style="border:none;">
      <h1 style="border:none; margin:0; padding:0;">Sistema Integrado de Transporte Público de San Cristóbal (SITP)</h1>
      <h3 style="border:none; margin:0; padding:0; color:#0b3c7b;">Asignatura: Desarrollo de Aplicaciones Web (Código: 0423807T)</h3>
    </td>
  </tr>
</table>

**Facilitador:** M.Sc. Ing. Gabriel Alexis Ramírez Sánchez  
**Email:** [gramirezs@unet.edu.ve](mailto:gramirezs@unet.edu.ve)  
**Período Académico:** 2026-3 (Septiembre – Diciembre, 2026)  
**Integrantes:** Angel Sanchez CI 28.131.712; Kelwuin Carrillo CI: 31.019.515  
**San Cristóbal, Estado Táchira, Venezuela**

## 📌 Descripción General

El presente proyecto constituye el backend de una **API REST** orientada a la gestión integral de la red de **Sistema Integrado de Transporte Público (SITP)** del municipio San Cristóbal: definición de rutas de transporte, puntos de la red (paraderos y estaciones de transferencia), tramos secuenciales entre puntos, franjas horarias, planificación de viajes, usuarios con roles diferenciados y control de incidencias viales con rutas alternativas ante obstrucciones o accidentes.

La arquitectura del sistema aplica estándares de desarrollo por capas mediante **Clean Architecture** en el backend, logrando un desacoplamiento estricto entre las reglas de negocio y la infraestructura tecnológica. La persistencia se implementa con **Entity Framework Core 10** en modalidad _Code-First_ sobre **PostgreSQL 15**, mapeando las entidades de dominio a través de **Fluent API**, con captura global de errores bajo **RFC 7807 (ProblemDetails)**, autenticación **stateless con JWT (HS256)**, control de acceso por roles (**RBAC**) y validación de entrada declarativa con **FluentValidation**.

> **Estado actual:** las **Fases 1, 2 y 3** están completas y verificadas: la API compila sin errores ni advertencias, la migración `InitialCreate` está aplicada, el _Data Seeding_ pobló la topología real de San Cristóbal y las 24 pruebas de integración de la matriz RBAC pasan al 100%.

---

## 🏛️ Arquitectura del Sistema

El ecosistema se distribuye en una arquitectura por capas (Clean Architecture) donde cada proyecto posee una responsabilidad única:

```
┌──────────────────────────────────────────────────────────────────────┐
│                          Presentation.Api                            │
│  Pipeline HTTP · ExceptionMiddleware (RFC 7807) · JWT Bearer ·       │
│  Controladores con [Authorize(Roles=...)] · UseStatusCodePages       │
├──────────────────────────────────────────────────────────────────────┤
│                          Core.Application                            │
│  Servicios de negocio · DTOs (record) · FluentValidation ·           │
│  IPasswordHasher (PBKDF2-SHA256) · IApplicationDbContext ·           │
│  IRepository<T> · IJwtTokenGenerator                                 │
├──────────────────────────────────────────────────────────────────────┤
│                             Core.Domain                              │
│  Entidades puras + Enums (sin NINGUNA dependencia externa):          │
│  BaseEntity · Usuario · RutaTransporte · PuntoRed · TramoRuta ·      │
│  FranjaHoraria · PlanificacionViaje · IncidenciaVial · AuditLog      │
├──────────────────────────────────────────────────────────────────────┤
│                            Infrastructure                            │
│  ApplicationDbContext · 8 configuraciones Fluent API ·               │
│  EfRepository<T> · JwtTokenGenerator (HS256) · Npgsql · Data Seeding │
└──────────────────────────────────────────────────────────────────────┘
```

**Referencias entre proyectos:** `Presentation.Api → Core.Application → Core.Domain` y `Presentation.Api → Infrastructure → { Core.Application, Core.Domain }`. `Core.Domain` no referencia ningún paquete NuGet (puraza de dominio / DIP).

### Componentes Clave

1. **Core.Domain:** entidades puras sobre `BaseEntity` (`Id` GUID, `CreatedAtUtc`, `UpdatedAtUtc`, `IsDeleted`) y los 5 enums de catálogo (`RolUsuario`, `TipoServicio`, `EstadoPlanificacion`, `TipoAlerta`, `EstadoIncidencia`). Sin dependencias de frameworks externos.
2. **Core.Application:** casos de uso (`AuthService`, `RutaService`, `IncidenciaService`, `AuditoriaService`, `CatalogoService`), DTOs inmutables tipo `record`, validadores `AbstractValidator<TDto>`, hashing de contraseñas y las fronteras `IApplicationDbContext` / `IRepository<T>`.
3. **Infrastructure:** persistencia con **EF Core 10**, configuración relacional vía **Fluent API** (8 configuraciones), repositorio genérico `EfRepository<T>` con `.AsNoTracking()`, emisión de JWT con **HMAC-SHA256**, `AddPersistence()` / `AddInfrastructure()` y el _Data Seeding_ idempotente.
4. **Presentation.Api:** pipeline HTTP, `ExceptionMiddleware` (RFC 7807 con `application/problem+json`), autenticación JWT, autorización RBAC y los controladores REST.

---

## 🗄️ Modelo Entidad-Relación (Base de Datos PostgreSQL)

El esquema relacional mapeado a través de **Entity Framework Core 10 (Code-First + Fluent API)** se estructura de la siguiente manera:

```mermaid
erDiagram
    RUTAS_TRANSPORTE ||--o{ USUARIOS : "ruta asignada"
    RUTAS_TRANSPORTE |o--o{ RUTAS_TRANSPORTE : "ruta alternativa"
    RUTAS_TRANSPORTE ||--o{ TRAMOS_RUTA : "compone tramos"
    RUTAS_TRANSPORTE ||--o{ INCIDENCIAS_VIALES : "ruta afectada"
    PUNTOS_RED ||--o{ TRAMOS_RUTA : "origen"
    PUNTOS_RED ||--o{ TRAMOS_RUTA : "destino"
    PUNTOS_RED ||--o{ PLANIFICACIONES_VIAJE : "paradero origen/destino"
    USUARIOS ||--o{ INCIDENCIAS_VIALES : "reporta incidencia"
    USUARIOS ||--o{ PLANIFICACIONES_VIAJE : "consulta el plan"
    FRANJAS_HORARIAS ||--o{ PLANIFICACIONES_VIAJE : "factor de trafico"
    RUTAS_TRANSPORTE ||--o{ PLANIFICACIONES_VIAJE : "ruta del trayecto"

    USUARIOS {
        uuid Id PK
        datetime CreatedAtUtc "Sello de creacion"
        datetime UpdatedAtUtc "Sello de ultima modificacion"
        varchar_40 CodigoUsuario UK
        varchar_150 NombreCompleto
        varchar_30 Rol "enum RolUsuario"
        varchar_512 PasswordHash "PBKDF2-SHA256"
        varchar_128 PasswordSalt "Salt aleatorio por usuario"
        varchar_50 CodigoLicencia "Licencia de conducir"
        uuid RutaAsignadaId FK "Ruta del conductor"
        boolean Activo
        boolean IsDeleted "Borro logico"
    }

    RUTAS_TRANSPORTE {
        uuid Id PK
        varchar_40 CodigoRuta UK "T01-PARAMILLO / A03-TARIBA / C02-CONCORDIA"
        varchar_150 NombreComercial
        varchar_30 TipoServicio "enum TipoServicio"
        numeric_18_2 TarifaBase
        int FrecuenciaMinutos
        boolean Activa
        boolean TieneIncidente "Reflejo del flujo de incidencias"
        varchar_30 TipoAlertaActiva "enum TipoAlerta"
        int MinutosRetraso
        uuid RutaAlternativaId FK "Ruta alternativa"
        boolean IsDeleted
    }

    PUNTOS_RED {
        uuid Id PK
        varchar_40 CodigoPunto UK "SC-0101-UNET"
        varchar_150 Nombre
        numeric_10_8 Latitud
        numeric_11_8 Longitud
        varchar_30 TipoPunto "Paradero/EstacionTransferencia"
        varchar_100 ZonaSector
        boolean PermiteTransbordo
        int CapacidadAndenes
        boolean TieneControlManual
        boolean IsDeleted
    }

    TRAMOS_RUTA {
        uuid Id PK
        uuid RutaId FK
        uuid PuntoOrigenId FK
        uuid PuntoDestinoId FK
        int OrdenSecuencia
        numeric_6_2 DistanciaKm
        int TiempoBaseMinutos
        boolean IsDeleted
    }

    FRANJAS_HORARIAS {
        uuid Id PK
        varchar_20 CodigoFranja UK "PICO-AM / VALLE-MD / PICO-PM / NOCTURNA"
        time HoraInicio
        time HoraFin
        numeric_4_2 FactorMultiplicadorTrafico "1.35 = +35%"
        boolean IsDeleted
    }

    PLANIFICACIONES_VIAJE {
        uuid Id PK
        varchar_40 CodigoTicketConsulta UK "TRIP-20261204-0001"
        uuid UsuarioId FK
        uuid ParaderoOrigenId FK
        uuid ParaderoDestinoId FK
        uuid RutaAsignadaId FK
        uuid FranjaHorariaId FK
        int TiempoEstimadoTotalMin
        numeric_18_2 CostoTotalTarifa
        varchar_30 Estado "enum EstadoPlanificacion"
        datetime IniciadoAtUtc
        datetime CompletedAtUtc
        boolean IsDeleted
    }

    INCIDENCIAS_VIALES {
        uuid Id PK
        varchar_40 CodigoIncidencia UK "INC-20261204-01"
        uuid RutaAfectadaId FK
        uuid ParaderoAfectadoId FK "Paradero que no pasara"
        uuid ReportedByUserId FK "Rol Driver o Dispatcher"
        varchar_30 TipoAlerta "enum TipoAlerta"
        varchar_500 Descripcion
        int MinutosRetrasoAdicional
        varchar_30 Estado "enum EstadoIncidencia"
        uuid VerifiedByUserId FK
        datetime VerifiedAtUtc
        datetime ResolvedAtUtc
        boolean IsDeleted
    }

    AUDIT_LOGS {
        bigint Id PK "IDENTITY always"
        varchar_100 EntityName
        varchar_50 EntityId
        varchar_20 Action "CREATE/UPDATE/DELETE"
        jsonb ChangesJson "Delta de cambios (PostgreSQL 15)"
        inet IpAddress "IPv4/IPv6 nativo"
        timestamp CreatedAt "DEFAULT NOW()"
    }
```

**Notas del modelo:**

- Todas las tablas de dominio utilizan **borrado lógico** (`IsDeleted`) filtrado globalmente mediante `HasQueryFilter(x => !x.IsDeleted)`.
- `audit_logs` **no** hereda de `BaseEntity`: usa clave `BIGINT` `GENERATED ALWAYS AS IDENTITY` por ser una tabla _append-only_.
- Índice compuesto único en `tramos_ruta (RutaId, OrdenSecuencia)`; índices únicos en `usuarios.CodigoUsuario`, `rutas_transporte.CodigoRuta`, `puntos_red.CodigoPunto`, `franjas_horarias.CodigoFranja`, `planificaciones_viaje.CodigoTicketConsulta` e `incidencias_viales.CodigoIncidencia`.
- Todas las relaciones foráneas utilizan `DeleteBehavior.Restrict` para evitar borrados en cascada que comprometan la integridad referencial.
- `planificaciones_viaje` incluye el `CHECK` `ck_planificacion_origen_distinto_destino`: un viaje nunca puede empezar y terminar en el mismo paradero.
- `numeric(18,2)` en `TarifaBase` y `CostoTotalTarifa`; `numeric(6,2)` en `DistanciaKm`; `numeric(4,2)` en `FactorMultiplicadorTrafico`.
- Enums persistidos como **texto legible** mediante `HasConversion<string>()`.
- Tablas en _snake_case_: `usuarios`, `rutas_transporte`, `puntos_red`, `tramos_ruta`, `franjas_horarias`, `planificaciones_viaje`, `incidencias_viales`, `audit_logs`.

---

## 📖 Catálogos y Reglas de Dominio

| Catálogo               | Campo                                   | Valores permitidos                                                    |
| :--------------------- | :-------------------------------------- | :-------------------------------------------------------------------- |
| **Rol de usuario**     | `Usuario.Rol` (enum `RolUsuario`)       | `Admin`, `Dispatcher`, `Driver`, `Passenger`                           |
| **Tipo de servicio**   | `RutaTransporte.TipoServicio`           | `Troncal`, `Alimentadora`, `Complementaria`, `Suburbana`               |
| **Tipo de punto**      | `PuntoRed.TipoPunto`                    | `Paradero`, `EstacionTransferencia`                                    |
| **Tipo de alerta**     | `IncidenciaVial.TipoAlerta`             | `DesvioPorAtasco`, `CierreVia`, `RetrasoOperativo`                     |
| **Estado de incidencia** | `IncidenciaVial.Estado`               | `Reportada` → `Verificada` → `Resuelta`                                |
| **Estado de planificación** | `PlanificacionViaje.Estado`        | `Calculado` → `EnCurso` → `Completado`, o `Cancelado`                 |

### Flujos de estado

```
[Planificación de Viaje]   Calculado ──► EnCurso ──► Completado
                                      └──────────► Cancelado

[Incidencia Vial]          Reportada ──► Verificada ──► Resuelta
                                                   (restablece la ruta)
```

### Matriz RBAC (Fase 3)

| Operación                       | Admin | Dispatcher | Driver | Passenger | HTTP si se deniega |
| :------------------------------ | :---: | :--------: | :----: | :-------: | :----------------: |
| Consultar rutas / catálogos     |  ✅   |     ✅     |   ✅   |    ✅     |         —          |
| Crear / editar rutas            |  ✅   |     ✅     |   ❌   |    ❌     |       403          |
| Eliminar rutas                  |  ✅   |     ❌     |   ❌   |    ❌     |       403          |
| Reportar incidencia / desvío    |  ✅   |     ✅     |   ✅   |    ❌     |       403          |
| Verificar / resolver incidencia |  ✅   |     ✅     |   ❌   |    ❌     |       403          |
| Consultar bitácora `audit_logs` |  ✅   |     ❌     |   ❌   |    ❌     |       403          |
| Listar usuarios                 |  ✅   |     ✅     |   ❌   |    ❌     |       403          |

> Regla adicional de dominio: un **Driver** solo puede reportar incidencias sobre la ruta que tiene asignada (`Usuario.RutaAsignadaId`); en caso contrario responde `400`.

---

## 🌐 Endpoints de la API

| Método | Ruta                                    | Roles autorizados          | Descripción                                  |
| :----: | :-------------------------------------- | :------------------------- | :------------------------------------------- |
| POST   | `/api/v1/auth/login`                    | `Anonymous`                | Devuelve el JWT (HS256) y el rol del usuario |
| GET    | `/api/v1/rutas`                         | Todos los autenticados     | Listado de líneas                            |
| GET    | `/api/v1/rutas/{id}`                    | Todos los autenticados     | Detalle de una línea                         |
| POST   | `/api/v1/rutas`                         | `Admin, Dispatcher`        | Alta de línea                                |
| PUT    | `/api/v1/rutas/{id}`                    | `Admin, Dispatcher`        | Modificación de línea                        |
| DELETE | `/api/v1/rutas/{id}`                    | `Admin`                    | Borrado lógico                               |
| GET    | `/api/v1/incidencias`                   | Todos los autenticados     | Listado de incidencias                       |
| POST   | `/api/v1/incidencias`                   | `Driver, Dispatcher`       | Reporte de desvío por atasco                 |
| PUT    | `/api/v1/incidencias/{id}/verificar`     | `Admin, Dispatcher`        | Verificación del reporte                     |
| PUT    | `/api/v1/incidencias/{id}/resolver`      | `Admin, Dispatcher`        | Cierre y restablecimiento de la ruta         |
| GET    | `/api/v1/auditoria`                     | `Admin`                    | Bitácora `audit_logs`                        |
| GET    | `/api/v1/catalogo/puntos`               | Todos los autenticados     | Paraderos y estaciones                       |
| GET    | `/api/v1/catalogo/franjas`              | Todos los autenticados     | Franjas horarias                             |
| GET    | `/api/v1/catalogo/usuarios`             | `Admin, Dispatcher`        | Usuarios (sin credenciales)                  |

**Respuestas de error:** todas se emiten en `application/problem+json` con `type`, `title`, `status`, `detail` e `instance` (RFC 7807).

---

## 🚀 Tecnologías Empleadas

- **Backend:** .NET 10 (C# 14), ASP.NET Core Web API.
- **ORM & Base de Datos:** Entity Framework Core 10 (Code-First + Fluent API), Npgsql, PostgreSQL 15.
- **Seguridad:** JWT stateless con HMAC-SHA256 (`Microsoft.AspNetCore.Authentication.JwtBearer`), `ClockSkew = TimeSpan.Zero`, PBKDF2-HMAC-SHA256 con salt para contraseñas, RBAC con `[Authorize(Roles = ...)]`.
- **Validación:** FluentValidation (`AbstractValidator<TDto>`) fuera de los controladores.
- **API & Errores:** OpenAPI (`AddOpenApi`), ProblemDetails RFC 7807 con trazabilidad mediante `traceId`.
- **Arquitectura:** Clean Architecture por capas, inyección de dependencias (Scoped), borrado lógico (_soft delete_), auditoría transaccional en `jsonb`/`inet`.
- **Control de versiones:** Git / GitHub.

---

## 🛠️ Requisitos Previos

- [SDK de .NET 10](https://dotnet.microsoft.com/download) (obligatorio para compilar y ejecutar el backend)
- [PostgreSQL 15+](https://www.postgresql.org/) (o un contenedor Docker con PostgreSQL)
- [Herramienta dotnet-ef](https://learn.microsoft.com/ef/core/cli/dotnet) para migraciones: `dotnet tool install --global dotnet-ef`
- Cliente HTTP opcional para probar la API: [Bruno](https://usebruno.com/), Postman o `curl`

---

## 📦 Puesta en Marcha

### 1. Clonar e instalar dependencias

```bash
git clone <URL_DEL_REPOSITORIO>
cd SITP-San-Crist-bal
dotnet restore
```

### 2. Crear la base de datos

```sql
CREATE DATABASE sitp_sancristobal;
```

### 3. Configurar la cadena de conexión y las claves

Editar `Presentation.Api/appsettings.json`. **`ConnectionStrings` y `JwtSettings` deben ubicarse en la raíz del archivo** (nunca dentro de `Logging`):

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=sitp_sancristobal;Username=postgres;Password=TU_PASSWORD"
  },
  "JwtSettings": {
    "Key": "MINIMO_32_CARACTERES_PARA_FIRMAR_CON_HMAC_SHA256",
    "Issuer": "SITP-SanCristobal",
    "Audience": "SITP-WebClient",
    "ExpirationMinutes": 60
  }
}
```

> ⚠️ Reemplazar `TU_PASSWORD` por la contraseña real del usuario `postgres`.  
> ⚠️ `JwtSettings.Key` **debe tener 32 caracteres o más**; la API valida esto al arrancar y falla si es más corta. La clave secreta nunca debe enviarse al repositorio en producción: se sustituye por una variable de entorno.

### 4. Generar y aplicar las migraciones (Code-First)

```bash
# Crear la migración inicial (genera Infrastructure/Migrations)
dotnet ef migrations add InitialCreate --project Infrastructure --startup-project Presentation.Api

# Aplicar el esquema a la base de datos (aquí también corre el Data Seeding)
dotnet ef database update --project Infrastructure --startup-project Presentation.Api
```

> 📌 **Nota:** el _Data Seeding_ se ejecuta automáticamente durante `dotnet ef database update` y puebla la topología real de San Cristóbal de forma idempotente (solo inserta lo que falte).

### 5. Ejecutar la API

```bash
dotnet run --project Presentation.Api
```

### Puntos de Acceso del Sistema

- **API REST (HTTPS):** [https://localhost:7230](https://localhost:7230)
- **API REST (HTTP):** [http://localhost:5009](http://localhost:5009)
- **Documentación OpenAPI (JSON):** `http://localhost:5009/openapi/v1.json` _(solo entorno Development)_

---

## 🔑 Usuarios de prueba (sembrados)

Las contraseñas se almacenan hasheadas con PBKDF2-SHA256 + salt; nunca en texto plano.

| Código de usuario | Rol          | Contraseña  | Notas                                  |
| :---------------- | :----------- | :---------- | :------------------------------------- |
| `USR-ADMIN-01`    | `Admin`      | `Admin123!` | Acceso total y a la bitácora           |
| `USR-DISP-01`     | `Dispatcher` | `Disp123!`  | Opera líneas y cierra incidencias      |
| `USR-DRV-01`      | `Driver`     | `Driver123!`| Ruta asignada: `T01-PARAMILLO`         |
| `USR-PASS-01`     | `Passenger`  | `Pass123!`  | Solo consulta                          |

**Topología sembrada:** rutas `T01-PARAMILLO` (Troncal), `A03-TARIBA` (Alimentadora) y `C02-CONCORDIA` (Complementaria); paraderos `SC-0101-UNET`, `SC-0102-REDOMA`, `SC-0103-CONCORDIA`, `SC-0201-5TAAV` y `SC-0301-TARIBA`; franjas `PICO-AM`, `VALLE-MD`, `PICO-PM` y `NOCTURNA`; e incidencia `INC-20261204-01` en estado `Reportada`.

### Ejemplo de uso con `curl`

```bash
# 1. Obtener el token
TOKEN=$(curl -s -X POST http://localhost:5009/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"codigoUsuario":"USR-ADMIN-01","password":"Admin123!"}' | jq -r .token)

# 2. Consultar rutas (cualquier rol autenticado)
curl -s http://localhost:5009/api/v1/rutas -H "Authorization: Bearer $TOKEN"

# 3. Sin token -> 401    |    Passenger creando ruta -> 403
curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5009/api/v1/rutas
```

---

## 📂 Estructura del Repositorio

```
SITP-San-Crist-bal/
├── Core.Domain/                         # Capa de dominio (sin dependencias NuGet)
│   ├── Enums/
│   │   ├── RolUsuario.cs                # Admin / Dispatcher / Driver / Passenger
│   │   ├── TipoServicio.cs              # Troncal / Alimentadora / Complementaria / Suburbana
│   │   ├── TipoAlerta.cs                # DesvioPorAtasco / CierreVia / RetrasoOperativo
│   │   ├── EstadoIncidencia.cs          # Reportada / Verificada / Resuelta
│   │   └── EstadoPlanificacion.cs       # Calculado / EnCurso / Completado / Cancelado
│   └── Entities/
│       ├── BaseEntity.cs                # Id + CreatedAtUtc + UpdatedAtUtc + IsDeleted
│       ├── Usuario.cs                   # Usuarios, roles y credenciales hasheadas
│       ├── RutaTransporte.cs            # Líneas de servicio
│       ├── PuntoRed.cs                  # Paraderos y estaciones de transferencia
│       ├── TramoRuta.cs                 # Segmentos secuenciales
│       ├── FranjaHoraria.cs             # Ventanas horarias con factor de tráfico
│       ├── PlanificacionViaje.cs        # Consultas al planificador origen-destino
│       ├── IncidenciaVial.cs            # Desvíos e incidencias viales
│       └── AuditLog.cs                  # Bitácora transaccional (jsonb / inet)
├── Core.Application/                    # Casos de uso, DTOs y validaciones
│   ├── Configuration/JwtSettings.cs     # Opciones JWT
│   ├── Dtos/                            # DTOs inmutables (record)
│   ├── Persistence/                     # IApplicationDbContext, IRepository<T>
│   ├── Security/                        # IPasswordHasher, PasswordHasher, IJwtTokenGenerator
│   ├── Services/                        # Auth, Ruta, Incidencia, Auditoria, Catalogo
│   ├── Validators/                      # AbstractValidator<TDto> (FluentValidation)
│   └── DependencyInjection.cs           # Extensión AddApplication()
├── Infrastructure/                      # Capa de persistencia
│   ├── Persistence/
│   │   ├── ApplicationDbContext.cs      # DbContext + DbSet<T> + Data Seeding
│   │   ├── EfRepository.cs             # Repositorio genérico con .AsNoTracking()
│   │   ├── DependencyInjection.cs      # AddPersistence() / AddInfrastructure()
│   │   ├── Configurations/             # 8 configuraciones Fluent API
│   │   └── Migrations/                 # Migraciones EF Core (InitialCreate)
│   └── Security/JwtTokenGenerator.cs   # Firma HS256
├── Presentation.Api/                    # Capa de presentación (API REST)
│   ├── Controllers/                     # Auth, Rutas, Incidencias, Auditoria, Catálogo
│   ├── Middlewares/ExceptionMiddleware.cs  # Captura global RFC 7807
│   ├── Properties/                      # Perfiles de lanzamiento (7230 / 5009)
│   ├── Program.cs                       # Pipeline HTTP + JWT + RBAC
│   └── appsettings.json                 # Logging, ConnectionStrings y JwtSettings
├── docs/                                # Material de teoría y propuesta (PDF)
├── .gitattributes
├── .gitignore
└── README.md
```

---

## 🗓️ Estado Actual y Hoja de Ruta

### ✅ Fases completadas

| Fase | Descripción                                                                                                     | Estado |
| :--: | :-------------------------------------------------------------------------------------------------------------- | :----: |
|  1   | Solución, proyectos, Clean Architecture, enums de dominio y `BaseEntity` con sellos de tiempo                   |   ✅   |
|  1   | `ExceptionMiddleware` con RFC 7807 (`application/problem+json`) y página de estados para 401/403/404             |   ✅   |
|  2   | `ApplicationDbContext`, `DbSet<T>`, 8 configuraciones Fluent API (`numeric`, índices únicos, `Restrict`, filtros) |   ✅   |
|  2   | Migración `InitialCreate` aplicada y **Data Seeding** con la topología `T01-PARAMILLO`, `A03-TARIBA`, `C02-CONCORDIA` |   ✅   |
|  2   | Entidad `AuditLog` (`bigint` identity, `jsonb`, `inet`) y lecturas con `.AsNoTracking()`                         |   ✅   |
|  3   | DTOs inmutables (`record`) y validadores FluentValidation en `Core.Application`                                 |   ✅   |
|  3   | JWT stateless (HS256), hashing PBKDF2 con salt y endpoint `POST /api/v1/auth/login`                             |   ✅   |
|  3   | RBAC con `[Authorize(Roles = ...)]`, flujo de desvío del Driver y 403 al Passenger                              |   ✅   |

### ⬜ Pendiente (Fase 4)

| Fase | Descripción                                                                                          | Estado |
| :--: | :--------------------------------------------------------------------------------------------------- | :----: |
|  4   | Cliente SPA (React + Tailwind), `AuthContext` / `ThemeContext`, tema UNET claro-oscuro                |   ⬜   |
|  4   | Dashboard KPI en vivo y catálogo con modales                                                          |   ⬜   |
|  4   | Pruebas unitarias xUnit + Moq sobre `Core.Application` (`dotnet test` en verde sin BD)                |   ⬜   |
|  5   | Docker y CI/CD                                                                                        |   ⬜   |

---

## 📚 Referencias del Curso

- 🚀 **REAF-F4:** [Plataforma Interactiva de Recomendaciones](https://gramirezsunet.github.io/desarrolloAplicacionesWeb/REAF-F4/)
- 📊 **REAP-PI:** [Analizador de Propuestas y Observaciones](https://gramirezsunet.github.io/desarrolloAplicacionesWeb/REAP-PI/)
