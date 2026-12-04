using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gestionConsejoProgramaWeb.Migrations.RequestsDb
{
    /// <inheritdoc />
    public partial class AgregarEstadoYActualizarSolicitudes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sub_tipo_solicitud_Tipo_solicitud_id_tipo_soliciud",
                schema: "requests",
                table: "Sub_tipo_solicitud");

            migrationBuilder.RenameColumn(
                name: "drescripcion",
                schema: "requests",
                table: "Tipo_solicitud",
                newName: "descripcion");

            migrationBuilder.RenameColumn(
                name: "id_tipo_soliciud",
                schema: "requests",
                table: "Sub_tipo_solicitud",
                newName: "id_tipo_solicitud");

            migrationBuilder.RenameIndex(
                name: "IX_Sub_tipo_solicitud_id_tipo_soliciud",
                schema: "requests",
                table: "Sub_tipo_solicitud",
                newName: "IX_Sub_tipo_solicitud_id_tipo_solicitud");

            migrationBuilder.AddColumn<string>(
                name: "estado",
                schema: "requests",
                table: "Tipo_solicitud",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Activo");

            migrationBuilder.AddColumn<string>(
                name: "estado",
                schema: "requests",
                table: "Sub_tipo_solicitud",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Activo");

            migrationBuilder.AddForeignKey(
                name: "FK_Sub_tipo_solicitud_Tipo_solicitud_id_tipo_solicitud",
                schema: "requests",
                table: "Sub_tipo_solicitud",
                column: "id_tipo_solicitud",
                principalSchema: "requests",
                principalTable: "Tipo_solicitud",
                principalColumn: "id_tipo_solicitud",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sub_tipo_solicitud_Tipo_solicitud_id_tipo_solicitud",
                schema: "requests",
                table: "Sub_tipo_solicitud");

            migrationBuilder.DropColumn(
                name: "estado",
                schema: "requests",
                table: "Tipo_solicitud");

            migrationBuilder.DropColumn(
                name: "estado",
                schema: "requests",
                table: "Sub_tipo_solicitud");

            migrationBuilder.RenameColumn(
                name: "descripcion",
                schema: "requests",
                table: "Tipo_solicitud",
                newName: "drescripcion");

            migrationBuilder.RenameColumn(
                name: "id_tipo_solicitud",
                schema: "requests",
                table: "Sub_tipo_solicitud",
                newName: "id_tipo_soliciud");

            migrationBuilder.RenameIndex(
                name: "IX_Sub_tipo_solicitud_id_tipo_solicitud",
                schema: "requests",
                table: "Sub_tipo_solicitud",
                newName: "IX_Sub_tipo_solicitud_id_tipo_soliciud");

            migrationBuilder.AddForeignKey(
                name: "FK_Sub_tipo_solicitud_Tipo_solicitud_id_tipo_soliciud",
                schema: "requests",
                table: "Sub_tipo_solicitud",
                column: "id_tipo_soliciud",
                principalSchema: "requests",
                principalTable: "Tipo_solicitud",
                principalColumn: "id_tipo_solicitud",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
