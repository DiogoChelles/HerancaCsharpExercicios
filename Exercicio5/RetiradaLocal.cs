namespace HerancaCsharp.Exercicio5;

public class RetiradaLocal : Entrega
{
    public RetiradaLocal() : base(0) { }

    public override decimal CalcularFrete()
    {
        return 0m;
    }
}
