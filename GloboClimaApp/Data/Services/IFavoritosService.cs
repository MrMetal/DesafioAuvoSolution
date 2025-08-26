using Blazored.LocalStorage;
using GloboClima.Shared;
using GloboClima.Shared.Requests;
using GloboClima.Shared.Responses;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace GloboClimaApp.Data.Services;

public interface IFavoritosService
{
    Task<ResultData> Adicionar(FavoritoRequest entity);
    Task<FavoritoResponse[]?> ObterFavoritosPorUsuarioId();
    Task<bool> RemoverFavorito(Guid id);
}

public class FavoritosService(ILocalStorageService localStorageService) : IFavoritosService
{
    public async Task<ResultData> Adicionar(FavoritoRequest entity)
    {
        var baseApiConnection = new BaseApiConnection();
        var connection = baseApiConnection.Connection();

        var uri = baseApiConnection.BaseUrl($"/Favoritos/PostFavoritarEndpoint");

        var checkedToken = await localStorageService.GetItemAsync<string>("est.token");

        try
        {
            connection.client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", checkedToken!);

            var sendObject = JsonConvert.SerializeObject(entity);

            var response = await connection.client
                .PostAsync(uri, new StringContent(sendObject, Encoding.UTF8, "application/json"));

            var result = await response.Content.ReadAsStringAsync();
            var resultData = JsonConvert.DeserializeObject<ResultData>(result);

            return resultData!;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<FavoritoResponse[]?> ObterFavoritosPorUsuarioId()
    {
        var baseApiConnection = new BaseApiConnection();
        var connection = baseApiConnection.Connection();

        var uri = baseApiConnection.BaseUrl($"/Favoritos/GetFavoritosByUserIdEndpoint");

        var checkedToken = await localStorageService.GetItemAsync<string>("est.token");

        try
        {
            connection.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", checkedToken);

            var response = await connection.client.GetAsync(uri);

            if (response.IsSuccessStatusCode == false) return null;

            var resultObject = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<FavoritoResponse[]>(resultObject);


            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<bool> RemoverFavorito(Guid id)
    {
        var baseApiConnection = new BaseApiConnection();
        var connection = baseApiConnection.Connection();

        var uri = baseApiConnection.BaseUrl($"/Favoritos/DeleteFavoritoEndpoint/{id}");

        var checkedToken = await localStorageService.GetItemAsync<string>("est.token");

        try
        {
            connection.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", checkedToken);

            var response = await connection.client.DeleteAsync(uri);

            if (response.IsSuccessStatusCode == false) return false;

            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}