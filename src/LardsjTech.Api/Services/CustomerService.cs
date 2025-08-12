using Lardsjtech.Mediator.Interfaces;

using LardsjTech.Api.Commands.CustomerCommands;
using LardsjTech.Api.DTO.CustomesDtos;
using LardsjTech.Api.Interfaces.Services;
using LardsjTech.Api.Result;

namespace LardsjTech.Api.Services;

public class CustomerService(IMediator mediator) : ICustomerService
{
    public async Task<ApiResult> CreateAsync(CustomerRequestDto request, CancellationToken cancellationToken) 
    {
         var command = new AddCustomerCommand
         {
             CustomerName = request.CustomerName,
             TradeName = request.TradeName,
             IdentificationNumber = request.IdentificationNumber,
         };
        
        var result = await mediator.Send(command, cancellationToken);
        
        return ApiResult.Ok();
    }
}