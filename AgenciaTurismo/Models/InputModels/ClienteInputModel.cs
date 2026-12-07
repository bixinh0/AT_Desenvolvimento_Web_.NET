using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models.InputModels
{
    public class ClienteInputModel
    {
        [Display(Name = "Nome")]
        [Required(ErrorMessage = "Informe o nome")]
        [MinLength(3, ErrorMessage = "O nome deve ter no mínimo 3 caracteres")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
        public string? Nome { get; set; }

        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Informe o e-mail")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido")]
        [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres")]
        public string? Email { get; set; }
    }
}