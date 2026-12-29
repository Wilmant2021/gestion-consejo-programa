using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gestionConsejoProgramaWeb.Migrations.RequestsDb
{
    /// <inheritdoc />
    public partial class CrearSolicitudes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Acta",
                schema: "requests",
                columns: table => new
                {
                    id_acta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numero_acta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    fecha_reunion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    resumen = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Acta", x => x.id_acta);
                });

            migrationBuilder.CreateTable(
                name: "Solicitud",
                schema: "requests",
                columns: table => new
                {
                    id_solicitud = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    asunto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    id_estudiante = table.Column<int>(type: "int", nullable: false),
                    estado = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Radicada"),
                    id_sub_tipo_solicitud = table.Column<int>(type: "int", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Solicitud", x => x.id_solicitud);
                    table.ForeignKey(
                        name: "FK_Solicitud_Sub_tipo_solicitud_id_sub_tipo_solicitud",
                        column: x => x.id_sub_tipo_solicitud,
                        principalSchema: "requests",
                        principalTable: "Sub_tipo_solicitud",
                        principalColumn: "id_sub_tipo_solicitud",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Archivo",
                schema: "requests",
                columns: table => new
                {
                    id_archivo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_original = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ruta_almacenamiento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    fecha_subida = table.Column<DateTime>(type: "datetime2", nullable: false),
                    id_solicitud = table.Column<int>(type: "int", nullable: false),
                    estado = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: "Activo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Archivo", x => x.id_archivo);
                    table.ForeignKey(
                        name: "FK_Archivo_Solicitud_id_solicitud",
                        column: x => x.id_solicitud,
                        principalSchema: "requests",
                        principalTable: "Solicitud",
                        principalColumn: "id_solicitud",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Auditoria_solicitud",
                schema: "requests",
                columns: table => new
                {
                    id_auditoria_solicitud = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_solicitud = table.Column<int>(type: "int", nullable: false),
                    id_usuario = table.Column<int>(type: "int", nullable: false),
                    accion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    fecha_cambio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    campo_modificado = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    valor_anterior = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    valor_nuevo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    motivo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Auditoria_solicitud", x => x.id_auditoria_solicitud);
                    table.ForeignKey(
                        name: "FK_Auditoria_solicitud_Solicitud_id_solicitud",
                        column: x => x.id_solicitud,
                        principalSchema: "requests",
                        principalTable: "Solicitud",
                        principalColumn: "id_solicitud",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Informacion_adicional_solicitud",
                schema: "requests",
                columns: table => new
                {
                    id_informacion_adicional_solicitud = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_solicitud = table.Column<int>(type: "int", nullable: false),
                    id_usuario = table.Column<int>(type: "int", nullable: false),
                    tipo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    mensaje = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    fecha_envio = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Informacion_adicional_solicitud", x => x.id_informacion_adicional_solicitud);
                    table.ForeignKey(
                        name: "FK_Informacion_adicional_solicitud_Solicitud_id_solicitud",
                        column: x => x.id_solicitud,
                        principalSchema: "requests",
                        principalTable: "Solicitud",
                        principalColumn: "id_solicitud",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Solicitud_acta",
                schema: "requests",
                columns: table => new
                {
                    id_solicitud = table.Column<int>(type: "int", nullable: false),
                    id_acta = table.Column<int>(type: "int", nullable: false),
                    resultado = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Solicitud_acta", x => new { x.id_solicitud, x.id_acta });
                    table.ForeignKey(
                        name: "FK_Solicitud_acta_Acta_id_acta",
                        column: x => x.id_acta,
                        principalSchema: "requests",
                        principalTable: "Acta",
                        principalColumn: "id_acta",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Solicitud_acta_Solicitud_id_solicitud",
                        column: x => x.id_solicitud,
                        principalSchema: "requests",
                        principalTable: "Solicitud",
                        principalColumn: "id_solicitud",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Archivo_id_solicitud",
                schema: "requests",
                table: "Archivo",
                column: "id_solicitud");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_solicitud_id_solicitud",
                schema: "requests",
                table: "Auditoria_solicitud",
                column: "id_solicitud");

            migrationBuilder.CreateIndex(
                name: "IX_Informacion_adicional_solicitud_id_solicitud",
                schema: "requests",
                table: "Informacion_adicional_solicitud",
                column: "id_solicitud");

            migrationBuilder.CreateIndex(
                name: "IX_Solicitud_id_sub_tipo_solicitud",
                schema: "requests",
                table: "Solicitud",
                column: "id_sub_tipo_solicitud");

            migrationBuilder.CreateIndex(
                name: "IX_Solicitud_acta_id_acta",
                schema: "requests",
                table: "Solicitud_acta",
                column: "id_acta");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Archivo",
                schema: "requests");

            migrationBuilder.DropTable(
                name: "Auditoria_solicitud",
                schema: "requests");

            migrationBuilder.DropTable(
                name: "Informacion_adicional_solicitud",
                schema: "requests");

            migrationBuilder.DropTable(
                name: "Solicitud_acta",
                schema: "requests");

            migrationBuilder.DropTable(
                name: "Acta",
                schema: "requests");

            migrationBuilder.DropTable(
                name: "Solicitud",
                schema: "requests");
        }
    }
}
