using HerancaCsharp.Exercicio1;
using HerancaCsharp.Exercicio2;
using HerancaCsharp.Exercicio3;
using HerancaCsharp.Exercicio4;
using HerancaCsharp.Exercicio5;
using HerancaCsharp.Exercicio6;

// *************** Exercício 1 ****************

// var carro = new Carro("Toyota", "Corolla", 4);
// var moto = new Motocicleta("Honda", "CB 500", 500);
// carro.ExibirInformacoes();
// Console.WriteLine();
// moto.ExibirInformacoes();

// *************** Exercício 2 ****************

// var ebook = new Ebook("Aprendendo C#", 49.90m, 320);
// var curso = new CursoOnline("POO com C#", 199.90m, 40);
// ebook.ExibirInformacoes();
// Console.WriteLine();
// curso.ExibirInformacoes();

// *************** Exercício 3 ****************

// var jogoDigital = new JogoDigital("Hades", "PC", 15.5);
// var jogoFisico = new JogoFisico("God of War", "PlayStation 5", "Blu-ray");
// jogoDigital.ExibirInformacoes();
// Console.WriteLine();
// jogoFisico.ExibirInformacoes();

// *************** Exercício 4 ****************

// var notificacoes = new List<Notificacao>
// {
//     new Notificacao(),
//     new NotificacaoEmail(),
//     new NotificacaoSMS(),
//     new NotificacaoPush()
// };
// foreach (var n in notificacoes)
//     n.Enviar();

// *************** Exercício 5 ****************

// var entregas = new List<Entrega>
// {
//     new EntregaExpressa(100),
//     new EntregaEconomica(100),
//     new RetiradaLocal()
// };
// foreach (var entrega in entregas)
//     Console.WriteLine($"{entrega.GetType().Name} ({entrega.Distancia} km): frete = {entrega.CalcularFrete():C}");

// *************** Exercício 6 ****************

var relatorio = new Relatorio();
var contrato = new Contrato();
relatorio.Imprimir();
relatorio.Exportar();
contrato.Imprimir();

static void Titulo(string texto)
{
    Console.WriteLine();
    Console.WriteLine($"===== {texto} =====");
}
