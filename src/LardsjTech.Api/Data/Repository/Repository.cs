
using LardsjTech.Api.Interfaces.Repositories;

namespace LardsjTech.Api.Data.Repository;

public class Repository(LardsjDbContext context) : IRepository
{
    public async Task AddAsync<T>(T entity, CancellationToken cancellationToken) where T : class
    {
        await context.Set<T>().AddAsync(entity, cancellationToken);
    }

    public Task DeleteAsync<T>(T entity, CancellationToken cancellationToken) where T : class
    {
        context.Set<T>().Remove(entity);
        return Task.CompletedTask;
    }

    public Task UpdateAsync<T>(T entity, CancellationToken cancellationToken) where T : class
    {
        context.Set<T>().Update(entity);
        return Task.CompletedTask;
    }
}
