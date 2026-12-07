using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenciaTurismo.Data.Configurations
{
    public class PaisDestinoConfiguration : IEntityTypeConfiguration<PaisDestino>
    {
        public void Configure(EntityTypeBuilder<PaisDestino> builder)
        {

            builder.ToTable("paises_destino");

            builder.HasKey(p => p.PaisDestinoId);

            builder.Property(p => p.PaisDestinoId).HasColumnName("id_pais_destino");
            builder.Property(p => p.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();

            builder.HasData(
                new PaisDestino { PaisDestinoId = 1, Nome = "Brasil" },
                new PaisDestino { PaisDestinoId = 2, Nome = "Argentina" },
                new PaisDestino { PaisDestinoId = 3, Nome = "Portugal" },
                new PaisDestino { PaisDestinoId = 4, Nome = "França" }
            );
        }
    }
}