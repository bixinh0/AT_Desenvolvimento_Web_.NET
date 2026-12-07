using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models.InputModels
{
    public class LoginInputModel
    {
        [Display(Name = "Usuário")]
        [Required(ErrorMessage = "Informe o usuário")]
        public string? Usuario { get; set; }

        [Display(Name = "Senha")]
        [Required(ErrorMessage = "Informe a senha")]
        [DataType(DataType.Password)]
        public string? Senha { get; set; }
    }
}