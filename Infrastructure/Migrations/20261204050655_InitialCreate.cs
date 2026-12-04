using System;
using System.Net;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "audit_logs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    EntityName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Action = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ChangesJson = table.Column<string>(type: "jsonb", nullable: false),
                    IpAddress = table.Column<IPAddress>(type: "inet", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_audit_logs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "franjas_horarias",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CodigoFranja = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeOnly>(type: "time", nullable: false),
                    FactorMultiplicadorTrafico = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_franjas_horarias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "puntos_red",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CodigoPunto = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Latitud = table.Column<decimal>(type: "numeric(10,8)", precision: 10, scale: 8, nullable: false),
                    Longitud = table.Column<decimal>(type: "numeric(11,8)", precision: 11, scale: 8, nullable: false),
                    TipoPunto = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ZonaSector = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PermiteTransbordo = table.Column<bool>(type: "boolean", nullable: true),
                    CapacidadAndenes = table.Column<int>(type: "integer", nullable: true),
                    TieneControlManual = table.Column<bool>(type: "boolean", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_puntos_red", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "rutas_transporte",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CodigoRuta = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    NombreComercial = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    TipoServicio = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    TarifaBase = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    FrecuenciaMinutos = table.Column<int>(type: "integer", nullable: false),
                    Activa = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    TieneIncidente = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TipoAlertaActiva = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    MinutosRetraso = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    RutaAlternativaId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rutas_transporte", x => x.Id);
                    table.ForeignKey(
                        name: "FK_rutas_transporte_rutas_transporte_RutaAlternativaId",
                        column: x => x.RutaAlternativaId,
                        principalTable: "rutas_transporte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tramos_ruta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RutaId = table.Column<Guid>(type: "uuid", nullable: false),
                    PuntoOrigenId = table.Column<Guid>(type: "uuid", nullable: false),
                    PuntoDestinoId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrdenSecuencia = table.Column<int>(type: "integer", nullable: false),
                    DistanciaKm = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    TiempoBaseMinutos = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tramos_ruta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tramos_ruta_puntos_red_PuntoDestinoId",
                        column: x => x.PuntoDestinoId,
                        principalTable: "puntos_red",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tramos_ruta_puntos_red_PuntoOrigenId",
                        column: x => x.PuntoOrigenId,
                        principalTable: "puntos_red",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tramos_ruta_rutas_transporte_RutaId",
                        column: x => x.RutaId,
                        principalTable: "rutas_transporte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CodigoUsuario = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    NombreCompleto = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Rol = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    PasswordSalt = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    CodigoLicencia = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    RutaAsignadaId = table.Column<Guid>(type: "uuid", nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_usuarios_rutas_transporte_RutaAsignadaId",
                        column: x => x.RutaAsignadaId,
                        principalTable: "rutas_transporte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "incidencias_viales",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CodigoIncidencia = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    RutaAfectadaId = table.Column<Guid>(type: "uuid", nullable: false),
                    ParaderoAfectadoId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReportedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    TipoAlerta = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    MinutosRetrasoAdicional = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "Reportada"),
                    VerifiedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    VerifiedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResolvedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_incidencias_viales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_incidencias_viales_puntos_red_ParaderoAfectadoId",
                        column: x => x.ParaderoAfectadoId,
                        principalTable: "puntos_red",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_incidencias_viales_rutas_transporte_RutaAfectadaId",
                        column: x => x.RutaAfectadaId,
                        principalTable: "rutas_transporte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_incidencias_viales_usuarios_ReportedByUserId",
                        column: x => x.ReportedByUserId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_incidencias_viales_usuarios_VerifiedByUserId",
                        column: x => x.VerifiedByUserId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "planificaciones_viaje",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CodigoTicketConsulta = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uuid", nullable: false),
                    ParaderoOrigenId = table.Column<Guid>(type: "uuid", nullable: false),
                    ParaderoDestinoId = table.Column<Guid>(type: "uuid", nullable: false),
                    RutaAsignadaId = table.Column<Guid>(type: "uuid", nullable: false),
                    FranjaHorariaId = table.Column<Guid>(type: "uuid", nullable: false),
                    TiempoEstimadoTotalMin = table.Column<int>(type: "integer", nullable: false),
                    CostoTotalTarifa = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "Calculado"),
                    IniciadoAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_planificaciones_viaje", x => x.Id);
                    table.CheckConstraint("ck_planificacion_origen_distinto_destino", "\"ParaderoOrigenId\" <> \"ParaderoDestinoId\"");
                    table.ForeignKey(
                        name: "FK_planificaciones_viaje_franjas_horarias_FranjaHorariaId",
                        column: x => x.FranjaHorariaId,
                        principalTable: "franjas_horarias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_planificaciones_viaje_puntos_red_ParaderoDestinoId",
                        column: x => x.ParaderoDestinoId,
                        principalTable: "puntos_red",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_planificaciones_viaje_puntos_red_ParaderoOrigenId",
                        column: x => x.ParaderoOrigenId,
                        principalTable: "puntos_red",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_planificaciones_viaje_rutas_transporte_RutaAsignadaId",
                        column: x => x.RutaAsignadaId,
                        principalTable: "rutas_transporte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_planificaciones_viaje_usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_audit_logs_CreatedAt",
                table: "audit_logs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_audit_logs_EntityName",
                table: "audit_logs",
                column: "EntityName");

            migrationBuilder.CreateIndex(
                name: "IX_franjas_horarias_CodigoFranja",
                table: "franjas_horarias",
                column: "CodigoFranja",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_incidencias_viales_CodigoIncidencia",
                table: "incidencias_viales",
                column: "CodigoIncidencia",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_incidencias_viales_ParaderoAfectadoId",
                table: "incidencias_viales",
                column: "ParaderoAfectadoId");

            migrationBuilder.CreateIndex(
                name: "IX_incidencias_viales_ReportedByUserId",
                table: "incidencias_viales",
                column: "ReportedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_incidencias_viales_RutaAfectadaId_Estado",
                table: "incidencias_viales",
                columns: new[] { "RutaAfectadaId", "Estado" });

            migrationBuilder.CreateIndex(
                name: "IX_incidencias_viales_VerifiedByUserId",
                table: "incidencias_viales",
                column: "VerifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_planificaciones_viaje_CodigoTicketConsulta",
                table: "planificaciones_viaje",
                column: "CodigoTicketConsulta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_planificaciones_viaje_FranjaHorariaId",
                table: "planificaciones_viaje",
                column: "FranjaHorariaId");

            migrationBuilder.CreateIndex(
                name: "IX_planificaciones_viaje_ParaderoDestinoId",
                table: "planificaciones_viaje",
                column: "ParaderoDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_planificaciones_viaje_ParaderoOrigenId",
                table: "planificaciones_viaje",
                column: "ParaderoOrigenId");

            migrationBuilder.CreateIndex(
                name: "IX_planificaciones_viaje_RutaAsignadaId",
                table: "planificaciones_viaje",
                column: "RutaAsignadaId");

            migrationBuilder.CreateIndex(
                name: "IX_planificaciones_viaje_UsuarioId",
                table: "planificaciones_viaje",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_puntos_red_CodigoPunto",
                table: "puntos_red",
                column: "CodigoPunto",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rutas_transporte_CodigoRuta",
                table: "rutas_transporte",
                column: "CodigoRuta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rutas_transporte_RutaAlternativaId",
                table: "rutas_transporte",
                column: "RutaAlternativaId");

            migrationBuilder.CreateIndex(
                name: "IX_tramos_ruta_PuntoDestinoId",
                table: "tramos_ruta",
                column: "PuntoDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_tramos_ruta_PuntoOrigenId",
                table: "tramos_ruta",
                column: "PuntoOrigenId");

            migrationBuilder.CreateIndex(
                name: "IX_tramos_ruta_RutaId_OrdenSecuencia",
                table: "tramos_ruta",
                columns: new[] { "RutaId", "OrdenSecuencia" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_CodigoUsuario",
                table: "usuarios",
                column: "CodigoUsuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_RutaAsignadaId",
                table: "usuarios",
                column: "RutaAsignadaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "audit_logs");

            migrationBuilder.DropTable(
                name: "incidencias_viales");

            migrationBuilder.DropTable(
                name: "planificaciones_viaje");

            migrationBuilder.DropTable(
                name: "tramos_ruta");

            migrationBuilder.DropTable(
                name: "franjas_horarias");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "puntos_red");

            migrationBuilder.DropTable(
                name: "rutas_transporte");
        }
    }
}
