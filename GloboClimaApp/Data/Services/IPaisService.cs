using GloboClima.Shared.Responses;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using Blazored.LocalStorage;

namespace GloboClimaApp.Data.Services;

public interface IPaisService
{
    Task<PaisesResponse?> ObterPais(string pais);
}

public class PaisService(ILocalStorageService localStorageService) : IPaisService
{
    public async Task<PaisesResponse?> ObterPais(string pais)
    {
        var baseApiConnection = new BaseApiConnection();
        var connection = baseApiConnection.Connection();

        var uri = baseApiConnection.BaseUrl($"/Paises/GetPaisEndpoint?pais={pais}");

        var checkedToken = await localStorageService.GetItemAsync<string>("est.token");

        try
        {
            connection.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", checkedToken);

            var response = await connection.client.GetAsync(uri);

            if (response.IsSuccessStatusCode == false) return null;

            var resultObject = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<PaisesResponse>(resultObject);


            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}