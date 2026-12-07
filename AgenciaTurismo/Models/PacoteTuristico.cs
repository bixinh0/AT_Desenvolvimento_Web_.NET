namespace AgenciaTurismo.Models
{
    public class PacoteTuristico
    {
        public int PacoteTuristicoId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
        public int QuantidadeDias { get; set; }
        public int CapacidadeMaxima { get; set; }

        // Preço da diária por participante
        public decimal Preco { get; set; }

        // Um pacote turístico pode incluir vários destinos (N:N)
        public List<CidadeDestino> Destinos { get; set; } = new();

        public List<Reserva> Reservas { get; set; } = new();

        // Regras de negócio ficam na entidade
        // Atenção: as reservas precisam ter sido carregadas com Include
        public int ParticipantesReservados()
        {
            return Reservas.Sum(r => r.QuantidadeParticipantes);
        }

        public int VagasDisponiveis()
        {
            return CapacidadeMaxima - ParticipantesReservados();
        }

        public bool DataFutura()
        {
            return DataInicio.Date > DateTime.Today;
        }
    }
}