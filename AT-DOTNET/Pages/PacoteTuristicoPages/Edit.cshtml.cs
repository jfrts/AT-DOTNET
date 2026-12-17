using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT_DOTNET.Models;

namespace AT_DOTNET.Pages.PacoteTuristicoPages;

public class EditModel : PageModel
{
    private readonly NewDbContext _context;

    public EditModel(NewDbContext context)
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
        PacoteTuristico = pacoteturistico;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(PacoteTuristico).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PacoteTuristicoExists(PacoteTuristico.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool PacoteTuristicoExists(int id)
    {
        return _context.PacoteTuristico.Any(e => e.Id == id);
    }
}
