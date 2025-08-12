using Lardsjtech.Mediator.Interfaces;

using LardsjTech.Api.Entities;
using LardsjTech.Api.Interfaces.Repositories;

namespace LardsjTech.Api.Commands.CustomerCommands;

public class AddCustomerCommand : IRequest<Guid>
{
    public string CustomerName { get; set; } = string.Empty;
    public string TradeName { get; set; } = string.Empty;
    public string IdentificationNumber { get; set; } = string.Empty;
    internal class AddCustomerCommandHandler : IRequestHandler<AddCustomerCommand, Guid>
    {
        private readonly IRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        public AddCustomerCommandHandler(IRepository repository, IUnitOfWork unitOfWork )
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Guid> Handle(AddCustomerCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            var customer = new Customer(request);
            await _repository.AddAsync(customer, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return customer.Id;
        }
    }
}
