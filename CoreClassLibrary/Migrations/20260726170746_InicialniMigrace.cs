using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoreClassLibrary.Migrations
{
    /// <inheritdoc />
    public partial class InicialniMigrace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Data",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Hodnota = table.Column<DateTime>(type: "Date", nullable: false),
                    Vikend = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Data", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Znacky",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazev = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Znacky", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Modely",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdZnacka = table.Column<int>(type: "int", nullable: false),
                    Nazev = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ZnackaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modely", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Modely_Znacky_ZnackaId",
                        column: x => x.ZnackaId,
                        principalTable: "Znacky",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Polozky",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdModel = table.Column<int>(type: "int", nullable: false),
                    IdDatum = table.Column<int>(type: "int", nullable: false),
                    Cena = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Dph = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ModelId = table.Column<int>(type: "int", nullable: false),
                    DatumId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Polozky", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Polozky_Data_DatumId",
                        column: x => x.DatumId,
                        principalTable: "Data",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Polozky_Modely_ModelId",
                        column: x => x.ModelId,
                        principalTable: "Modely",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Modely_ZnackaId",
                table: "Modely",
                column: "ZnackaId");

            migrationBuilder.CreateIndex(
                name: "IX_Polozky_DatumId",
                table: "Polozky",
                column: "DatumId");

            migrationBuilder.CreateIndex(
                name: "IX_Polozky_ModelId",
                table: "Polozky",
                column: "ModelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Polozky");

            migrationBuilder.DropTable(
                name: "Data");

            migrationBuilder.DropTable(
                name: "Modely");

            migrationBuilder.DropTable(
                name: "Znacky");
        }
    }
}
