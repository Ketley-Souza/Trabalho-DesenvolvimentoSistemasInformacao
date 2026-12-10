using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arena.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddQuadraDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Capacidade",
                table: "Quadras",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "HorarioAbertura",
                table: "Quadras",
                type: "time without time zone",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "HorarioFechamento",
                table: "Quadras",
                type: "time without time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoPiso",
                table: "Quadras",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Quadras_Capacidade",
                table: "Quadras",
                sql: "\"Capacidade\" IS NULL OR \"Capacidade\" BETWEEN 1 AND 1000");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Quadras_HorarioFuncionamento",
                table: "Quadras",
                sql: "(\"HorarioAbertura\" IS NULL AND \"HorarioFechamento\" IS NULL) OR " +
                     "(\"HorarioAbertura\" IS NOT NULL AND \"HorarioFechamento\" IS NOT NULL AND " +
                     "\"HorarioAbertura\" < \"HorarioFechamento\")");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Quadras_Capacidade",
                table: "Quadras");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Quadras_HorarioFuncionamento",
                table: "Quadras");

            migrationBuilder.DropColumn(
                name: "Capacidade",
                table: "Quadras");

            migrationBuilder.DropColumn(
                name: "HorarioAbertura",
                table: "Quadras");

            migrationBuilder.DropColumn(
                name: "HorarioFechamento",
                table: "Quadras");

            migrationBuilder.DropColumn(
                name: "TipoPiso",
                table: "Quadras");
        }
    }
}
