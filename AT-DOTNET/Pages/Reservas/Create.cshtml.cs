using System.ComponentModel.DataAnnotations;
using AT_DOTNET.Data;
using AT_DOTNET.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AT_DOTNET.Pages.Reservas;

public class CreateModel(
    ReservaService service, 
    DatabaseContext dbContext
) : PageModel
{
    [BindProperty] 
    public int ClienteId { get; set; }
    
    [BindProperty] 
    public int PacoteTuristicoId { get; set; }
    
    [BindProperty]
    [Required(ErrorMessage = "Informe o nome do responsável.")]
    [MinLength(3, ErrorMessage = "Mínimo de 3 caracteres.")]
    public string NomeResponsavel { get; set; } = string.Empty;

    public SelectList Clientes { get; set; } = null!;
    public SelectList Pacotes { get; set; } = null!;

    public async Task OnGetAsync()
    {
        Clientes = new SelectList(await dbContext.Clientes.ToListAsync(), "Id", "Nome");
        Pacotes = new SelectList(await dbContext.PacotesTuristicos.ToListAsync(), "Id", "Titulo");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var (ok, erro) = await service.CriarAsync(ClienteId, PacoteTuristicoId);
        if (!ok) ModelState.AddModelError("", erro);

        Clientes = new SelectList(await dbContext.Clientes.ToListAsync(), "Id", "Nome");
        Pacotes = new SelectList(await dbContext.PacotesTuristicos.ToListAsync(), "Id", "Titulo");
        return Page();
    }
}