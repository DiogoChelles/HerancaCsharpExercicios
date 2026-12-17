namespace HerancaCsharp.Exercicio4;

public class NotificacaoEmail : Notificacao
{
    public override void Enviar()
    {
        Console.WriteLine("Enviando notificação por E-mail...");
    }
}
