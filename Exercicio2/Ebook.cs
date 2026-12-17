namespace HerancaCsharp.Exercicio2;

public class Ebook : ProdutoDigital
{
    public int QuantidadePaginas { get; set; }

    public Ebook(string nome, decimal preco, int quantidadePaginas) : base(nome, preco)
    {
        QuantidadePaginas = quantidadePaginas;
    }

    public override void ExibirInformacoes()
    {
        base.ExibirInformacoes();
        Console.WriteLine($"Páginas: {QuantidadePaginas}");
    }
}
