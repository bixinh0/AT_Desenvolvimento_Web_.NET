using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models.InputModels
{

    // Exercício 5 (objetivo 1): dados do formulário de reserva com validação
    // Tipos anuláveis (?) para a validação identificar quando o usuário não informou um valor
    public class ReservaInputModel
    {
        [Display(Name = "Cliente")]
        [Required(ErrorMessage = "Selecione um cliente")]
        [Range(1, int.MaxValue, ErrorMessage = "Cliente inválido")]
        public int? ClienteId { get; set; }

        [Display(Name = "Pacote turístico")]
        [Required(ErrorMessage = "Selecione um pacote")]
        [Range(1, int.MaxValue, ErrorMessage = "Pacote inválido")]
        public int? PacoteTuristicoId { get; set; }

        [Display(Name = "Quantidade de participantes")]
        [Required(ErrorMessage = "Informe a quantidade de participantes")]
        [Range(1, 50, ErrorMessage = "A quantidade deve estar entre 1 e 50")]
        public int? QuantidadeParticipantes { get; set; }

        // Campo de texto com preenchimento obrigatório e comprimento mínimo
        [Display(Name = "Contato de emergência")]
        [Required(ErrorMessage = "Informe o nome do contato de emergência")]
        [MinLength(3, ErrorMessage = "O contato deve ter no mínimo 3 caracteres")]
        [StringLength(100, ErrorMessage = "O contato deve ter no máximo 100 caracteres")]
        public string? ContatoEmergencia { get; set; }
    }
}