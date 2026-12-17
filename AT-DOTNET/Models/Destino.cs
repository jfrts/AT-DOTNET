using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace AT_DOTNET.Models;

public class Destino()
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Pais { get; set; } = string.Empty;
    [ValidateNever]
    public List<PacoteTuristico> Pacotes { get; set; } = [];
}