namespace HerancaCsharp.Exercicio5;

public class EntregaEconomica : Entrega
{
    private const decimal ValorPorKm = 1.20m;

    public EntregaEconomica(double distancia) : base(distancia) { }

    public override decimal CalcularFrete()
    {
        return (decimal)Distancia * ValorPorKm;
    }
}
