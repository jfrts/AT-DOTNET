namespace AT_DOTNET.Models;

public class Reserva
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public int PacoteTuristicoId { get; set; }
    public PacoteTuristico PacoteTuristico { get; set; } = null!;
    public DateTime DataReserva { get; set; } = DateTime.Today;
    
    public event Action<string>? CapacityReached;

    public void VerificarCapacidade(int totalReservas, int capacidade)
    {
        if (totalReservas >= capacidade)
            CapacityReached?.Invoke($"Pacote esgotado: {totalReservas}/{capacidade} reservas.");
    }
}