using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using FluentValidation;
using GloboClima.Data.Repositories;
using GloboClima.Domain.Interfaces;
using GloboClima.Domain.Models;
using GloboClima.Shared.Requests;
using GloboClima.Shared.Responses;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace GloboClima.Endpoints.Favoritos;

public static class FavoritosEndpoints
{
    public static void MapFavoritosEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("Favoritos").RequireAuthorization();

        group.MapGet("GetFavoritosByUserIdEndpoint", GetFavoritosByUserIdEndpoint.ExecuteAsync)
            .WithTags("Obter Favoritos por Usuario");

        group.MapPost("/PostFavoritarEndpoint", PostFavoritarEndpoint.ExecuteAsync)
            .WithTags("Favoritar País ou Cidade");

        group.MapDelete("/DeleteFavoritoEndpoint/{id}", DeleteFavoritoEndpoint.ExecuteAsync)
            .WithTags("Remover País ou Cidade dos favoritos");
    }
}

public class PostFavoritarEndpoint : EndpointsExtensions
{
    internal static async Task<IResult> ExecuteAsync([FromBody] FavoritoRequest request,
        IUnitOfWork unitOfWork,
        IDynamoDBContext context,
        IFavoritoRepository favoritoRepository,
        [FromHeader(Name = "Authorization")] string authorizationHeader) // pega o token do header
    {
        // Extrair JWT do header Bearer
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(authorizationHeader.Replace("Bearer ", ""));
        var sub = jwtToken.Claims.First(c => c.Type == "sub").Value;
        request.UsuarioId = sub;

        // Query usando QueryOperationConfig
        var queryConfig = new QueryOperationConfig
        {
            IndexName = "UsuarioId-index", // nome do GSI
            KeyExpression = new Expression
            {
                ExpressionStatement = "UsuarioId = :v_usuarioId",
                ExpressionAttributeValues = new Dictionary<string, DynamoDBEntry>
                {
                    { ":v_usuarioId", sub }
                }
            }
        };

        // Executa a query
        var search = context.FromQueryAsync<Favorito>(queryConfig);

        var favoritos = await search.GetRemainingAsync();

        if (favoritos.Any(x => x.Cidade == request.Cidade) ||
            favoritos.Any(x => x.Pais == request.Pais))
        {
            return CustomResults(erros: ["Cidade ou país ja favoritado."]);
        }

        var favorito = FavoritoFactory.Criar(request);

        await favoritoRepository.Adicionar(favorito);
        await unitOfWork.SaveChangesAsync();

        return CustomResults();
    }

}

public class DeleteFavoritoEndpoint : EndpointsExtensions
{
    internal static async Task<IResult> ExecuteAsync([FromRoute] Guid id, IUnitOfWork unitOfWork,
        IFavoritoRepository favoritoRepository, IDynamoDBContext context)
    {
        // Busca o item pelo Id
        var favorito = await context.LoadAsync<Favorito>(id);

        if (favorito is null)
            return CustomResults(erros: ["Favorito não encontrado."]);

        // Deleta o item
        await favoritoRepository.Remover(favorito.Id);
        await unitOfWork.SaveChangesAsync();

        return CustomResults();
    }
}

public class GetFavoritosByUserIdEndpoint : EndpointsExtensions
{
    //64f81438-7041-7046-0263-77f721a04f1b
    internal static async Task<FavoritoResponse[]> ExecuteAsync([FromHeader(Name = "Authorization")] string authorizationHeader, IDynamoDBContext context)
    {
        try
        {
            // Extrair JWT do header Bearer
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(authorizationHeader.Replace("Bearer ", ""));
            var sub = jwtToken.Claims.First(c => c.Type == "sub").Value;

            // Query usando QueryOperationConfig
            var queryConfig = new QueryOperationConfig
            {
                IndexName = "UsuarioId-index", // nome do GSI
                KeyExpression = new Expression
                {
                    ExpressionStatement = "UsuarioId = :v_usuarioId",
                    ExpressionAttributeValues = new Dictionary<string, DynamoDBEntry>
                    {
                        { ":v_usuarioId", sub }
                    }
                }
            };

            // Executa a query
            var search = context.FromQueryAsync<Favorito>(queryConfig);

            var favoritos = await search.GetRemainingAsync();

            var favoritosResult = new List<FavoritoResponse>();

            foreach (var item in favoritos)
            {
                favoritosResult.Add(new FavoritoResponse
                {
                    Id = item.Id,
                    DataCadastro = item.DataCadastro,
                    DataAlteracao = item.DataAlteracao,
                    Ativo = item.Ativo,
                    UsuarioId = item.UsuarioId,
                    Cidade = item.Cidade,
                    Pais = item.Pais
                });
            }

            return favoritosResult.ToArray();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}