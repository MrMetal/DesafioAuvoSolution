using Amazon.DynamoDBv2.DataModel;

namespace GloboClima.Domain.Models;

[DynamoDBTable("Favoritos")]
public class Favorito : Entity
{
    public Favorito() { }

    public Favorito(string usuarioId, string cidade, string pais)
    {
        UsuarioId = usuarioId;
        Cidade = cidade;
        Pais = pais;
    }

    [DynamoDBGlobalSecondaryIndexHashKey("UsuarioId-index")]
    [DynamoDBProperty]
    public string UsuarioId { get; private set; }

    [DynamoDBProperty]
    public string Cidade { get; private set; }  // "Cidade" ou "Pais"

    [DynamoDBProperty]
    public string Pais { get; private set; } 
}