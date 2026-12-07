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
public class CreatePacoteTuristicoModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreatePacoteTuristicoModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public PacoteTuristicoInputModel PacoteInput { get; set; } = default!;

    public MultiSelectList Destinos { get; set; } = default!;

    // Pacotes cadastrados, exibidos abaixo do formulário
    public List<PacoteTuristico> Pacotes { get; set; } = new();

    [TempData]
    public string? Mensagem { get; set; }

    private async Task CarregarListasAsync()
    {

        var cidades = await _context.CidadesDestino
            .Include(c => c.PaisDestino)
            .OrderBy(c => c.PaisDestino!.Nome).ThenBy(c => c.Nome)
            .ToListAsync();
        Destinos = new MultiSelectList(
            cidades.Select(c => new { c.CidadeDestinoId, Descricao = $"{c.Nome} ({c.PaisDestino!.Nome})" }),
            "CidadeDestinoId", "Descricao", PacoteInput?.DestinosIds);

        Pacotes = await _context.PacotesTuristicos
            .Include(p => p.Destinos)
            .OrderBy(p => p.DataInicio)
            .ToListAsync();
    }

    public async Task<IActionResult> OnGetAsync()
    {

        PacoteInput = new PacoteTuristicoInputModel();
        await CarregarListasAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {

        // Regras que dependem de mais de um campo ficam no PageModel
        if (!PacoteInput.DestinosIds.Any())
        {
            ModelState.AddModelError("PacoteInput.DestinosIds", "Selecione pelo menos um destino");
        }
        if (PacoteInput.DataInicio.HasValue && PacoteInput.DataInicio.Value.Date <= DateTime.Today)
        {
            ModelState.AddModelError("PacoteInput.DataInicio", "A data de início deve ser futura");
        }
        if (!ModelState.IsValid)
        {
            await CarregarListasAsync();
            return Page();
        }

        var destinos = await _context.CidadesDestino
            .Where(c => PacoteInput.DestinosIds.Contains(c.CidadeDestinoId))
            .ToListAsync();

        var pacote = new PacoteTuristico
        {
            Titulo = PacoteInput.Titulo!,
            DataInicio = PacoteInput.DataInicio!.Value,
            QuantidadeDias = PacoteInput.QuantidadeDias!.Value,
            CapacidadeMaxima = PacoteInput.CapacidadeMaxima!.Value,
            Preco = PacoteInput.Preco!.Value,
            // O EF grava as linhas da tabela intermediária pacotes_destinos
            Destinos = destinos
        };
        _context.PacotesTuristicos.Add(pacote);
        await _context.SaveChangesAsync();
        Mensagem = $"Pacote {pacote.Titulo} cadastrado com {destinos.Count} destino(s)!";
        return RedirectToPage();
    }
}