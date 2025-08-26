using GloboClima.Domain.Models;
using GloboClima.Shared.Requests;

namespace GloboClima.Endpoints.Favoritos;

public static class FavoritoFactory
{
    public static Favorito Criar(FavoritoRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.Cidade))
        {
            return new Favorito(request.UsuarioId, request.Cidade, null);
        }
        else if (!string.IsNullOrWhiteSpace(request.Pais))
        {
            return new Favorito(request.UsuarioId, null, request.Pais);
        }

        throw new ArgumentException("É necessário informar pelo menos uma Cidade ou um País.");
    }
}
