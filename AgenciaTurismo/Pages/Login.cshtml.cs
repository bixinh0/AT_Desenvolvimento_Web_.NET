using AgenciaTurismo.Models.InputModels;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace AgenciaTurismo.Pages;

public class LoginModel : PageModel
{

    // Exercício 12: login e senha definidos no código (sem base de dados)
    private const string UsuarioFixo = "admin";
    private const string SenhaFixa = "turismo123";

    [BindProperty]
    public LoginInputModel LoginInput { get; set; } = default!;

    // Página que o usuário tentou acessar antes de ser enviado para o login
    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {

        if (!ModelState.IsValid)
        {
            return Page();
        }
        if (LoginInput.Usuario != UsuarioFixo || LoginInput.Senha != SenhaFixa)
        {
            ModelState.AddModelError(string.Empty, "Usuário ou senha inválidos.");
            return Page();
        }

        // Claims: informações do usuário guardadas no cookie de autenticação
        var claims = new List<Claim> {
            new Claim(ClaimTypes.Name, UsuarioFixo)
        };
        var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidade));

        LogService.Registrar($"Usuário {UsuarioFixo} entrou no sistema");

        // Url.IsLocalUrl evita redirecionar para um site externo
        if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
        {
            return LocalRedirect(ReturnUrl);
        }
        return RedirectToPage("/Index");
    }
}