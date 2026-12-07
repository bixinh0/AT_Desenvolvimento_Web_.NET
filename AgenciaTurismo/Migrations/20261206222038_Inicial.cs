using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AgenciaTurismo.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    id_cliente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes", x => x.id_cliente);
                });

            migrationBuilder.CreateTable(
                name: "pacotes_turisticos",
                columns: table => new
                {
                    id_pacote_turistico = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    titulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    data_inicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    quantidade_dias = table.Column<int>(type: "int", nullable: false),
                    capacidade_maxima = table.Column<int>(type: "int", nullable: false),
                    preco = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pacotes_turisticos", x => x.id_pacote_turistico);
                });

            migrationBuilder.CreateTable(
                name: "paises_destino",
                columns: table => new
                {
                    id_pais_destino = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_paises_destino", x => x.id_pais_destino);
                });

            migrationBuilder.CreateTable(
                name: "reservas",
                columns: table => new
                {
                    id_reserva = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    data_reserva = table.Column<DateTime>(type: "datetime2", nullable: false),
                    quantidade_participantes = table.Column<int>(type: "int", nullable: false),
                    contato_emergencia = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    valor_total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    id_cliente = table.Column<int>(type: "int", nullable: false),
                    id_pacote_turistico = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reservas", x => x.id_reserva);
                    table.ForeignKey(
                        name: "FK_reservas_clientes_id_cliente",
                        column: x => x.id_cliente,
                        principalTable: "clientes",
                        principalColumn: "id_cliente",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reservas_pacotes_turisticos_id_pacote_turistico",
                        column: x => x.id_pacote_turistico,
                        principalTable: "pacotes_turisticos",
                        principalColumn: "id_pacote_turistico",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cidades_destino",
                columns: table => new
                {
                    id_cidade_destino = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    descricao = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    id_pais_destino = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cidades_destino", x => x.id_cidade_destino);
                    table.ForeignKey(
                        name: "FK_cidades_destino_paises_destino_id_pais_destino",
                        column: x => x.id_pais_destino,
                        principalTable: "paises_destino",
                        principalColumn: "id_pais_destino",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pacotes_destinos",
                columns: table => new
                {
                    id_pacote_turistico = table.Column<int>(type: "int", nullable: false),
                    id_cidade_destino = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pacotes_destinos", x => new { x.id_pacote_turistico, x.id_cidade_destino });
                    table.ForeignKey(
                        name: "FK_pacotes_destinos_cidades_destino_id_cidade_destino",
                        column: x => x.id_cidade_destino,
                        principalTable: "cidades_destino",
                        principalColumn: "id_cidade_destino",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_pacotes_destinos_pacotes_turisticos_id_pacote_turistico",
                        column: x => x.id_pacote_turistico,
                        principalTable: "pacotes_turisticos",
                        principalColumn: "id_pacote_turistico",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "clientes",
                columns: new[] { "id_cliente", "email", "nome" },
                values: new object[,]
                {
                    { 1, "ana.souza@email.com", "Ana Souza" },
                    { 2, "bruno.lima@email.com", "Bruno Lima" },
                    { 3, "carla.mendes@email.com", "Carla Mendes" }
                });

            migrationBuilder.InsertData(
                table: "pacotes_turisticos",
                columns: new[] { "id_pacote_turistico", "capacidade_maxima", "data_inicio", "preco", "quantidade_dias", "titulo" },
                values: new object[,]
                {
                    { 1, 20, new DateTime(2027, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 450.00m, 5, "Inverno na Serra Gaúcha" },
                    { 2, 30, new DateTime(2027, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 520.00m, 7, "Rio e Cataratas" },
                    { 3, 4, new DateTime(2027, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 680.00m, 6, "Patagônia Argentina" },
                    { 4, 25, new DateTime(2027, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 750.00m, 10, "Portugal Clássico" },
                    { 5, 15, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 900.00m, 8, "Primavera em Paris" }
                });

            migrationBuilder.InsertData(
                table: "paises_destino",
                columns: new[] { "id_pais_destino", "nome" },
                values: new object[,]
                {
                    { 1, "Brasil" },
                    { 2, "Argentina" },
                    { 3, "Portugal" },
                    { 4, "França" }
                });

            migrationBuilder.InsertData(
                table: "cidades_destino",
                columns: new[] { "id_cidade_destino", "descricao", "nome", "id_pais_destino" },
                values: new object[,]
                {
                    { 1, "Praias, Cristo Redentor e Pão de Açúcar", "Rio de Janeiro", 1 },
                    { 2, "Serra gaúcha, chocolate e clima europeu", "Gramado", 1 },
                    { 3, "Cataratas e usina de Itaipu", "Foz do Iguaçu", 1 },
                    { 4, "Tango, gastronomia e arquitetura", "Buenos Aires", 2 },
                    { 5, "Neve, lagos e montanhas", "Bariloche", 2 },
                    { 6, "Bairros históricos e o rio Tejo", "Lisboa", 3 },
                    { 7, "Vinho do Porto e a Ribeira", "Porto", 3 },
                    { 8, "Torre Eiffel e museus", "Paris", 4 }
                });

            migrationBuilder.InsertData(
                table: "reservas",
                columns: new[] { "id_reserva", "id_cliente", "contato_emergencia", "data_reserva", "id_pacote_turistico", "quantidade_participantes", "valor_total" },
                values: new object[,]
                {
                    { 1, 1, "Marcos Souza", new DateTime(2026, 11, 20, 10, 30, 0, 0, DateTimeKind.Unspecified), 3, 2, 8160.00m },
                    { 2, 2, "Paula Lima", new DateTime(2026, 11, 25, 15, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, 4080.00m },
                    { 3, 3, "Rafael Mendes", new DateTime(2026, 12, 1, 9, 45, 0, 0, DateTimeKind.Unspecified), 1, 2, 4500.00m }
                });

            migrationBuilder.InsertData(
                table: "pacotes_destinos",
                columns: new[] { "id_cidade_destino", "id_pacote_turistico" },
                values: new object[,]
                {
                    { 2, 1 },
                    { 1, 2 },
                    { 3, 2 },
                    { 4, 3 },
                    { 5, 3 },
                    { 6, 4 },
                    { 7, 4 },
                    { 8, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_cidades_destino_id_pais_destino",
                table: "cidades_destino",
                column: "id_pais_destino");

            migrationBuilder.CreateIndex(
                name: "IX_pacotes_destinos_id_cidade_destino",
                table: "pacotes_destinos",
                column: "id_cidade_destino");

            migrationBuilder.CreateIndex(
                name: "IX_reservas_id_cliente_id_pacote_turistico",
                table: "reservas",
                columns: new[] { "id_cliente", "id_pacote_turistico" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_reservas_id_pacote_turistico",
                table: "reservas",
                column: "id_pacote_turistico");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "pacotes_destinos");

            migrationBuilder.DropTable(
                name: "reservas");

            migrationBuilder.DropTable(
                name: "cidades_destino");

            migrationBuilder.DropTable(
                name: "clientes");

            migrationBuilder.DropTable(
                name: "pacotes_turisticos");

            migrationBuilder.DropTable(
                name: "paises_destino");
        }
    }
}
