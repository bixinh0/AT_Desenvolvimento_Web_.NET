using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AgenciaTurismo.Pages;

public class ViewNotesModel : PageModel
{
    private readonly string _pastaArquivos;

    // IWebHostEnvironment informa o caminho físico da pasta wwwroot
    public ViewNotesModel(IWebHostEnvironment ambiente)
    {
        _pastaArquivos = Path.Combine(ambiente.WebRootPath, "files");
    }

    [BindProperty]
    [Display(Name = "Título da anotação")]
    [Required(ErrorMessage = "Informe o título")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "O título deve ter entre 3 e 50 caracteres")]
    public string? Titulo { get; set; }

    [BindProperty]
    [Display(Name = "Anotação")]
    [Required(ErrorMessage = "Escreva a anotação")]
    [StringLength(2000, ErrorMessage = "A anotação deve ter no máximo 2000 caracteres")]
    public string? Conteudo { get; set; }

    // Arquivo escolhido na lista (vem pela query string: ViewNotes?arquivo=nome.txt)
    [BindProperty(SupportsGet = true)]
    public string? Arquivo { get; set; }

    public List<string> Arquivos { get; set; } = new();
    public string? ConteudoSelecionado { get; set; }

    [TempData]
    public string? Mensagem { get; set; }

    public void OnGet()
    {

        CarregarArquivos();
        if (!string.IsNullOrEmpty(Arquivo))
        {
            LerArquivo(Arquivo);
        }
    }

    public IActionResult OnPost()
    {

        if (!ModelState.IsValid)
        {
            CarregarArquivos();
            return Page();
        }
        Directory.CreateDirectory(_pastaArquivos);

        // Nome do arquivo: data e hora + título sem caracteres especiais
        string tituloLimpo = Regex.Replace(Titulo!.Trim(), @"[^a-zA-Z0-9_-]", "_");
        string nomeArquivo = $"{DateTime.Now:yyyyMMdd_HHmmss}_{tituloLimpo}.txt";

        // System.IO: grava o texto no arquivo .txt
        System.IO.File.WriteAllText(Path.Combine(_pastaArquivos, nomeArquivo), Conteudo!);

        Mensagem = $"Anotação salva no arquivo {nomeArquivo}";
        return RedirectToPage(new { arquivo = nomeArquivo });
    }

    private void CarregarArquivos()
    {

        if (!Directory.Exists(_pastaArquivos))
        {
            return;
        }
        Arquivos = Directory.GetFiles(_pastaArquivos, "*.txt")
            .Select(Path.GetFileName)
            .OrderByDescending(nome => nome)
            .ToList()!;
    }

    private void LerArquivo(string nome)
    {

        // Segurança: GetFileName remove caminhos como ../../ e só arquivos .txt são aceitos
        string nomeSeguro = Path.GetFileName(nome);
        string caminho = Path.Combine(_pastaArquivos, nomeSeguro);
        if (!nomeSeguro.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) || !System.IO.File.Exists(caminho))
        {
            ModelState.AddModelError(string.Empty, "Arquivo não encontrado.");
            return;
        }
        Arquivo = nomeSeguro;
        // System.IO: lê o conteúdo do arquivo .txt
        ConteudoSelecionado = System.IO.File.ReadAllText(caminho);
    }
}