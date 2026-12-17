using AT_DOTNET.Data;
using AT_DOTNET.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AT_DOTNET.Pages.Pacotes;

public class DetalhesModel(DatabaseContext dbContext) : PageModel
{
    public PacoteTuristico? Pacote { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Pacote = await dbContext.PacotesTuristicos
            .Include(p => p.Destinos)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (Pacote == null) return NotFound();
        return Page();
    }
}