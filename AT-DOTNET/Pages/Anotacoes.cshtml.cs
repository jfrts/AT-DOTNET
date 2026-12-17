using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AT_DOTNET.Pages;

public class AnotacoesModel(IWebHostEnvironment ambiente) : PageModel
{
    private string PastaArquivos => Path.Combine(ambiente.WebRootPath, "files");

    [BindProperty]
    [Required(ErrorMessage = "Informe o nome.")]
    [MinLength(3, ErrorMessage = "Mínimo 3 caracteres.")]
    public string NomeAnotacao { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Informe o conteúdo.")]
    public string ConteudoAnotacao { get; set; } = string.Empty;

    public List<string> Arquivos { get; set; } = new();
    public string? ArquivoSelecionado { get; set; }
    public string? ConteudoSelecionado { get; set; }

    public void OnGet(string? arquivo)
    {
        Directory.CreateDirectory(PastaArquivos);

        Arquivos = Directory.GetFiles(PastaArquivos, "*.txt")
            .Select(f => Path.GetFileName(f)!)
            .ToList();

        if (!string.IsNullOrEmpty(arquivo))
        {
            var seguro = Path.GetFileName(arquivo);
            var caminho = Path.Combine(PastaArquivos, seguro);
            if (System.IO.File.Exists(caminho))
            {
                ArquivoSelecionado = seguro;
                ConteudoSelecionado = System.IO.File.ReadAllText(caminho);
            }
        }
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) { OnGet(null); return Page(); }

        Directory.CreateDirectory(PastaArquivos);

        var seguro = Path.GetFileName(NomeAnotacao);
        if (!seguro.EndsWith(".txt")) seguro += ".txt";

        System.IO.File.WriteAllText(Path.Combine(PastaArquivos, seguro), ConteudoAnotacao);

        return RedirectToPage();
    }
}