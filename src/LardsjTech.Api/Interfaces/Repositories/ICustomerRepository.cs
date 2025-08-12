using LardsjTech.Api.Entities;

namespace LardsjTech.Api.Interfaces.Repositories;

public interface ICustomerRepository
{
    Task<IEnumerable<Customer>> GetAllAsync(CancellationToken cancellationToken);
    Task<Customer?> GetById(Guid id, CancellationToken cancellationToken);
    Task<Customer?> GetByIdentifierDocumentNumberAsync(string identifierDocumentNumber, CancellationToken cancellationToken);
}
