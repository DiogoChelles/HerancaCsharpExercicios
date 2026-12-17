namespace HerancaCsharp.Exercicio2;

public abstract class ProdutoDigital
{
    public string Nome { get; set; }
    public decimal Preco { get; set; }

    protected ProdutoDigital(string nome, decimal preco)
    {
        Nome = nome;
        Preco = preco;
    }

    public virtual void ExibirInformacoes()
    {
        Console.WriteLine($"Produto: {Nome}");
        Console.WriteLine($"Preço: {Preco:C}");
    }
}
