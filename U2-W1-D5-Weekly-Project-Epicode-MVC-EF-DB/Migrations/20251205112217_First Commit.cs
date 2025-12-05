using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Migrations
{
    /// <inheritdoc />
    public partial class FirstCommit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Trasgressori",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Cognome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Indirizzo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Citta = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CAP = table.Column<int>(type: "int", nullable: false),
                    CF = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trasgressori", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Violazioni",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Descrizione = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Violazioni", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Verbali",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataViolazione = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IndirizzoViolazione = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NominativoAgente = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DataTrascrizioneVerbale = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Importo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DecurtamentoPunti = table.Column<int>(type: "int", nullable: false),
                    IdTrasgressore = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdViolazione = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Verbali", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Verbali_Trasgressori_IdTrasgressore",
                        column: x => x.IdTrasgressore,
                        principalTable: "Trasgressori",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Verbali_Violazioni_IdViolazione",
                        column: x => x.IdViolazione,
                        principalTable: "Violazioni",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Verbali_IdTrasgressore",
                table: "Verbali",
                column: "IdTrasgressore");

            migrationBuilder.CreateIndex(
                name: "IX_Verbali_IdViolazione",
                table: "Verbali",
                column: "IdViolazione");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Verbali");

            migrationBuilder.DropTable(
                name: "Trasgressori");

            migrationBuilder.DropTable(
                name: "Violazioni");
        }
    }
}
