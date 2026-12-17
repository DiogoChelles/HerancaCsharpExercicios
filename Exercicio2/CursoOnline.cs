namespace HerancaCsharp.Exercicio2;

public class CursoOnline : ProdutoDigital
{
    public int CargaHoraria { get; set; }

    public CursoOnline(string nome, decimal preco, int cargaHoraria) : base(nome, preco)
    {
        CargaHoraria = cargaHoraria;
    }

    public override void ExibirInformacoes()
    {
        base.ExibirInformacoes();
        Console.WriteLine($"Carga horária: {CargaHoraria}h");
    }
}
