namespace LardsjTech.Api.Interfaces.Repositories;

public interface IRepository
{
    Task AddAsync<T>(T entity, CancellationToken cancellationToken) where T : class;
    Task UpdateAsync<T>(T entity, CancellationToken cancellationToken) where T : class;
    Task DeleteAsync<T>(T entity, CancellationToken cancellationToken) where T : class;
}
