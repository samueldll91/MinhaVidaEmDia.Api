using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaVidaEmDia.Api.Migrations
{
    /// <inheritdoc />
    public partial class ContasDoMes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Maximo",
                table: "Perguntas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Minimo",
                table: "Perguntas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PerguntaDiaId",
                table: "ModelosTarefa",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ModelosTarefa_PerguntaDiaId",
                table: "ModelosTarefa",
                column: "PerguntaDiaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ModelosTarefa_Perguntas_PerguntaDiaId",
                table: "ModelosTarefa",
                column: "PerguntaDiaId",
                principalTable: "Perguntas",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ModelosTarefa_Perguntas_PerguntaDiaId",
                table: "ModelosTarefa");

            migrationBuilder.DropIndex(
                name: "IX_ModelosTarefa_PerguntaDiaId",
                table: "ModelosTarefa");

            migrationBuilder.DropColumn(
                name: "Maximo",
                table: "Perguntas");

            migrationBuilder.DropColumn(
                name: "Minimo",
                table: "Perguntas");

            migrationBuilder.DropColumn(
                name: "PerguntaDiaId",
                table: "ModelosTarefa");
        }
    }
}
