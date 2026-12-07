using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.ClientePages;

// Exercício 12: página protegida, exige usuário autenticado
[Authorize]
public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public IndexModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public List<Cliente> Clientes { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? Busca { get; set; }

    public async Task OnGetAsync()
    {

        // Personalização: inclui as reservas para mostrar quantidade e valor total
        // Exercício 12: clientes excluídos logicamente não aparecem na lista
        var pesquisa = _context.Clientes
            .Where(c => c.DeletedAt == null)
            .Include(c => c.Reservas)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(Busca))
        {
            pesquisa = pesquisa.Where(c => c.Nome.Contains(Busca) || c.Email.Contains(Busca));
        }
        Clientes = await pesquisa.OrderBy(c => c.Nome).ToListAsync();
    }
}