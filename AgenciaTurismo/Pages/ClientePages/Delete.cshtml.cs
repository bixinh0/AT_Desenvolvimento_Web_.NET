using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.ClientePages;

// Exercício 12: página protegida, exige usuário autenticado
[Authorize]
public class DeleteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public DeleteModel(AgenciaTurismoContext context)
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
        var cliente = await _context.Clientes.Include(c => c.Reservas)
            .FirstOrDefaultAsync(c => c.ClienteId == id && c.DeletedAt == null);
        if (cliente is null)
        {
            return NotFound();
        }
        Cliente = cliente;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {

        if (id is null)
        {
            return NotFound();
        }
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente is null || cliente.DeletedAt is not null)
        {
            return NotFound();
        }
        // Exercício 12: exclusão lógica
        // Em vez de Remove, apenas registramos a data da exclusão. O cliente e as reservas continuam no banco
        cliente.DeletedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        LogService.Registrar($"Cliente {cliente.ClienteId} - {cliente.Nome} excluído logicamente por {User.Identity?.Name}");
        return RedirectToPage("./Index");
    }
}