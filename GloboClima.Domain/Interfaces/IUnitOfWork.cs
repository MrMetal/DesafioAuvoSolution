namespace GloboClima.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    Task SaveChangesAsync();
}