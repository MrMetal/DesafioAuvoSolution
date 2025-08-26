using Blazored.LocalStorage;
using GloboClima.Shared.Responses;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using GloboClima.Shared;

namespace GloboClimaApp.Data.Services;

public interface IClimaService
{
    Task<ClimaResponse?> ObterClima(string cidade);
}

public class ClimaService(ILocalStorageService localStorageService) : IClimaService
{
    public async Task<ClimaResponse?> ObterClima(string cidade)
    {
        var baseApiConnection = new BaseApiConnection();
        var connection = baseApiConnection.Connection();

        var uri = baseApiConnection.BaseUrl($"/Climas/GetClimaEndpoint?cidade={cidade}");

        var checkedToken = await localStorageService.GetItemAsync<string>("est.token");

        try
        {
            connection.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", checkedToken);

            var response = await connection.client.GetAsync(uri);

            if (response.IsSuccessStatusCode == false) return null;

            var resultObject = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<Result<ClimaResponse>>(resultObject);

            return result!.Data;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}