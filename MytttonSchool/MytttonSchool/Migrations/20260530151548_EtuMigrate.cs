using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MytttonSchool.Migrations
{
    /// <inheritdoc />
    public partial class EtuMigrate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbEtu",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    prenom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    adresse = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    imgURL = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    dateAjout = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbEtu", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbEtu");
        }
    }
}
