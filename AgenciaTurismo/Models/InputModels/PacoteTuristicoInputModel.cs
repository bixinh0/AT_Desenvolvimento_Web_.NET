using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models.InputModels
{

    // Exercício 5 (objetivo 2): o título (nome do pacote) deve ter pelo menos 3 caracteres
    public class PacoteTuristicoInputModel
    {
        [Display(Name = "Título")]
        [Required(ErrorMessage = "Informe o título do pacote")]
        [MinLength(3, ErrorMessage = "O título deve ter no mínimo 3 caracteres")]
        [StringLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres")]
        public string? Titulo { get; set; }

        [Display(Name = "Data de início")]
        [Required(ErrorMessage = "Informe a data de início")]
        [DataType(DataType.Date)]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Quantidade de dias")]
        [Required(ErrorMessage = "Informe a quantidade de dias")]
        [Range(1, 60, ErrorMessage = "A quantidade de dias deve estar entre 1 e 60")]
        public int? QuantidadeDias { get; set; }

        [Display(Name = "Capacidade máxima")]
        [Required(ErrorMessage = "Informe a capacidade máxima")]
        [Range(1, 500, ErrorMessage = "A capacidade deve estar entre 1 e 500")]
        public int? CapacidadeMaxima { get; set; }

        [Display(Name = "Preço da diária")]
        [Required(ErrorMessage = "Informe o preço da diária")]
        [Range(0.01, 100000, ErrorMessage = "Informe um preço maior que zero")]
        public decimal? Preco { get; set; }

        [Display(Name = "Destinos")]
        public List<int> DestinosIds { get; set; } = new();
    }
}