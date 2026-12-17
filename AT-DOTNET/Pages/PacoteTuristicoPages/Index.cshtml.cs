using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT_DOTNET.Models;

namespace AT_DOTNET.Pages.PacoteTuristicoPages;

public class IndexModel : PageModel
{
    private readonly NewDbContext _context;

    public IndexModel(NewDbContext context)
    {
        _context = context;
    }

    public IList<PacoteTuristico> PacoteTuristico { get; set; } = default!;

    public async Task OnGetAsync()
    {
        PacoteTuristico = await _context.PacoteTuristico.ToListAsync();
    }
}
