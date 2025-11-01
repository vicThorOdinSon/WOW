using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WOW.Migrations
{
    /// <inheritdoc />
    public partial class CreacionWOWDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Heroes",
                columns: table => new
                {
                    CodigoHeroe = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Raza = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Clase = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reino = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Correo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NivelPoder = table.Column<int>(type: "int", nullable: false),
                    ArmaPrincipal = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Gremio = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Heroes", x => x.CodigoHeroe);
                });

            migrationBuilder.CreateTable(
                name: "Maestros",
                columns: table => new
                {
                    CodigoMaestro = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Linaje = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CanalComunicacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Especialidad = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    NumeroSelloMagico = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Horarios = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AniosExperiencia = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Maestros", x => x.CodigoMaestro);
                });

            migrationBuilder.CreateTable(
                name: "Misiones",
                columns: table => new
                {
                    CodigoMision = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Dificultad = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    Recompensa = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CodigoHeroe = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaAsignacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaLimite = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HeroeCodigoHeroe = table.Column<string>(type: "nvarchar(10)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Misiones", x => x.CodigoMision);
                    table.ForeignKey(
                        name: "FK_Misiones_Heroes_HeroeCodigoHeroe",
                        column: x => x.HeroeCodigoHeroe,
                        principalTable: "Heroes",
                        principalColumn: "CodigoHeroe");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Misiones_HeroeCodigoHeroe",
                table: "Misiones",
                column: "HeroeCodigoHeroe");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Maestros");

            migrationBuilder.DropTable(
                name: "Misiones");

            migrationBuilder.DropTable(
                name: "Heroes");
        }
    }
}
