using System.ComponentModel.DataAnnotations;

using LardsjTech.Api.Commands.CustomerCommands;

namespace LardsjTech.Api.Entities;

public class Customer
{
    [Key]
    public Guid Id { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public string TradeName { get; private set; } = string.Empty;
    public string IdentificationNumber { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public Customer() { }
    public Customer(AddCustomerCommand command)
    {
        CustomerName = command.CustomerName;
        TradeName = command.TradeName;
        IdentificationNumber = command.IdentificationNumber;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(UpdateCustomerCommand command)
    {
        CustomerName = command.CustomerName;
        TradeName = command.TradeName;
        IdentificationNumber = command.IdentificationNumber;
        UpdatedAt = DateTime.UtcNow;
    }
}
