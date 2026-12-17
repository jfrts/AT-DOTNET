using AT_DOTNET.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AT_DOTNET.Services;

namespace AT_DOTNET.Pages.Pacotes;

public class CalcularDescontoModel(DescontoService descontoService) : PageModel
{
    [BindProperty]
    public decimal Preco { get; set; }

    public decimal? PrecoComDesconto { get; set; }

    public void OnPost()
    {
        if (Preco > 0)
            PrecoComDesconto = descontoService.AplicarDesconto(Preco);
    }
}