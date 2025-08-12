using LardsjTech.Api.DTO.CustomesDtos;
using LardsjTech.Api.Result;

namespace LardsjTech.Api.Interfaces.Services;

public interface ICustomerService
{
    Task<ApiResult> CreateAsync(CustomerRequestDto request, CancellationToken cancellationToken);
}
