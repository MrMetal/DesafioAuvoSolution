namespace GloboClimaApp.Data;

public class BaseApiConnection
{
    public BaseApiConnection()
    {
        Connection();
        BaseUrl(string.Empty);
    }

    public (string baseAddress, HttpClient client) Connection()
    {
        var client = new HttpClient();

        const string baseAddress = "https://localhost:7064";

        return (baseAddress, client);
    }

    public string BaseUrl(string endpoint)
    {
        var connection = Connection();

        return $"{connection.baseAddress}" + endpoint;
    }
}