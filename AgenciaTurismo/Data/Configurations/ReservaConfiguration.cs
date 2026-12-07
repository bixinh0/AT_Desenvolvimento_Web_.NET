using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenciaTurismo.Data.Configurations
{
    public class ReservaConfiguration : IEntityTypeConfiguration<Reserva>
    {
        public void Configure(EntityTypeBuilder<Reserva> builder)
        {

            builder.ToTable("reservas");

            builder.HasKey(r => r.ReservaId);

            builder.Property(r => r.ReservaId).HasColumnName("id_reserva");
            builder.Property(r => r.DataReserva).HasColumnName("data_reserva").IsRequired();
            builder.Property(r => r.QuantidadeParticipantes).HasColumnName("quantidade_participantes").IsRequired();
            builder.Property(r => r.ContatoEmergencia).HasColumnName("contato_emergencia").HasMaxLength(100).IsRequired();
            builder.Property(r => r.ValorTotal).HasColumnName("valor_total").HasPrecision(18, 2);

            // Relacionamento 1:N -> um cliente realiza várias reservas
            builder.Property(r => r.ClienteId).HasColumnName("id_cliente");
            builder.HasOne(r => r.Cliente)
                .WithMany(c => c.Reservas)
                .HasForeignKey(r => r.ClienteId)
                // Evita o cascade caso um cliente seja excluído
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento 1:N -> um pacote recebe várias reservas
            builder.Property(r => r.PacoteTuristicoId).HasColumnName("id_pacote_turistico");
            builder.HasOne(r => r.PacoteTuristico)
                .WithMany(p => p.Reservas)
                .HasForeignKey(r => r.PacoteTuristicoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Regra de negócio também garantida no banco:
            // o mesmo cliente não pode reservar o mesmo pacote (mesma data de início) mais de uma vez
            builder.HasIndex(r => new { r.ClienteId, r.PacoteTuristicoId }).IsUnique();

            // Reservas iniciais: o pacote 3 (capacidade 4) começa com 3 participantes
            builder.HasData(
                new Reserva
                {
                    ReservaId = 1,
                    DataReserva = new DateTime(2026, 11, 20, 10, 30, 0),
                    QuantidadeParticipantes = 2,
                    ContatoEmergencia = "Marcos Souza",
                    ValorTotal = 8160.00m,
                    ClienteId = 1,
                    PacoteTuristicoId = 3
                },
                new Reserva
                {
                    ReservaId = 2,
                    DataReserva = new DateTime(2026, 11, 25, 15, 0, 0),
                    QuantidadeParticipantes = 1,
                    ContatoEmergencia = "Paula Lima",
                    ValorTotal = 4080.00m,
                    ClienteId = 2,
                    PacoteTuristicoId = 3
                },
                new Reserva
                {
                    ReservaId = 3,
                    DataReserva = new DateTime(2026, 12, 1, 9, 45, 0),
                    QuantidadeParticipantes = 2,
                    ContatoEmergencia = "Rafael Mendes",
                    ValorTotal = 4500.00m,
                    ClienteId = 3,
                    PacoteTuristicoId = 1
                }
            );
        }
    }
}