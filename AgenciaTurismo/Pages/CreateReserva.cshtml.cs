using AgenciaTurismo.Data;
using AgenciaTurismo.Extensions;
using AgenciaTurismo.Models;
using AgenciaTurismo.Models.InputModels;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class CreateReservaModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreateReservaModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ReservaInputModel ReservaInput { get; set; } = default!;

    public SelectList Clientes { get; set; } = default!;
    public SelectList Pacotes { get; set; } = default!;

    // Últimas reservas cadastradas, exibidas abaixo do formulário
    public List<Reserva> Reservas { get; set; } = new();

    [TempData]
    public string? Mensagem { get; set; }

    private async Task CarregarListasAsync()
    {

        // Exercício 12: clientes excluídos logicamente não podem fazer reservas
        Clientes = new SelectList(await _context.Clientes.Where(c => c.DeletedAt == null).OrderBy(c => c.Nome).ToListAsync(), "ClienteId", "Nome");

        // Todos os pacotes aparecem na lista; a regra de data futura é validada no servidor
        var pacotes = await _context.PacotesTuristicos.OrderBy(p => p.DataInicio).ToListAsync();
        Pacotes = new SelectList(
            pacotes.Select(p => new { p.PacoteTuristicoId, Descricao = $"{p.Titulo} ({p.DataInicio.ToData()})" }),
            "PacoteTuristicoId", "Descricao");

        Reservas = await _context.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico)
            .OrderByDescending(r => r.DataReserva)
            .ToListAsync();
    }

    public async Task<IActionResult> OnGetAsync(int? pacoteId)
    {

        // Permite abrir a página já com o pacote selecionado (link "Reservar")
        ReservaInput = new ReservaInputModel { PacoteTuristicoId = pacoteId };
        await CarregarListasAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {

        if (!ModelState.IsValid)
        {
            // Precisamos recarregar as listas quando a validação falhar
            await CarregarListasAsync();
            return Page();
        }

        var pacote = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .FirstOrDefaultAsync(p => p.PacoteTuristicoId == ReservaInput.PacoteTuristicoId);
        if (pacote is null)
        {
            ModelState.AddModelError("ReservaInput.PacoteTuristicoId", "Pacote inválido");
        }
        if (!await _context.Clientes.AnyAsync(c => c.ClienteId == ReservaInput.ClienteId && c.DeletedAt == null))
        {
            ModelState.AddModelError("ReservaInput.ClienteId", "Cliente inválido");
        }
        if (!ModelState.IsValid)
        {
            await CarregarListasAsync();
            return Page();
        }

        int participantes = ReservaInput.QuantidadeParticipantes!.Value;
        int participantesReservados = pacote!.ParticipantesReservados();

        // Regra 1: apenas pacotes com data futura podem ser reservados
        if (!pacote.DataFutura())
        {
            ModelState.AddModelError(string.Empty, $"O pacote {pacote.Titulo} começou em {pacote.DataInicio.ToData()}. Apenas pacotes com data futura podem ser reservados.");
        }

        // Regra 2: o cliente não pode reservar o mesmo pacote mais de uma vez para a mesma data
        // Cada pacote tem uma única data de início, então basta verificar cliente + pacote
        bool reservaDuplicada = await _context.Reservas.AnyAsync(r => r.ClienteId == ReservaInput.ClienteId
            && r.PacoteTuristicoId == ReservaInput.PacoteTuristicoId);
        if (reservaDuplicada)
        {
            ModelState.AddModelError(string.Empty, $"Este cliente já possui uma reserva para o pacote {pacote.Titulo} em {pacote.DataInicio.ToData()}.");
        }

        // Regra 3: ao atingir a capacidade máxima, novas reservas são bloqueadas
        int vagas = pacote.VagasDisponiveis();
        if (participantes > vagas)
        {
            ModelState.AddModelError(string.Empty, vagas <= 0
                ? $"O pacote {pacote.Titulo} está esgotado."
                : $"O pacote {pacote.Titulo} tem apenas {vagas} vaga(s) disponível(is).");

            // Exercício 4: a tentativa ultrapassa a capacidade, então o evento é disparado
            Reserva.VerificarCapacidade(pacote, participantesReservados + participantes);
        }

        if (!ModelState.IsValid)
        {
            await CarregarListasAsync();
            return Page();
        }

        // Exercício 3: Func<int, int, decimal> com expressão lambda
        // Recebe a quantidade de dias do pacote e a quantidade de participantes
        // O preço da diária é capturado pela lambda a partir do pacote
        Func<int, int, decimal> calcularValorTotal = (dias, quantidade) => dias * quantidade * pacote.Preco;

        var reserva = new Reserva
        {
            ClienteId = ReservaInput.ClienteId!.Value,
            PacoteTuristicoId = pacote.PacoteTuristicoId,
            QuantidadeParticipantes = participantes,
            ContatoEmergencia = ReservaInput.ContatoEmergencia!,
            DataReserva = DateTime.Now,
            ValorTotal = calcularValorTotal(pacote.QuantidadeDias, participantes)
        };
        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync();

        // Exercício 2: o multicast registra a operação no console, no arquivo e na memória
        LogService.Registrar($"Reserva {reserva.ReservaId} criada: cliente {reserva.ClienteId}, pacote {pacote.Titulo}, {participantes} participante(s), total {reserva.ValorTotal.ToReal()}");

        // Exercício 4: se a reserva completou as vagas, o evento é disparado
        Reserva.VerificarCapacidade(pacote, participantesReservados + participantes);

        Mensagem = $"Reserva criada com sucesso! Valor total: {reserva.ValorTotal.ToReal()} ({pacote.QuantidadeDias} dia(s) x {participantes} participante(s) x {pacote.Preco.ToReal()}).";
        // Post-Redirect-Get: volta para a própria página com a mensagem de sucesso
        return RedirectToPage();
    }
}