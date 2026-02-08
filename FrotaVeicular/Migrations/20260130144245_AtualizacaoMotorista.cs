using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrotaVeicular.Migrations
{
    /// <inheritdoc />
    public partial class AtualizacaoMotorista : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ValidadeDaCNH",
                table: "Motoristas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ValidadeDaCNH",
                table: "Motoristas");
        }
    }
}
