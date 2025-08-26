using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using System.Security.Cryptography;
using System.Text;

namespace GloboClima.Services;

public class CognitoAuthService
{
    private readonly IAmazonCognitoIdentityProvider _cognito;
    private readonly string _clientId;
    private readonly string _userPoolId;
    private readonly string _clientSecret;

    public CognitoAuthService(IAmazonCognitoIdentityProvider cognito, IConfiguration config)
    {
        _cognito = cognito;
        _clientId = config["AWS:ClientId"] ?? throw new Exception("ClientId não encontrado no config");
        _userPoolId = config["AWS:UserPoolId"] ?? throw new Exception("UserPoolId não encontrado no config");
        _clientSecret = config["AWS:ClientSecret"] ?? throw new Exception("ClientSecret não encontrado no config");
    }

    public async Task<string?> LoginAsync(string username, string password, string? newPassword = null)
    {
        var request = new AdminInitiateAuthRequest
        {
            UserPoolId = _userPoolId,
            ClientId = _clientId,
            AuthFlow = AuthFlowType.ADMIN_NO_SRP_AUTH,
            AuthParameters = new Dictionary<string, string>
        {
            { "USERNAME", username },
            { "PASSWORD", password },
            { "SECRET_HASH", CognitoHelper.GenerateSecretHash(username, _clientId, _clientSecret) },
        }
        };

        try
        {
            var response = await _cognito.AdminInitiateAuthAsync(request);

            // Login normal
            if (response.AuthenticationResult != null)
                return response.AuthenticationResult.IdToken;

            // Desafio: usuário precisa alterar a senha
            if (response.ChallengeName == ChallengeNameType.NEW_PASSWORD_REQUIRED)
            {
                // Usa newPassword se passado, senão usa password
                var finalPassword = newPassword ?? password;

                var challengeResponse = new AdminRespondToAuthChallengeRequest
                {
                    UserPoolId = _userPoolId,
                    ClientId = _clientId,
                    ChallengeName = ChallengeNameType.NEW_PASSWORD_REQUIRED,
                    Session = response.Session,
                    ChallengeResponses = new Dictionary<string, string>
                {
                    { "USERNAME", username },
                    { "NEW_PASSWORD", finalPassword },
                    { "SECRET_HASH", CognitoHelper.GenerateSecretHash(username, _clientId, _clientSecret) }
                }
                };

                var challengeResult = await _cognito.AdminRespondToAuthChallengeAsync(challengeResponse);
                return challengeResult.AuthenticationResult?.IdToken;
            }

            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro Cognito: {ex.Message}");
            return null;
        }
    }

    public static class CognitoHelper
    {
        public static string GenerateSecretHash(string username, string clientId, string clientSecret)
        {
            var dataString = username + clientId;
            var keyBytes = Encoding.UTF8.GetBytes(clientSecret);
            var dataBytes = Encoding.UTF8.GetBytes(dataString);

            using var hmac = new HMACSHA256(keyBytes);
            var hash = hmac.ComputeHash(dataBytes);

            return Convert.ToBase64String(hash);
        }
    }
}
