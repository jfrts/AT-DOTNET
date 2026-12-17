using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT_DOTNET.Models;

namespace AT_DOTNET.Pages.PacoteTuristicoPages;

public class DetailsModel : PageModel
{
    private readonly NewDbContext _context;
    public DetailsModel(NewDbContext context)
    {
        _context = context;
    }

    public PacoteTuristico PacoteTuristico { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var pacoteturistico = await _context.PacoteTuristico.FirstOrDefaultAsync(m => m.Id == id);
        if (pacoteturistico is null)
        {
            return NotFound();
        }
        else
        {
            PacoteTuristico = pacoteturistico;
        }

        return Page();
    }
}
