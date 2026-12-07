using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Models.InputModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.ClientePages;
[Authorize]
public class CreateModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreateModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ClienteInputModel ClienteInput { get; set; } = default!;

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {

        if (await _context.Clientes.AnyAsync(c => c.Email == ClienteInput.Email))
        {
            ModelState.AddModelError("ClienteInput.Email", "Já existe um cliente com este e-mail");
        }
        if (!ModelState.IsValid)
        {
            return Page();
        }
        var cliente = new Cliente
        {
            Nome = ClienteInput.Nome!,
            Email = ClienteInput.Email!
        };
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}