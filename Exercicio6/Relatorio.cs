namespace HerancaCsharp.Exercicio6;

public class Relatorio : IImprimivel, IExportavel
{
    public void Imprimir()
    {
        Console.WriteLine("Imprimindo relatório...");
    }

    public void Exportar()
    {
        Console.WriteLine("Exportando relatório para PDF...");
    }
}
