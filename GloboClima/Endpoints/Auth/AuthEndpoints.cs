using GloboClima.Services;
using GloboClima.Shared.Requests;
using Microsoft.AspNetCore.Mvc;

namespace GloboClima.Endpoints.Auth;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        //var group = app.MapGroup("Auth").RequireAuthorization();
        var group = app.MapGroup("Auth");

        group.MapPost("/loginEndpoint", LoginEndpoint.ExecuteAsync).WithTags("Login Cognito");
    }
}

public class LoginEndpoint : EndpointsExtensions
{
    internal static async Task<IResult> ExecuteAsync(
        [FromBody] LoginRequest request,
        [FromServices] CognitoAuthService cognitoAuthService)
    {
        // Aqui você pode passar a nova senha igual à temporária,
        // ou qualquer senha que queira definir no primeiro login
        var token = await cognitoAuthService.LoginAsync(
            request.Email!,
            request.Password!,
            request.Password // opcional, se quiser definir nova senha
        );

        return token != null ?
            // Login bem-sucedido, retorna JWT
            CustomResults(token) :
            // Caso a autenticação falhe (senha incorreta, usuário inexistente, etc.)
            Results.Unauthorized();
    }
}

