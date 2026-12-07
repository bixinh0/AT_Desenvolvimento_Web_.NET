using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.ClientePages;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public DetailsModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public Cliente Cliente { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {

        if (id is null)
        {
            return NotFound();
        }
        // Personalização: traz as reservas do cliente com o pacote de cada uma
        var cliente = await _context.Clientes
            .Include(c => c.Reservas).ThenInclude(r => r.PacoteTuristico)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ClienteId == id);
        if (cliente is null)
        {
            return NotFound();
        }
        Cliente = cliente;
        return Page();
    }
}