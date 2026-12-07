namespace AgenciaTurismo.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Exercício 12: exclusão lógica
        // Quando preenchida, o cliente é considerado excluído, mas o registro continua no banco
        public DateTime? DeletedAt { get; set; }

        // Um cliente pode realizar várias reservas (1:N)
        public List<Reserva> Reservas { get; set; } = new();
    }
}