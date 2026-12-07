using AgenciaTurismo.Models.Events;

namespace AgenciaTurismo.Models
{
    public class Reserva
    {
        public int ReservaId { get; set; }
        public DateTime DataReserva { get; set; }
        public int QuantidadeParticipantes { get; set; }
        public string ContatoEmergencia { get; set; } = string.Empty;
        public decimal ValorTotal { get; set; }

        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; } = null;

        public int PacoteTuristicoId { get; set; }
        public PacoteTuristico? PacoteTuristico { get; set; } = null;

        // Exercício 4: evento disparado quando a capacidade de um pacote é atingida ou ultrapassada
        // É static porque não pertence a uma reserva específica, e o EF ignora membros static e eventos
        public static event EventHandler<CapacityReachedEventArgs>? CapacityReached;

        public static void VerificarCapacidade(PacoteTuristico pacote, int participantesSolicitados)
        {

            if (participantesSolicitados >= pacote.CapacidadeMaxima)
            {
                // ?.Invoke só dispara se houver algum método inscrito no evento
                CapacityReached?.Invoke(null, new CapacityReachedEventArgs
                {
                    PacoteTuristicoId = pacote.PacoteTuristicoId,
                    Titulo = pacote.Titulo,
                    CapacidadeMaxima = pacote.CapacidadeMaxima,
                    ParticipantesSolicitados = participantesSolicitados
                });
            }
        }
    }
}