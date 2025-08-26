using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using GloboClima.Domain.Interfaces;
using GloboClima.Domain.Models;

namespace GloboClima.Data.Repositories;

public class Repository<TEntity>(IDynamoDBContext context) : IRepository<TEntity> where TEntity : Entity
{

    public async Task Adicionar(TEntity entity)
        => await context.SaveAsync(entity);

    public async Task Atualizar(TEntity entity)
        => await context.SaveAsync(entity);

    public async Task Remover(Guid id)
        => await context.DeleteAsync<TEntity>(id);

    public async Task<TEntity?> ObterPorId(Guid id)
        => await context.LoadAsync<TEntity>(id);

    public async Task<IEnumerable<TEntity>> ObterTodos()
    {
        var conditions = new List<ScanCondition>
        {
            new("Ativo", ScanOperator.Equal, true)
        };

        return await context.ScanAsync<TEntity>(conditions).GetRemainingAsync();
    }

    public async Task<IEnumerable<TEntity>> Buscar(string campo, object valor)
    {
        var conditions = new List<ScanCondition>
        {
            new(campo, ScanOperator.Equal, valor)
        };

        return await context.ScanAsync<TEntity>(conditions).GetRemainingAsync();
    }

    public void Dispose()
    {
        // IDynamoDBContext não precisa ser explicitamente descartado,
        // mas mantemos Dispose para compatibilidade com padrões.
        GC.SuppressFinalize(this);
    }
}