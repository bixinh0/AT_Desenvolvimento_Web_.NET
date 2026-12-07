using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenciaTurismo.Data.Configurations
{
    public class CidadeDestinoConfiguration : IEntityTypeConfiguration<CidadeDestino>
    {
        public void Configure(EntityTypeBuilder<CidadeDestino> builder)
        {

            builder.ToTable("cidades_destino");

            builder.HasKey(c => c.CidadeDestinoId);

            builder.Property(c => c.CidadeDestinoId).HasColumnName("id_cidade_destino");
            builder.Property(c => c.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
            builder.Property(c => c.Descricao).HasColumnName("descricao").HasMaxLength(300).IsRequired(false);

            // Relacionamento 1:N -> um país possui várias cidades
            builder.Property(c => c.PaisDestinoId).HasColumnName("id_pais_destino");
            builder.HasOne(c => c.PaisDestino)
                .WithMany(p => p.Cidades)
                .HasForeignKey(c => c.PaisDestinoId)
                // Evita o cascade caso um país seja excluído
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new CidadeDestino { CidadeDestinoId = 1, Nome = "Rio de Janeiro", Descricao = "Praias, Cristo Redentor e Pão de Açúcar", PaisDestinoId = 1 },
                new CidadeDestino { CidadeDestinoId = 2, Nome = "Gramado", Descricao = "Serra gaúcha, chocolate e clima europeu", PaisDestinoId = 1 },
                new CidadeDestino { CidadeDestinoId = 3, Nome = "Foz do Iguaçu", Descricao = "Cataratas e usina de Itaipu", PaisDestinoId = 1 },
                new CidadeDestino { CidadeDestinoId = 4, Nome = "Buenos Aires", Descricao = "Tango, gastronomia e arquitetura", PaisDestinoId = 2 },
                new CidadeDestino { CidadeDestinoId = 5, Nome = "Bariloche", Descricao = "Neve, lagos e montanhas", PaisDestinoId = 2 },
                new CidadeDestino { CidadeDestinoId = 6, Nome = "Lisboa", Descricao = "Bairros históricos e o rio Tejo", PaisDestinoId = 3 },
                new CidadeDestino { CidadeDestinoId = 7, Nome = "Porto", Descricao = "Vinho do Porto e a Ribeira", PaisDestinoId = 3 },
                new CidadeDestino { CidadeDestinoId = 8, Nome = "Paris", Descricao = "Torre Eiffel e museus", PaisDestinoId = 4 }
            );
        }
    }
}