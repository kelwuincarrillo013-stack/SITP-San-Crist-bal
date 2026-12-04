using Core.Application.Persistence;
using Core.Application.Security;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/// <summary>
/// Contexto EF Core 10 sobre PostgreSQL 15. Implementa la frontera de Core.Application
/// para que los servicios no dependan del proveedor (DIP).
/// </summary>
public sealed class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly IPasswordHasher _passwordHasher = new PasswordHasher();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<PuntoRed> PuntosRed => Set<PuntoRed>();
    public DbSet<RutaTransporte> RutasTransporte => Set<RutaTransporte>();
    public DbSet<TramoRuta> TramosRuta => Set<TramoRuta>();
    public DbSet<FranjaHoraria> FranjasHorarias => Set<FranjaHoraria>();
    public DbSet<PlanificacionViaje> PlanificacionesViaje => Set<PlanificacionViaje>();
    public DbSet<IncidenciaVial> IncidenciasViales => Set<IncidenciaVial>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            base.OnConfiguring(optionsBuilder);
        }

        // La siembra se ejecuta durante `dotnet ef database update` (sync delegate)
        // y también en tiempo de ejecución vía el delegado asíncrono.
        optionsBuilder
            .UseSeeding((context, _) => SeedData(context))
            .UseAsyncSeeding(async (context, _, cancellationToken) =>
                await SeedDataAsync(context, cancellationToken));
    }

    /// <summary>
    /// Sella CreatedAtUtc al insertar y UpdatedAtUtc al modificar (Propuesta Sección 3).
    /// </summary>
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        StampTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        StampTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void StampTimestamps()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAtUtc = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAtUtc = now;
            }
        }
    }

    private static void SeedData(DbContext context)
    {
        SeedDataAsync(context, CancellationToken.None).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Siembra idempotente con la topología real de San Cristóbal de la Propuesta:
    /// rutas T01-PARAMILLO, A03-TARIBA y C02-CONCORDIA con sus paraderos.
    ///
    /// ORDEN CRÍTICO (evita violación de clave foranea 23503):
    ///   1. PuntosRed        → sin dependencias
    ///   2. RutasTransporte  → auto-FK RutaAlternativaId se asigna en un segundo paso
    ///   3. Usuarios         → RutaAsignadaId ya puede resolverse (los conductores van después)
    ///   4. TramosRuta       → depende de rutas y paraderos
    ///   5. FranjasHorarias  → sin dependencias
    ///   6. IncidenciasViales→ depende de ruta, paradero y usuario
    /// </summary>
    private static async Task SeedDataAsync(DbContext context, CancellationToken ct)
    {
        var db = (ApplicationDbContext)context;

        // ── 1. Paraderos / puntos de la red ────────────────────────────────────
        var puntosExistentes = await db.PuntosRed
            .IgnoreQueryFilters()
            .Select(p => p.CodigoPunto)
            .ToListAsync(ct);

        var pUnet = Guid.Parse("22222222-2222-2222-2222-222222222201");
        var pRedoma = Guid.Parse("22222222-2222-2222-2222-222222222202");
        var pConcordia = Guid.Parse("22222222-2222-2222-2222-222222222203");
        var pQuinta = Guid.Parse("22222222-2222-2222-2222-222222222204");
        var pTariba = Guid.Parse("22222222-2222-2222-2222-222222222205");

        var nuevosPuntos = new List<PuntoRed>();

        if (!puntosExistentes.Contains("SC-0101-UNET"))
        {
            nuevosPuntos.Add(new PuntoRed
            {
                Id = pUnet,
                CodigoPunto = "SC-0101-UNET",
                Nombre = "UNET - Edificio A",
                Latitud = 7.79850000m,
                Longitud = -72.21080000m,
                TipoPunto = "Paradero",
                ZonaSector = "Paramillo / Pueblo Nuevo",
                PermiteTransbordo = false,
                IsDeleted = false
            });
        }

        if (!puntosExistentes.Contains("SC-0102-REDOMA"))
        {
            nuevosPuntos.Add(new PuntoRed
            {
                Id = pRedoma,
                CodigoPunto = "SC-0102-REDOMA",
                Nombre = "Redoma El Punto / 5ta Avenida",
                Latitud = 7.77750000m,
                Longitud = -72.22550000m,
                TipoPunto = "EstacionTransferencia",
                ZonaSector = "5ta Avenida",
                PermiteTransbordo = true,
                CapacidadAndenes = 4,
                TieneControlManual = true,
                IsDeleted = false
            });
        }

        if (!puntosExistentes.Contains("SC-0103-CONCORDIA"))
        {
            nuevosPuntos.Add(new PuntoRed
            {
                Id = pConcordia,
                CodigoPunto = "SC-0103-CONCORDIA",
                Nombre = "La Concordia - Centro",
                Latitud = 7.76420000m,
                Longitud = -72.22680000m,
                TipoPunto = "Paradero",
                ZonaSector = "La Concordia",
                PermiteTransbordo = true,
                IsDeleted = false
            });
        }

        if (!puntosExistentes.Contains("SC-0201-5TAAV"))
        {
            nuevosPuntos.Add(new PuntoRed
            {
                Id = pQuinta,
                CodigoPunto = "SC-0201-5TAAV",
                Nombre = "5ta Avenida - Alterna",
                Latitud = 7.78200000m,
                Longitud = -72.21800000m,
                TipoPunto = "Paradero",
                ZonaSector = "Rotaria",
                PermiteTransbordo = false,
                IsDeleted = false
            });
        }

        if (!puntosExistentes.Contains("SC-0301-TARIBA"))
        {
            nuevosPuntos.Add(new PuntoRed
            {
                Id = pTariba,
                CodigoPunto = "SC-0301-TARIBA",
                Nombre = "Táriba - Terminal de Transferencia",
                Latitud = 7.81400000m,
                Longitud = -72.23500000m,
                TipoPunto = "EstacionTransferencia",
                ZonaSector = "Táriba",
                PermiteTransbordo = true,
                CapacidadAndenes = 3,
                TieneControlManual = false,
                IsDeleted = false
            });
        }

        if (nuevosPuntos.Count > 0)
        {
            await db.PuntosRed.AddRangeAsync(nuevosPuntos, ct);
            await db.SaveChangesAsync(ct);
        }

        // ── 2. Rutas maestras (el auto-FK se resuelve en el paso 2b) ──────────
        var rutasExistentes = await db.RutasTransporte
            .IgnoreQueryFilters()
            .Select(r => r.CodigoRuta)
            .ToListAsync(ct);

        var rT01 = Guid.Parse("33333333-3333-3333-3333-333333333301");
        var rA03 = Guid.Parse("33333333-3333-3333-3333-333333333302");
        var rC02 = Guid.Parse("33333333-3333-3333-3333-333333333303");

        var nuevasRutas = new List<RutaTransporte>();

        if (!rutasExistentes.Contains("T01-PARAMILLO"))
        {
            nuevasRutas.Add(new RutaTransporte
            {
                Id = rT01,
                CodigoRuta = "T01-PARAMILLO",
                NombreComercial = "Troncal 01 - Paramillo / Centro",
                TipoServicio = TipoServicio.Troncal,
                TarifaBase = 20.00m,
                FrecuenciaMinutos = 8,
                Activa = true,
                TieneIncidente = false,
                MinutosRetraso = 0,
                IsDeleted = false
            });
        }

        if (!rutasExistentes.Contains("A03-TARIBA"))
        {
            nuevasRutas.Add(new RutaTransporte
            {
                Id = rA03,
                CodigoRuta = "A03-TARIBA",
                NombreComercial = "Alimentadora 03 - Táriba / Redoma El Punto",
                TipoServicio = TipoServicio.Alimentadora,
                TarifaBase = 15.00m,
                FrecuenciaMinutos = 15,
                Activa = true,
                TieneIncidente = false,
                MinutosRetraso = 0,
                IsDeleted = false
            });
        }

        if (!rutasExistentes.Contains("C02-CONCORDIA"))
        {
            nuevasRutas.Add(new RutaTransporte
            {
                Id = rC02,
                CodigoRuta = "C02-CONCORDIA",
                NombreComercial = "Complementaria 02 - Concordia / Rotaria",
                TipoServicio = TipoServicio.Complementaria,
                TarifaBase = 15.00m,
                FrecuenciaMinutos = 20,
                Activa = true,
                TieneIncidente = false,
                MinutosRetraso = 0,
                IsDeleted = false
            });
        }

        if (nuevasRutas.Count > 0)
        {
            await db.RutasTransporte.AddRangeAsync(nuevasRutas, ct);
            await db.SaveChangesAsync(ct);
        }

        // 2b. Ruta alternativa: T01 se desvía hacia C02 mientras dure una incidencia.
        var t01 = await db.RutasTransporte
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Id == rT01, ct);

        if (t01 is not null && t01.RutaAlternativaId is null)
        {
            t01.RutaAlternativaId = rC02;
            await db.SaveChangesAsync(ct);
        }

        // ── 3. Usuarios (ya existen las rutas: RutaAsignadaId no rompe la FK) ──
        var usuariosExistentes = await db.Usuarios
            .IgnoreQueryFilters()
            .Select(u => u.CodigoUsuario)
            .ToListAsync(ct);

        var nuevosUsuarios = new List<Usuario>();

        if (!usuariosExistentes.Contains("USR-ADMIN-01"))
        {
            var (hash, salt) = db._passwordHasher.HashPassword("Admin123!");
            nuevosUsuarios.Add(new Usuario
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111101"),
                CodigoUsuario = "USR-ADMIN-01",
                NombreCompleto = "Administrador SITP San Cristóbal",
                Rol = RolUsuario.Admin,
                PasswordHash = hash,
                PasswordSalt = salt,
                Activo = true,
                IsDeleted = false
            });
        }

        if (!usuariosExistentes.Contains("USR-DISP-01"))
        {
            var (hash, salt) = db._passwordHasher.HashPassword("Disp123!");
            nuevosUsuarios.Add(new Usuario
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111102"),
                CodigoUsuario = "USR-DISP-01",
                NombreCompleto = "Gestor de Operaciones / Línea",
                Rol = RolUsuario.Dispatcher,
                PasswordHash = hash,
                PasswordSalt = salt,
                Activo = true,
                IsDeleted = false
            });
        }

        if (!usuariosExistentes.Contains("USR-DRV-01"))
        {
            var (hash, salt) = db._passwordHasher.HashPassword("Driver123!");
            nuevosUsuarios.Add(new Usuario
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111103"),
                CodigoUsuario = "USR-DRV-01",
                NombreCompleto = "Conductor Línea Troncal 01",
                Rol = RolUsuario.Driver,
                PasswordHash = hash,
                PasswordSalt = salt,
                CodigoLicencia = "LIC-TAC-001",
                RutaAsignadaId = rT01,
                Activo = true,
                IsDeleted = false
            });
        }

        if (!usuariosExistentes.Contains("USR-PASS-01"))
        {
            var (hash, salt) = db._passwordHasher.HashPassword("Pass123!");
            nuevosUsuarios.Add(new Usuario
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111104"),
                CodigoUsuario = "USR-PASS-01",
                NombreCompleto = "Usuario Pasajero Demo",
                Rol = RolUsuario.Passenger,
                PasswordHash = hash,
                PasswordSalt = salt,
                Activo = true,
                IsDeleted = false
            });
        }

        if (nuevosUsuarios.Count > 0)
        {
            await db.Usuarios.AddRangeAsync(nuevosUsuarios, ct);
            await db.SaveChangesAsync(ct);
        }

        // ── 4. Tramos de ruta ─────────────────────────────────────────────────
        var tramosExistentes = await db.TramosRuta
            .IgnoreQueryFilters()
            .Select(t => new { t.RutaId, t.OrdenSecuencia })
            .ToListAsync(ct);

        var nuevosTramos = new List<TramoRuta>();

        void AgregarTramo(Guid id, Guid ruta, Guid origen, Guid destino, int orden, decimal km, int min)
        {
            if (!tramosExistentes.Any(x => x.RutaId == ruta && x.OrdenSecuencia == orden))
            {
                nuevosTramos.Add(new TramoRuta
                {
                    Id = id,
                    RutaId = ruta,
                    PuntoOrigenId = origen,
                    PuntoDestinoId = destino,
                    OrdenSecuencia = orden,
                    DistanciaKm = km,
                    TiempoBaseMinutos = min,
                    IsDeleted = false
                });
            }
        }

        // T01-PARAMILLO: UNET → Redoma El Punto → La Concordia
        AgregarTramo(Guid.Parse("44444444-4444-4444-4444-444444444401"), rT01, pUnet, pRedoma, 1, 3.40m, 12);
        AgregarTramo(Guid.Parse("44444444-4444-4444-4444-444444444402"), rT01, pRedoma, pConcordia, 2, 1.80m, 8);

        // A03-TARIBA: Táriba → Redoma El Punto
        AgregarTramo(Guid.Parse("44444444-4444-4444-4444-444444444403"), rA03, pTariba, pRedoma, 1, 5.20m, 18);

        // C02-CONCORDIA: UNET → 5ta Avenida → La Concordia
        AgregarTramo(Guid.Parse("44444444-4444-4444-4444-444444444404"), rC02, pUnet, pQuinta, 1, 2.60m, 10);
        AgregarTramo(Guid.Parse("44444444-4444-4444-4444-444444444405"), rC02, pQuinta, pConcordia, 2, 2.90m, 11);

        if (nuevosTramos.Count > 0)
        {
            await db.TramosRuta.AddRangeAsync(nuevosTramos, ct);
            await db.SaveChangesAsync(ct);
        }

        // ── 5. Franjas horarias (catálogo maestro) ────────────────────────────
        var franjasExistentes = await db.FranjasHorarias
            .IgnoreQueryFilters()
            .Select(f => f.CodigoFranja)
            .ToListAsync(ct);

        var nuevasFranjas = new List<FranjaHoraria>();

        void AgregarFranja(Guid id, string codigo, int hin, int hfin, decimal factor)
        {
            if (!franjasExistentes.Contains(codigo))
            {
                nuevasFranjas.Add(new FranjaHoraria
                {
                    Id = id,
                    CodigoFranja = codigo,
                    HoraInicio = TimeOnly.FromTimeSpan(new TimeSpan(hin, 0, 0)),
                    HoraFin = TimeOnly.FromTimeSpan(new TimeSpan(hfin, 0, 0)),
                    FactorMultiplicadorTrafico = factor,
                    IsDeleted = false
                });
            }
        }

        AgregarFranja(Guid.Parse("55555555-5555-5555-5555-555555555501"), "PICO-AM", 6, 9, 1.35m);
        AgregarFranja(Guid.Parse("55555555-5555-5555-5555-555555555502"), "VALLE-MD", 9, 16, 1.00m);
        AgregarFranja(Guid.Parse("55555555-5555-5555-5555-555555555503"), "PICO-PM", 16, 19, 1.40m);
        AgregarFranja(Guid.Parse("55555555-5555-5555-5555-555555555504"), "NOCTURNA", 19, 6, 1.15m);

        if (nuevasFranjas.Count > 0)
        {
            await db.FranjasHorarias.AddRangeAsync(nuevasFranjas, ct);
            await db.SaveChangesAsync(ct);
        }

        // ── 6. Incidencia de ejemplo (flujo Reportada → Verificada → Resuelta) ─
        var incidenciasExistentes = await db.IncidenciasViales
            .IgnoreQueryFilters()
            .Select(i => i.CodigoIncidencia)
            .ToListAsync(ct);

        if (!incidenciasExistentes.Contains("INC-20261204-01"))
        {
            var driverId = Guid.Parse("11111111-1111-1111-1111-111111111103");

            await db.IncidenciasViales.AddAsync(new IncidenciaVial
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666601"),
                CodigoIncidencia = "INC-20261204-01",
                RutaAfectadaId = rT01,
                ParaderoAfectadoId = pRedoma,
                ReportedByUserId = driverId,
                TipoAlerta = TipoAlerta.DesvioPorAtasco,
                Descripcion = "Atasco en la Redoma El Punto: las unidades de T01 se desvían por 5ta Avenida hasta que se restablezca el paso.",
                MinutosRetrasoAdicional = 15,
                Estado = EstadoIncidencia.Reportada,
                IsDeleted = false
            }, ct);

            // Se refleja el estado operativo en la ruta afectada.
            if (t01 is not null)
            {
                t01.TieneIncidente = true;
                t01.TipoAlertaActiva = TipoAlerta.DesvioPorAtasco;
                t01.MinutosRetraso = 15;
            }

            await db.SaveChangesAsync(ct);
        }
    }
}
