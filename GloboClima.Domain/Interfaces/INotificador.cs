using GloboClima.Domain.Notifications;

namespace GloboClima.Domain.Interfaces;

public interface INotificador
{
    bool TemNotificacao();
    List<Notificacao> ObterNotificacoes();
    IEnumerable<string> ListarNotificacoes();
    void Notificar(string mensagem);
}