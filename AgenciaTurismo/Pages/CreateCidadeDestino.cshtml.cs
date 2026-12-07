using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Models.InputModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

[Authorize]
public class CreateCidadeDestinoModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreateCidadeDestinoModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    // Exercício 6: o formulário inteiro é encapsulado em um único objeto
    [BindProperty]
    public CidadeDestinoInputModel CidadeInput { get; set; } = default!;

    public SelectList Paises { get; set; } = default!;
    public List<CidadeDestino> Cidades { get; set; } = default!;

    [TempData]
    public string? Mensagem { get; set; }

    private async Task CarregarDadosAsync()
    {

        Paises = new SelectList(await _context.PaisesDestino.OrderBy(p => p.Nome).ToListAsync(), "PaisDestinoId", "Nome");
        Cidades = await _context.CidadesDestino
            .Include(c => c.PaisDestino)
            .OrderBy(c => c.PaisDestino!.Nome).ThenBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<IActionResult> OnGetAsync()
    {
        await CarregarDadosAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {

        if (!await _context.PaisesDestino.AnyAsync(p => p.PaisDestinoId == CidadeInput.PaisDestinoId))
        {
            ModelState.AddModelError("CidadeInput.PaisDestinoId", "País inválido");
        }
        // Evita cadastrar a mesma cidade duas vezes no mesmo país
        if (await _context.CidadesDestino.AnyAsync(c => c.Nome == CidadeInput.Nome && c.PaisDestinoId == CidadeInput.PaisDestinoId))
        {
            ModelState.AddModelError("CidadeInput.Nome", "Esta cidade já está cadastrada para o país selecionado");
        }
        if (!ModelState.IsValid)
        {
            await CarregarDadosAsync();
            return Page();
        }
        var cidade = new CidadeDestino
        {
            Nome = CidadeInput.Nome!,
            PaisDestinoId = CidadeInput.PaisDestinoId!.Value,
            Descricao = CidadeInput.Descricao
        };
        _context.CidadesDestino.Add(cidade);
        await _context.SaveChangesAsync();

        Mensagem = $"Cidade {cidade.Nome} cadastrada com sucesso!";
        return RedirectToPage();
    }
}