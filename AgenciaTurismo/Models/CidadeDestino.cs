namespace AgenciaTurismo.Models
{
    public class CidadeDestino
    {
        public int CidadeDestinoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }

        public int PaisDestinoId { get; set; }
        public PaisDestino? PaisDestino { get; set; } = null;

        // Uma cidade pode fazer parte de vários pacotes (N:N)
        public List<PacoteTuristico> Pacotes { get; set; } = new();
    }
}