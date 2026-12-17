using AT_DOTNET.Data;
using AT_DOTNET.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AT_DOTNET.Pages.Clientes;

public class CreateModel(DatabaseContext dbContext) : PageModel
{
    [BindProperty] 
    public Cliente Cliente { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        dbContext.Clientes.Add(Cliente);
        await dbContext.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}