namespace HerancaCsharp.Exercicio4;

public class NotificacaoSMS : Notificacao
{
    public override void Enviar()
    {
        Console.WriteLine("Enviando notificação por SMS...");
    }
}
