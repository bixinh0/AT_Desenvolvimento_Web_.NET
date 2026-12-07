using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenciaTurismo.Data.Configurations
{
    public class PacoteTuristicoConfiguration : IEntityTypeConfiguration<PacoteTuristico>
    {
        public void Configure(EntityTypeBuilder<PacoteTuristico> builder)
        {

            builder.ToTable("pacotes_turisticos");

            builder.HasKey(p => p.PacoteTuristicoId);

            builder.Property(p => p.PacoteTuristicoId).HasColumnName("id_pacote_turistico");
            builder.Property(p => p.Titulo).HasColumnName("titulo").HasMaxLength(100).IsRequired();
            builder.Property(p => p.DataInicio).HasColumnName("data_inicio").IsRequired();
            builder.Property(p => p.QuantidadeDias).HasColumnName("quantidade_dias").IsRequired();
            builder.Property(p => p.CapacidadeMaxima).HasColumnName("capacidade_maxima").IsRequired();
            builder.Property(p => p.Preco).HasColumnName("preco").HasPrecision(18, 2);

            // Relacionamento N:N -> um pacote inclui vários destinos e uma cidade está em vários pacotes
            // O EF cria a tabela intermediária pacotes_destinos com as duas chaves estrangeiras
            builder.HasMany(p => p.Destinos)
                .WithMany(c => c.Pacotes)
                .UsingEntity<Dictionary<string, object>>(
                    "pacotes_destinos",
                    j => j.HasOne<CidadeDestino>().WithMany().HasForeignKey("id_cidade_destino"),
                    j => j.HasOne<PacoteTuristico>().WithMany().HasForeignKey("id_pacote_turistico"),
                    j => {
                        j.ToTable("pacotes_destinos");
                        j.HasKey("id_pacote_turistico", "id_cidade_destino");

                        // Destinos de cada pacote (tabela intermediária)
                        j.HasData(
                            new { id_pacote_turistico = 1, id_cidade_destino = 2 },
                            new { id_pacote_turistico = 2, id_cidade_destino = 1 },
                            new { id_pacote_turistico = 2, id_cidade_destino = 3 },
                            new { id_pacote_turistico = 3, id_cidade_destino = 4 },
                            new { id_pacote_turistico = 3, id_cidade_destino = 5 },
                            new { id_pacote_turistico = 4, id_cidade_destino = 6 },
                            new { id_pacote_turistico = 4, id_cidade_destino = 7 },
                            new { id_pacote_turistico = 5, id_cidade_destino = 8 }
                        );
                    });

            builder.HasData(
                new PacoteTuristico
                {
                    PacoteTuristicoId = 1,
                    Titulo = "Inverno na Serra Gaúcha",
                    DataInicio = new DateTime(2027, 7, 10),
                    QuantidadeDias = 5,
                    CapacidadeMaxima = 20,
                    Preco = 450.00m
                },
                new PacoteTuristico
                {
                    PacoteTuristicoId = 2,
                    Titulo = "Rio e Cataratas",
                    DataInicio = new DateTime(2027, 3, 5),
                    QuantidadeDias = 7,
                    CapacidadeMaxima = 30,
                    Preco = 520.00m
                },
                new PacoteTuristico
                {
                    PacoteTuristicoId = 3,
                    Titulo = "Patagônia Argentina",
                    DataInicio = new DateTime(2027, 8, 1),
                    QuantidadeDias = 6,
                    // Capacidade pequena para testar o limite de participantes
                    CapacidadeMaxima = 4,
                    Preco = 680.00m
                },
                new PacoteTuristico
                {
                    PacoteTuristicoId = 4,
                    Titulo = "Portugal Clássico",
                    DataInicio = new DateTime(2027, 5, 15),
                    QuantidadeDias = 10,
                    CapacidadeMaxima = 25,
                    Preco = 750.00m
                },
                new PacoteTuristico
                {
                    PacoteTuristicoId = 5,
                    Titulo = "Primavera em Paris",
                    // Data passada para testar a regra de data futura
                    DataInicio = new DateTime(2026, 4, 20),
                    QuantidadeDias = 8,
                    CapacidadeMaxima = 15,
                    Preco = 900.00m
                }
            );
        }
    }
}