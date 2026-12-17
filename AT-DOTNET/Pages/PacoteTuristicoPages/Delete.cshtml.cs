using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT_DOTNET.Models;
using Microsoft.AspNetCore.Authorization;

namespace AT_DOTNET.Pages.PacoteTuristicoPages;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly NewDbContext _context;

    public DeleteModel(NewDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var pacoteturistico = await _context.PacoteTuristico.FindAsync(id);
        if (pacoteturistico != null)
        {
            PacoteTuristico = pacoteturistico;
            _context.PacoteTuristico.Remove(PacoteTuristico);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
