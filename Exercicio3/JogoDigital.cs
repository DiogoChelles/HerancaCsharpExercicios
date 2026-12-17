namespace HerancaCsharp.Exercicio3;

public class JogoDigital : Jogo
{
    public double TamanhoDownloadGb { get; set; }

    public JogoDigital(string nome, string plataforma, double tamanhoDownloadGb) : base(nome, plataforma)
    {
        TamanhoDownloadGb = tamanhoDownloadGb;
    }

    public override void ExibirInformacoes()
    {
        Console.WriteLine($"Jogo: {Nome}");
        Console.WriteLine($"Plataforma: {Plataforma}");
        Console.WriteLine($"Formato: Digital (download de {TamanhoDownloadGb} GB)");
    }
}
