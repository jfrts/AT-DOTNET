using AT_DOTNET.Data;
using AT_DOTNET.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AT_DOTNET.Pages.Pacotes;

public class CreateModel(DatabaseContext dbContext) : PageModel
{
    [BindProperty] 
    public PacoteTuristico Pacote { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        dbContext.PacotesTuristicos.Add(Pacote);
        await dbContext.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}