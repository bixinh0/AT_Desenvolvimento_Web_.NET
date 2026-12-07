using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

[Authorize]
public class LogsModel : PageModel
{

    public List<string> LogsEmMemoria { get; set; } = new();
    public List<string> LogsDoArquivo { get; set; } = new();
    public string CaminhoArquivo { get; set; } = string.Empty;

    public void OnGet()
    {
        CarregarLogs();
    }

    // Gera um registro de teste para mostrar o multicast funcionando
    public IActionResult OnPostTeste()
    {

        // Uma única chamada executa LogToConsole, LogToFile e LogToMemory
        LogService.Registrar("Teste de log disparado pela página de Logs");
        return RedirectToPage();
    }

    private void CarregarLogs()
    {

        CaminhoArquivo = LogService.CaminhoArquivo();
        LogsEmMemoria = LogService.ConsultarLogsEmMemoria();
        if (System.IO.File.Exists(CaminhoArquivo))
        {
            LogsDoArquivo = System.IO.File.ReadAllLines(CaminhoArquivo).ToList();
        }
    }
}