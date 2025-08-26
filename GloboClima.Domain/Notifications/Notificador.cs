using GloboClima.Domain.Interfaces;

namespace GloboClima.Domain.Notifications;

public class Notificador : INotificador
{
    private readonly List<Notificacao> _notificacoes = [];

    public IEnumerable<string> ListarNotificacoes() => _notificacoes.Select(notficacao => notficacao.Mensagem).ToList();

    public void Notificar(string mensagem) => _notificacoes.Add(new Notificacao(mensagem));
    
    public List<Notificacao> ObterNotificacoes() => _notificacoes;

    public bool TemNotificacao() => _notificacoes.Any();
}