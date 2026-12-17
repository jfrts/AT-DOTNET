using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace AT_DOTNET.Models;

public class Cliente()
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Informe o nome.")]
    [MinLength(3, ErrorMessage = "Nome deve ter no mínimo 3 caracteres.")]
    public string Nome { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(100, ErrorMessage = "Máximo de 100 caracteres.")]
    public string Email { get; set; } = string.Empty;
    
    [ValidateNever]
    public List<Reserva> Reservas { get; set; } = [];
}