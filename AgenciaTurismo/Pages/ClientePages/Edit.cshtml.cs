using AgenciaTurismo.Data;
using AgenciaTurismo.Models.InputModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.ClientePages;

// Exercício 12: página protegida, exige usuário autenticado
[Authorize]
public class EditModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public EditModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ClienteInputModel ClienteInput { get; set; } = default!;

    public int ClienteId { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {

        if (id is null)
        {
            return NotFound();
        }
        var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.ClienteId == id && c.DeletedAt == null);
        if (cliente is null)
        {
            return NotFound();
        }
        ClienteId = cliente.ClienteId;
        ClienteInput = new ClienteInputModel
        {
            Nome = cliente.Nome,
            Email = cliente.Email
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {

        if (id is null)
        {
            return NotFound();
        }
        var cliente = await _context.Clientes.FindAsync(id);
        // Cliente excluído logicamente não pode ser editado
        if (cliente is null || cliente.DeletedAt is not null)
        {
            return NotFound();
        }
        ClienteId = cliente.ClienteId;
        if (await _context.Clientes.AnyAsync(c => c.Email == ClienteInput.Email && c.ClienteId != id))
        {
            ModelState.AddModelError("ClienteInput.Email", "Já existe outro cliente com este e-mail");
        }
        if (!ModelState.IsValid)
        {
            return Page();
        }
        // Atualizamos somente as propriedades permitidas
        cliente.Nome = ClienteInput.Nome!;
        cliente.Email = ClienteInput.Email!;
        await _context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}