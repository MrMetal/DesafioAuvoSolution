using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using GloboClima.Shared.Responses;

namespace GloboClima.Endpoints.Paises;

public static class PaisesEndpoints
{
    public static void MapPaisesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("Paises").RequireAuthorization();

        group.MapGet("/GetPaisEndpoint", GetPaisEndpoint.ExecuteAsync).WithTags("Obter País");
    }
}

public class GetPaisEndpoint : EndpointsExtensions
{
    internal static async Task<IResult> ExecuteAsync([FromQuery] string? pais,
        [FromServices] IHttpClientFactory httpClientFactory)
    {
        if (string.IsNullOrWhiteSpace(pais))
            return CustomResults(erros: ["É necessário preencher o nome do país."]);

        var client = httpClientFactory.CreateClient("OpenCountry");

        var url = $"https://restcountries.com/v3.1/name/{pais}";

        var response = await client.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            throw new Exception("Erro ao consultar o país");

        var content = await response.Content.ReadAsStringAsync();

        // A API retorna uma lista de países
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };


        var countries = JsonSerializer.Deserialize<List<JsonElement>>(content, options);

        var listaPaisesResponse = new List<PaisResponse>();

        if (countries != null)
        {
            listaPaisesResponse.AddRange(countries.Select(country => new PaisResponse
            {
                Name = country.GetProperty("name").GetProperty("common").GetString()!,
                OfficialName = country.GetProperty("name").GetProperty("official").GetString()!,
                Capital = country.TryGetProperty("capital", out var cap) ? cap[0].GetString()! : "N/A",
                Region = country.GetProperty("region").GetString()!,
                SubRegion = country.TryGetProperty("subregion", out var sub) ? sub.GetString()! : "N/A",
                Population = country.GetProperty("population").GetInt64(),
                Flag = country.GetProperty("flags").GetProperty("png").GetString()!
            }));
        }

        return CustomResults(listaPaisesResponse);
    }
}