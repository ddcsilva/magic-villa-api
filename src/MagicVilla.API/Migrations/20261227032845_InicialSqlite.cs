using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MagicVilla.API.Migrations
{
    /// <inheritdoc />
    public partial class InicialSqlite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Vilas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    NomeNormalizado = table.Column<string>(type: "TEXT", nullable: false),
                    Detalhes = table.Column<string>(type: "TEXT", nullable: true),
                    Tarifa = table.Column<decimal>(type: "TEXT", nullable: false),
                    MetrosQuadrados = table.Column<int>(type: "INTEGER", nullable: false),
                    Ocupacao = table.Column<int>(type: "INTEGER", nullable: false),
                    UrlDaImagem = table.Column<string>(type: "TEXT", nullable: false),
                    Comodidade = table.Column<string>(type: "TEXT", nullable: true),
                    DataCriacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vilas", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Vilas",
                columns: new[] { "Id", "Comodidade", "DataAtualizacao", "DataCriacao", "Detalhes", "MetrosQuadrados", "Nome", "NomeNormalizado", "Ocupacao", "Tarifa", "UrlDaImagem" },
                values: new object[,]
                {
                    { 1, "Ar condicionado, TV, Frigobar, Cama King Size, Banheira de Hidromassagem", new DateTime(2023, 7, 6, 21, 52, 19, 0, DateTimeKind.Utc), new DateTime(2023, 7, 6, 21, 52, 19, 0, DateTimeKind.Utc), "Vila com vista para a piscina", 100, "Vista da Piscina", "VISTA DA PISCINA", 2, 1000m, "https://dotnetmastery.com/bluevillaimages/villa1.jpg" },
                    { 2, "Ar condicionado, TV, Frigobar, Cama King Size, Banheira de Hidromassagem", new DateTime(2023, 7, 6, 21, 52, 19, 0, DateTimeKind.Utc), new DateTime(2023, 7, 6, 21, 52, 19, 0, DateTimeKind.Utc), "Vila com vista para o lago", 200, "Vista do Lago", "VISTA DO LAGO", 4, 2000m, "https://dotnetmastery.com/bluevillaimages/villa2.jpg" },
                    { 3, "Ar condicionado, TV, Frigobar, Cama King Size, Banheira de Hidromassagem", new DateTime(2023, 7, 6, 21, 52, 19, 0, DateTimeKind.Utc), new DateTime(2023, 7, 6, 21, 52, 19, 0, DateTimeKind.Utc), "Vila com vista para o mar", 300, "Vista do Mar", "VISTA DO MAR", 6, 3000m, "https://dotnetmastery.com/bluevillaimages/villa3.jpg" },
                    { 4, "Ar condicionado, TV, Frigobar, Cama King Size, Banheira de Hidromassagem", new DateTime(2023, 7, 6, 21, 52, 19, 0, DateTimeKind.Utc), new DateTime(2023, 7, 6, 21, 52, 19, 0, DateTimeKind.Utc), "Vila com vista para o jardim", 400, "Vista do Jardim", "VISTA DO JARDIM", 8, 4000m, "https://dotnetmastery.com/bluevillaimages/villa4.jpg" },
                    { 5, "Ar condicionado, TV, Frigobar, Cama King Size, Banheira de Hidromassagem", new DateTime(2023, 7, 6, 21, 52, 19, 0, DateTimeKind.Utc), new DateTime(2023, 7, 6, 21, 52, 19, 0, DateTimeKind.Utc), "Vila com vista para a montanha", 500, "Vista da Montanha", "VISTA DA MONTANHA", 10, 5000m, "https://dotnetmastery.com/bluevillaimages/villa5.jpg" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vilas_NomeNormalizado",
                table: "Vilas",
                column: "NomeNormalizado",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Vilas");
        }
    }
}
