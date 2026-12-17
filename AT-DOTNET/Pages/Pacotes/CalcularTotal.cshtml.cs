using AT_DOTNET.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AT_DOTNET.Pages.Pacotes;

public class CalcularTotalModel(DatabaseContext dbContext) : PageModel
{
    [BindProperty] public int PacoteId { get; set; }
    [BindProperty] public int Dias { get; set; }
    [BindProperty] public int Pessoas { get; set; }

    public SelectList Pacotes { get; set; } = null!;
    public decimal? Total { get; set; }

    public async Task OnGetAsync()
    {
        Pacotes = new SelectList(await dbContext.PacotesTuristicos.ToListAsync(), "Id", "Titulo");
    }

    public async Task OnPostAsync()
    {
        var pacote = await dbContext.PacotesTuristicos.FindAsync(PacoteId);

        Total = CalcularTotal(Dias, Pessoas);
        Pacotes = new SelectList(await dbContext.PacotesTuristicos.ToListAsync(), "Id", "Titulo");
        return;

        decimal CalcularTotal(int d, int p) => d * p * pacote!.Preco;
    }
}