namespace AgenciaTurismo.Models.Events
{

    // Dados enviados junto com o evento CapacityReached
    public class CapacityReachedEventArgs : EventArgs
    {
        public int PacoteTuristicoId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public int CapacidadeMaxima { get; set; }
        public int ParticipantesSolicitados { get; set; }
    }
}