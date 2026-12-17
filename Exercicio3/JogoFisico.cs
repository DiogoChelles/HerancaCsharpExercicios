namespace HerancaCsharp.Exercicio3;

public class JogoFisico : Jogo
{
    public string TipoMidia { get; set; }

    public JogoFisico(string nome, string plataforma, string tipoMidia) : base(nome, plataforma)
    {
        TipoMidia = tipoMidia;
    }

    public override void ExibirInformacoes()
    {
        Console.WriteLine($"Jogo: {Nome}");
        Console.WriteLine($"Plataforma: {Plataforma}");
        Console.WriteLine($"Formato: Físico (mídia: {TipoMidia})");
    }
}
