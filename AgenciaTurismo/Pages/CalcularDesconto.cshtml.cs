using AgenciaTurismo.Delegates;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages;

public class CalcularDescontoModel : PageModel
{

    // Exercício 1: o delegate aponta para o método que aplica 10% de desconto
    private readonly CalculateDelegate _calcularDesconto = DescontoService.AplicarDesconto;

    [BindProperty]
    [Display(Name = "Preço da diária")]
    [Required(ErrorMessage = "Informe o preço")]
    [Range(0.01, 1000000, ErrorMessage = "Informe um preço maior que zero")]
    public decimal? Preco { get; set; }

    public decimal? PrecoComDesconto { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {

        if (!ModelState.IsValid)
        {
            return Page();
        }
        // Chamada do delegate: executa o método DescontoService.AplicarDesconto
        PrecoComDesconto = _calcularDesconto(Preco!.Value);

        // Exercício 2: uma única chamada grava no console, no arquivo e na memória
        LogService.Registrar($"Desconto calculado: {Preco.Value:N2} -> {PrecoComDesconto.Value:N2}");
        return Page();
    }
}