using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Data
{

    // Exercício 9: contexto com um DbSet para cada entidade do domínio
    public class AgenciaTurismoContext : DbContext
    {
        public AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options)
            : base(options)
        {
        }

        public DbSet<PaisDestino> PaisesDestino { get; set; } = default!;
        public DbSet<CidadeDestino> CidadesDestino { get; set; } = default!;
        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; } = default!;
        public DbSet<Cliente> Clientes { get; set; } = default!;
        public DbSet<Reserva> Reservas { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aplica todas as classes de Configurations (Fluent API) do projeto
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgenciaTurismoContext).Assembly);
        }
    }
}