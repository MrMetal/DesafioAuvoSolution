namespace GloboClima.Domain.Notifications;

public class Notificacao(string? mensagem)
{
    public string Mensagem { get; set; } = mensagem ?? string.Empty;
}