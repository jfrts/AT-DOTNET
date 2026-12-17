using AT_DOTNET.Delegates;

namespace AT_DOTNET.Services;

public class DescontoService
{
    public const decimal PercentualDesconto = 10;
    public CalculateDelegate CalcularDesconto { get; }

    public DescontoService()
    {
        CalcularDesconto = preco => preco * (100 - PercentualDesconto) / 100;
    }
    
    public decimal AplicarDesconto(decimal preco) => CalcularDesconto(preco);
}