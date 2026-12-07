namespace AgenciaTurismo.Models
{
    public class PaisDestino
    {
        public int PaisDestinoId { get; set; }
        public string Nome { get; set; } = string.Empty;

        // Um país possui várias cidades de destino (1:N)
        public List<CidadeDestino> Cidades { get; set; } = new();
    }
}