using Lardsjtech.Mediator.Interfaces;

namespace LardsjTech.Api.Commands.CustomerCommands;

public class UpdateCustomerCommand : IRequest<Guid>
{
    public string CustomerName { get; private set; } = string.Empty;
    public string TradeName { get; private set; } = string.Empty;
    public string IdentificationNumber { get; private set; } = string.Empty;
}
