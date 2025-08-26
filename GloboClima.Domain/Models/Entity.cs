using Amazon.DynamoDBv2.DataModel;

namespace GloboClima.Domain.Models;

public abstract class Entity
{
    [DynamoDBHashKey] // PK
    public Guid Id { get; set; } = Guid.NewGuid();

    [DynamoDBProperty]
    public DateTime DataCadastro { get; set; } = DateTime.Now;

    [DynamoDBProperty]
    public DateTime DataAlteracao { get; set; }

    [DynamoDBProperty]
    public bool Ativo { get; set; }
}