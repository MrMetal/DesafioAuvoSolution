using GloboClima.Shared;

namespace GloboClima.Endpoints;

public abstract class EndpointsExtensions
{
    public static List<string> ErrosList { get; set; } = [];

    protected static IResult CustomResults(string[]? erros = null)
    {
        return CustomResults<object>(default, erros);
    }

    protected static IResult CustomResults<T>(T? result = default!, string[]? erros = null)
    {
        var operacoes = OperacaoValida(erros)
            ? Results.Ok(new Result<T>
            {
                StatusCode = 200,
                Success = true,
                Data = result
            })
            : Results.BadRequest(new Result<T>
            {
                Success = false,
                Errors = ErrosList
            });

        ErrosList = [];

        return operacoes;
    }

    protected static bool OperacaoValida(string[]? erros)
    {
        if (erros is null || erros.Length <= 0) return true;

        foreach (var item in erros) ErrosList.Add(item);

        return false;
    }
}