using System.Text.Json;
using MicroServices.OrderService.API.Controllers;
using MicroServices.OrderService.Application.Commands;
using MicroServices.OrderService.Application.EventHandlers;
using MicroServices.OrderService.Application.Queries;
using MicroServices.OrderService.Domain.Entities;
using MicroServices.OrderService.Domain.Events;
using MicroServices.OrderService.Infrastructure.Data;
using MicroServices.OrderService.Infrastructure.Repositories;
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
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IEventStore, EventStore>();
builder.Services.AddScoped<IOutboxRepository, OutboxRepository>();
builder.Services.AddScoped<IInboxRepository, InboxRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<OrderEventHandler>();

builder.Services.AddScoped<ICommandHandler<CreateOrderCommand, Guid>, CreateOrderCommandHandler>();
builder.Services.AddScoped<ICommandHandler<ConfirmOrderCommand, bool>, ConfirmOrderCommandHandler>();
builder.Services.AddScoped<ICommandHandler<ShipOrderCommand, bool>, ShipOrderCommandHandler>();
builder.Services.AddScoped<ICommandHandler<DeliverOrderCommand, bool>, DeliverOrderCommandHandler>();
builder.Services.AddScoped<ICommandHandler<CancelOrderCommand, bool>, CancelOrderCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetAllOrdersQuery, List<OrderReadModel>>, GetAllOrdersQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetOrderByIdQuery, OrderReadModel?>, GetOrderByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetOrdersByCustomerQuery, List<OrderReadModel>>, GetOrdersByCustomerQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetOrderItemsQuery, List<OrderItemReadModel>>, GetOrderItemsQueryHandler>();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

var rabbitMqConnectionString = builder.Configuration.GetConnectionString("RabbitMQ");
builder.Services.AddSingleton<IMessageBus>(new RabbitMqMessageBus(rabbitMqConnectionString!, "order_exchange"));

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
    var dbContext = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.Run();
