using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models.InputModels
{

    // Exercício 6: objeto complexo que encapsula os dados do formulário
    // As validações ficam aqui e não na entidade (princípio da responsabilidade única)
    public class CidadeDestinoInputModel
    {
        [Display(Name = "Nome da cidade")]
        [Required(ErrorMessage = "Informe o nome da cidade")]
        [MinLength(2, ErrorMessage = "O nome deve ter no mínimo 2 caracteres")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
        public string? Nome { get; set; }

        [Display(Name = "País")]
        [Required(ErrorMessage = "Selecione um país")]
        [Range(1, int.MaxValue, ErrorMessage = "País inválido")]
        public int? PaisDestinoId { get; set; }

        // Opcional, mas se for informada precisa ter entre 10 e 300 caracteres
        [Display(Name = "Descrição")]
        [StringLength(300, MinimumLength = 10, ErrorMessage = "A descrição deve ter entre 10 e 300 caracteres")]
        public string? Descricao { get; set; }
    }
}