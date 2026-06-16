using System.Text.Json;
using MicroServices.ProductService.API.Controllers;
using MicroServices.ProductService.Application.Commands;
using MicroServices.ProductService.Application.EventHandlers;
using MicroServices.ProductService.Application.Queries;
using MicroServices.ProductService.Domain.Entities;
using MicroServices.ProductService.Domain.Events;
using MicroServices.ProductService.Infrastructure.Data;
using MicroServices.ProductService.Infrastructure.Repositories;
using MicroServices.SharedKernel.CQRS;
using MicroServices.SharedKernel.Infrastructure.Data;
using MicroServices.SharedKernel.Infrastructure.Messaging;
using MicroServices.SharedKernel.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IEventStore, EventStore>();
builder.Services.AddScoped<IOutboxRepository, OutboxRepository>();
builder.Services.AddScoped<IInboxRepository, InboxRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddScoped<ProductEventHandler>();

builder.Services.AddScoped<ICommandHandler<CreateProductCommand, Guid>, CreateProductCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateProductCommand, bool>, UpdateProductCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateProductStockCommand, bool>, UpdateProductStockCommandHandler>();
builder.Services.AddScoped<ICommandHandler<DeactivateProductCommand, bool>, DeactivateProductCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetAllProductsQuery, List<ProductReadModel>>, GetAllProductsQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetProductByIdQuery, ProductReadModel?>, GetProductByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetProductsByCategoryQuery, List<ProductReadModel>>, GetProductsByCategoryQueryHandler>();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

var rabbitMqConnectionString = builder.Configuration.GetConnectionString("RabbitMQ");
builder.Services.AddSingleton<IMessageBus>(new RabbitMqMessageBus(rabbitMqConnectionString!, "product_exchange"));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.Run();
