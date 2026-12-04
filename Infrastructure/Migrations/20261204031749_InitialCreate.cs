using System;
using Microsoft.EntityFrameworkCore.Migrations;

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
                    TipoIncidente = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "Ninguno"),
                    MinutosRetraso = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    RutaAlternativaId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReportadoPorUsuarioId = table.Column<Guid>(type: "uuid", nullable: true),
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
                    CodigoLicencia = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    RutaAsignadaId = table.Column<Guid>(type: "uuid", nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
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
                name: "IX_rutas_transporte_ReportadoPorUsuarioId",
                table: "rutas_transporte",
                column: "ReportadoPorUsuarioId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_rutas_transporte_usuarios_ReportadoPorUsuarioId",
                table: "rutas_transporte",
                column: "ReportadoPorUsuarioId",
                principalTable: "usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_rutas_transporte_usuarios_ReportadoPorUsuarioId",
                table: "rutas_transporte");

            migrationBuilder.DropTable(
                name: "tramos_ruta");

            migrationBuilder.DropTable(
                name: "puntos_red");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "rutas_transporte");
        }
    }
}
