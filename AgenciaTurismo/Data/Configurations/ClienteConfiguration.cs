using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenciaTurismo.Data.Configurations
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {

            builder.ToTable("clientes");

            builder.HasKey(c => c.ClienteId);

            builder.Property(c => c.ClienteId).HasColumnName("id_cliente");
            builder.Property(c => c.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
            builder.Property(c => c.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
            builder.Property(c => c.DeletedAt).HasColumnName("deleted_at").IsRequired(false);

            builder.HasData(
                new Cliente { ClienteId = 1, Nome = "Ana Souza", Email = "ana.souza@email.com" },
                new Cliente { ClienteId = 2, Nome = "Bruno Lima", Email = "bruno.lima@email.com" },
                new Cliente { ClienteId = 3, Nome = "Carla Mendes", Email = "carla.mendes@email.com" }
            );
        }
    }
}