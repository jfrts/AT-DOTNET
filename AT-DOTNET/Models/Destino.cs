namespace AT_DOTNET.Models;

public class Destino()
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Pais { get; set; }
    public List<PacoteTuristico> Pacotes { get; set; }
}