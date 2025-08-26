using System.Text;
using GloboClima.Shared;
using GloboClima.Shared.Responses;
using Newtonsoft.Json;

namespace GloboClimaApp.Data.Services;

public interface IAuthService
{
    Task<ResultData> Login(LoginViewModel loginViewModel);
}

public class AuthService : IAuthService
{
    public async Task<ResultData> Login(LoginViewModel loginViewModel)
    {
        var connection = Connection();
        var endpoint = BaseUrl("Auth/loginEndpoint");

        try
        {
            var loginObject = JsonConvert.SerializeObject(loginViewModel);

            var response = await connection.client
                .PostAsync(endpoint,
                    new StringContent(loginObject, Encoding.UTF8, "application/json"));

            if (response.IsSuccessStatusCode)
            {
                var resultObject = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ResultData>(resultObject);

                var xxx = new ResultData
                {
                    Success = true,
                    Data = result!.Data
                };

                return xxx;
            }

            var errors = await response.Content.ReadAsStringAsync();
            var errorResult = JsonConvert.DeserializeObject<ResultData>(errors);

            if (errorResult is null)
            {
                return new ResultData
                {
                    Success = false,
                    Errors = ["Login Inválido"]
                };
            }

            return new ResultData
            {
                Success = false,
                Data = errorResult!.Data,
                Errors = errorResult.Errors
            };
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }


    public (string baseAddress, HttpClient client) Connection()
    {
        var client = new HttpClient();

        var baseAddress = "https://localhost:7064";

        return (baseAddress, client);
    }

    public string BaseUrl(string endpoint)
    {
        var connection = Connection();

        return $"{connection.baseAddress}/" + endpoint;
    }
}