using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace AT_DOTNET.Models;

public class PacoteTuristico
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Informe o título.")]
    [MinLength(3, ErrorMessage = "Título deve ter no mínimo 3 caracteres.")]
    public string Titulo { get; set; } = string.Empty;
    
    [Required]
    public DateTime DataInicio { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Capacidade deve ser maior que zero.")]
    public int CapacidadeMaxima { get; set; }
    
    [Range(0.01, double.MaxValue, ErrorMessage = "Preço inválido.")]
    public decimal Preco { get; set; }
    
    [ValidateNever]
    public List<Destino> Destinos { get; set; } = [];
    
    [ValidateNever]
    public List<Reserva> Reservas { get; set; } = [];
    
    public bool IsDeleted { get; set; } = false;
}