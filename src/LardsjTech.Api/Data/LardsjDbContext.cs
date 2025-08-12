using LardsjTech.Api.Entities;

using Microsoft.EntityFrameworkCore;

namespace LardsjTech.Api.Data;

public class LardsjDbContext(DbContextOptions<LardsjDbContext> option) : DbContext(option)
{
    public DbSet<Customer> Customers { get; set; } 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LardsjDbContext).Assembly);
    }
}
