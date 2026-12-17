namespace HerancaCsharp.Exercicio5;

public class EntregaExpressa : Entrega
{
    private const decimal ValorPorKm = 2.50m;
    private const decimal TaxaAdicional = 15.00m;

    public EntregaExpressa(double distancia) : base(distancia) { }

    public override decimal CalcularFrete()
    {
        return (decimal)Distancia * ValorPorKm + TaxaAdicional;
    }
}
