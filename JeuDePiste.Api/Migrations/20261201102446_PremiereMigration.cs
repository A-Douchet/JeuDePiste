using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JeuDePiste.Api.Migrations
{
    /// <inheritdoc />
    public partial class PremiereMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Aventures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Presentation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionRegles = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NombreIndicesParEnigme = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aventures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Enigmes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AventureId = table.Column<int>(type: "int", nullable: false),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Titre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Enonce = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Reponses = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Indices = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enigmes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enigmes_Aventures_AventureId",
                        column: x => x.AventureId,
                        principalTable: "Aventures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Parties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AventureId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Parties_Aventures_AventureId",
                        column: x => x.AventureId,
                        principalTable: "Aventures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Recompenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnigmeId = table.Column<int>(type: "int", nullable: false),
                    TypeDeRecompense = table.Column<int>(type: "int", nullable: false),
                    Contenu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstPerdueSiIndiceUtilise = table.Column<bool>(type: "bit", nullable: false),
                    EstPerdueSiEnigmeNonResolue = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recompenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recompenses_Enigmes_EnigmeId",
                        column: x => x.EnigmeId,
                        principalTable: "Enigmes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProgressionsEnigmes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartieId = table.Column<int>(type: "int", nullable: false),
                    EnigmeId = table.Column<int>(type: "int", nullable: false),
                    Statut = table.Column<int>(type: "int", nullable: false),
                    NombreIndicesUtilises = table.Column<int>(type: "int", nullable: false),
                    NombreTentatives = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProgressionsEnigmes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProgressionsEnigmes_Enigmes_EnigmeId",
                        column: x => x.EnigmeId,
                        principalTable: "Enigmes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProgressionsEnigmes_Parties_PartieId",
                        column: x => x.PartieId,
                        principalTable: "Parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Enigmes_AventureId",
                table: "Enigmes",
                column: "AventureId");

            migrationBuilder.CreateIndex(
                name: "IX_Parties_AventureId",
                table: "Parties",
                column: "AventureId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgressionsEnigmes_EnigmeId",
                table: "ProgressionsEnigmes",
                column: "EnigmeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgressionsEnigmes_PartieId",
                table: "ProgressionsEnigmes",
                column: "PartieId");

            migrationBuilder.CreateIndex(
                name: "IX_Recompenses_EnigmeId",
                table: "Recompenses",
                column: "EnigmeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProgressionsEnigmes");

            migrationBuilder.DropTable(
                name: "Recompenses");

            migrationBuilder.DropTable(
                name: "Parties");

            migrationBuilder.DropTable(
                name: "Enigmes");

            migrationBuilder.DropTable(
                name: "Aventures");
        }
    }
}
