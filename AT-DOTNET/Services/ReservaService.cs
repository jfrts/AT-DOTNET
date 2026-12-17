using AT_DOTNET.Data;
using AT_DOTNET.Models;
using Microsoft.EntityFrameworkCore;

namespace AT_DOTNET.Services;

public class ReservaService(DatabaseContext dbContext, LogService log)
{
    public async Task<(bool ok, string erro)> CriarAsync(int clienteId, int pacoteId)
    {
        var cliente = await dbContext.Clientes.FindAsync(clienteId);
        if (cliente == null) 
            return (false, "Cliente não encontrado.");

        var pacote = await dbContext.PacotesTuristicos
            .Include(p => p.Reservas)
            .FirstOrDefaultAsync(p => p.Id == pacoteId);
        
        if (pacote == null) return (false, "Pacote não encontrado.");

        if (pacote.DataInicio <= DateTime.Today)
            return (false, "Pacote com data passada.");

        if (pacote.Reservas.Count >= pacote.CapacidadeMaxima)
            return (false, "Pacote lotado.");

        var jaReservou = await dbContext.Reservas
            .AnyAsync(r => r.ClienteId == clienteId && r.PacoteTuristicoId == pacoteId);
        
        if (jaReservou)
            return (false, "Cliente já reservou este pacote.");

        var reserva = new Reserva
        {
            ClienteId = clienteId,
            PacoteTuristicoId = pacoteId,
            DataReserva = DateTime.Today
        };
        dbContext.Reservas.Add(reserva);
        await dbContext.SaveChangesAsync();
        
        reserva.CapacityReached += log.Log;

        var total = await dbContext.Reservas.CountAsync(r => r.PacoteTuristicoId == pacoteId);
        reserva.VerificarCapacidade(total, pacote.CapacidadeMaxima);

        log.Log($"Reserva criada: {cliente.Nome} - {pacote.Titulo}");
        return (true, "");
    }
}