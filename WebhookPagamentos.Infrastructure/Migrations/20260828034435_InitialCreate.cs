using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebhookPagamentos.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EventosLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdTransacao = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdContrato = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DataPagamento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DataRecebimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Processado = table.Column<bool>(type: "bit", nullable: false),
                    ErroProcessamento = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventosLog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StatusContratos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdContrato = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SaldoRestante = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UltimaAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusContratos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventosLog_IdContrato",
                table: "EventosLog",
                column: "IdContrato");

            migrationBuilder.CreateIndex(
                name: "IX_EventosLog_IdTransacao",
                table: "EventosLog",
                column: "IdTransacao",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EventosLog_Status",
                table: "EventosLog",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_StatusContratos_IdContrato",
                table: "StatusContratos",
                column: "IdContrato",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventosLog");

            migrationBuilder.DropTable(
                name: "StatusContratos");
        }
    }
}
