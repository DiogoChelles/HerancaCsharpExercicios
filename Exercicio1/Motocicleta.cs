namespace HerancaCsharp.Exercicio1;

public class Motocicleta : Veiculo
{
    public int Cilindradas { get; set; }

    public Motocicleta(string marca, string modelo, int cilindradas) : base(marca, modelo)
    {
        Cilindradas = cilindradas;
    }

    public override void ExibirInformacoes()
    {
        base.ExibirInformacoes();
        Console.WriteLine($"Cilindradas: {Cilindradas}cc");
    }
}
