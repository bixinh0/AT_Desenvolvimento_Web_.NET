using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public IndexModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public List<PacoteTuristico> Pacotes { get; set; } = default!;

    public async Task OnGetAsync()
    {

        Pacotes = await _context.PacotesTuristicos
            .Include(p => p.Destinos)
            .Include(p => p.Reservas)
            .OrderBy(p => p.DataInicio)
            .AsNoTracking()
            .ToListAsync();
    }
}