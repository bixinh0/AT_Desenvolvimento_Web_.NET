using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgenciaTurismo.Migrations
{
    /// <inheritdoc />
    public partial class ExclusaoLogicaCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "deleted_at",
                table: "clientes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "clientes",
                keyColumn: "id_cliente",
                keyValue: 1,
                column: "deleted_at",
                value: null);

            migrationBuilder.UpdateData(
                table: "clientes",
                keyColumn: "id_cliente",
                keyValue: 2,
                column: "deleted_at",
                value: null);

            migrationBuilder.UpdateData(
                table: "clientes",
                keyColumn: "id_cliente",
                keyValue: 3,
                column: "deleted_at",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "deleted_at",
                table: "clientes");
        }
    }
}
