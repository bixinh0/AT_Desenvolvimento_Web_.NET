using AgenciaTurismo.Data;
using AgenciaTurismo.Extensions;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages;

public class SimularReservaModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public SimularReservaModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    [Display(Name = "Pacote turístico")]
    [Required(ErrorMessage = "Selecione um pacote")]
    public int? PacoteTuristicoId { get; set; }

    [BindProperty]
    [Display(Name = "Quantidade de participantes")]
    [Required(ErrorMessage = "Informe a quantidade de participantes")]
    [Range(1, 50, ErrorMessage = "A quantidade deve estar entre 1 e 50")]
    public int? QuantidadeParticipantes { get; set; }

    public SelectList Pacotes { get; set; } = default!;
    public PacoteTuristico? Pacote { get; set; }
    public decimal? ValorTotal { get; set; }
    public int VagasDisponiveis { get; set; }
    public bool CapacidadeExcedida { get; set; }

    private async Task CarregarListasAsync()
    {

        var pacotes = await _context.PacotesTuristicos.OrderBy(p => p.DataInicio).ToListAsync();
        Pacotes = new SelectList(
            pacotes.Select(p => new { p.PacoteTuristicoId, Descricao = $"{p.Titulo} ({p.QuantidadeDias} dias - diária {p.Preco.ToReal()})" }),
            "PacoteTuristicoId", "Descricao");
    }

    public async Task OnGetAsync()
    {
        await CarregarListasAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {

        await CarregarListasAsync();
        if (!ModelState.IsValid)
        {
            return Page();
        }
        // Include das reservas para calcular as vagas
        Pacote = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .FirstOrDefaultAsync(p => p.PacoteTuristicoId == PacoteTuristicoId);
        if (Pacote is null)
        {
            ModelState.AddModelError("PacoteTuristicoId", "Pacote inválido");
            return Page();
        }

        // Exercício 3: Func<int, int, decimal> com expressão lambda
        // Parâmetros: quantidade de dias do pacote (tamanho) e quantidade de participantes
        // O preço da diária é capturado pela lambda a partir do pacote
        Func<int, int, decimal> calcularValorTotal = (dias, participantes) => dias * participantes * Pacote.Preco;

        int quantidade = QuantidadeParticipantes!.Value;
        ValorTotal = calcularValorTotal(Pacote.QuantidadeDias, quantidade);

        // Exercício 4: verifica a capacidade
        // Se reservados + solicitados atingir ou passar da capacidade, a Reserva dispara o evento CapacityReached
        VagasDisponiveis = Pacote.VagasDisponiveis();
        CapacidadeExcedida = quantidade > VagasDisponiveis;
        Reserva.VerificarCapacidade(Pacote, Pacote.ParticipantesReservados() + quantidade);
        return Page();
    }
}