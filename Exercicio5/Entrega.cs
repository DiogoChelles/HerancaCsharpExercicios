namespace HerancaCsharp.Exercicio5;

public abstract class Entrega
{
    public double Distancia { get; set; }

    protected Entrega(double distancia)
    {
        Distancia = distancia;
    }

    public abstract decimal CalcularFrete();
}
