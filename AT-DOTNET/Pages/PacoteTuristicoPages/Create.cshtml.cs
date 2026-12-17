using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT_DOTNET.Models;

namespace AT_DOTNET.Pages.PacoteTuristicoPages;

public class CreateModel(NewDbContext context) : PageModel
{
    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public PacoteTuristico PacoteTuristico { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        context.PacoteTuristico.Add(PacoteTuristico);
        await context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
