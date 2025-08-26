using Amazon.DynamoDBv2;
using GloboClima.Domain.Interfaces;

namespace GloboClima.Data.UoW;

public class UnitOfWork(IAmazonDynamoDB dynamoDb) : IUnitOfWork
{
    public Task SaveChangesAsync()
    {
        try
        {
            // No DynamoDB, cada operação já salva imediatamente.
            return Task.CompletedTask;
        }
        catch (Exception e)
        {
            throw new Exception(e.Message);
        }
    }

    public void Dispose()
    {
        // DynamoDBContext não precisa de Dispose explícito,
        // mas deixamos o padrão para consistência.
        GC.SuppressFinalize(this);
    }
}