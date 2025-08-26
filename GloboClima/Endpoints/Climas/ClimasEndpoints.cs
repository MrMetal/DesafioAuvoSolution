using GloboClima.Shared.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;

namespace GloboClima.Endpoints.Climas;

public static class ClimasEndpoints
{
    public static void MapClimasEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("Climas").RequireAuthorization();

        group.MapGet("/GetClimaEndpoint", GetClimaEndpoint.ExecuteAsync).WithTags("Obter Clima");
    }
}

public class GetClimaEndpoint : EndpointsExtensions
{
    internal static async Task<IResult> ExecuteAsync([FromQuery] string? cidade,
        [FromServices] IHttpClientFactory httpClientFactory)
    {
        if (string.IsNullOrWhiteSpace(cidade))
            return CustomResults(erros: ["É necessário preencher o nome da cidade."]);

        const string weatherApiKey = "fd2ca84e3ce0cdb62988f340b61d56e8"; // pega da configuração
        var client = httpClientFactory.CreateClient("OpenWeather");

        // Montar query string
        var query = new Dictionary<string, string>
        {
            ["q"] = cidade,
            ["appid"] = weatherApiKey!,
            ["units"] = "metric"
        };

        var url = QueryHelpers.AddQueryString("https://api.openweathermap.org/data/2.5/weather", query); // precisa do Microsoft.AspNetCore.WebUtilities

        var response = await client.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            return CustomResults(erros: ["Cidade não encontrada!"]);

        var content = await response.Content.ReadAsStringAsync();
        dynamic data = JsonConvert.DeserializeObject(content!) ?? throw new InvalidOperationException();

        var result = new ClimaResponse
        {
            Cidade = data.name,
            Descricao = data.weather[0].description,
            Temperatura = data.main.temp,
            SensacaoTermica = data.main.feels_like
        };

        return CustomResults(result);
    }
}