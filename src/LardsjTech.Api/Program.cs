using Lardsjtech.Mediator.Extensions;

using LardsjTech.Api.Data;
using LardsjTech.Api.Data.Repository;
using LardsjTech.Api.DTO.CustomesDtos;
using LardsjTech.Api.Interfaces.Repositories;
using LardsjTech.Api.Interfaces.Services;
using LardsjTech.Api.Services;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMediator(typeof(Program).Assembly);
builder.Services.AddScoped<IRepository, Repository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddDbContext<LardsjDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("default")));

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

app.MapPost("/customer/add", async (CustomerRequestDto request, ICustomerService service)
    => await service.CreateAsync(request, CancellationToken.None)
);

await app.RunAsync();