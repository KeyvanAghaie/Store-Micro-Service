using System.Text.Json;
using MediatR;
using MicroServices.OrderService.Domain.Entities;
using MicroServices.OrderService.Domain.Events;
using MicroServices.OrderService.Infrastructure.Data;
using MicroServices.OrderService.Infrastructure.Repositories;
using MicroServices.SharedKernel.CQRS;
using MicroServices.SharedKernel.Infrastructure.Data;
using MicroServices.SharedKernel.Infrastructure.Messaging;

namespace MicroServices.OrderService.Application.Commands;

public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _repository;
    private readonly OrderDbContext _dbContext;
    private readonly IOutboxRepository _outboxRepository;

    public CreateOrderCommandHandler(
        IOrderRepository repository,
        OrderDbContext dbContext,
        IOutboxRepository outboxRepository)
    {
        _repository = repository;
        _dbContext = dbContext;
        _outboxRepository = outboxRepository;
    }

    public async Task<Guid> Handle(CreateOrderCommand command, CancellationToken cancellationToken = default)
    {
        var items = command.Items.Select(i => new OrderItem
        {
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice
        }).ToList();

        var order = Order.Create(command.CustomerId, items, command.ShippingAddress);

        await _repository.AddAsync(order, cancellationToken);

        foreach (var domainEvent in order.DomainEvents)
        {
            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = domainEvent.EventType,
                EventData = JsonSerializer.Serialize(domainEvent),
                CreatedAt = DateTime.UtcNow,
                Status = "Pending"
            };
            await _outboxRepository.AddAsync(outboxMessage, cancellationToken);
        }

        order.ClearDomainEvents();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return order.Id;
    }
}

public class ConfirmOrderCommandHandler : ICommandHandler<ConfirmOrderCommand, bool>
{
    private readonly IOrderRepository _repository;
    private readonly OrderDbContext _dbContext;
    private readonly IOutboxRepository _outboxRepository;

    public ConfirmOrderCommandHandler(
        IOrderRepository repository,
        OrderDbContext dbContext,
        IOutboxRepository outboxRepository)
    {
        _repository = repository;
        _dbContext = dbContext;
        _outboxRepository = outboxRepository;
    }

    public async Task<bool> Handle(ConfirmOrderCommand command, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(command.OrderId, cancellationToken);
        if (order == null) return false;

        order.Confirm();

        foreach (var domainEvent in order.DomainEvents)
        {
            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = domainEvent.EventType,
                EventData = JsonSerializer.Serialize(domainEvent),
                CreatedAt = DateTime.UtcNow,
                Status = "Pending"
            };
            await _outboxRepository.AddAsync(outboxMessage, cancellationToken);
        }

        order.ClearDomainEvents();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}

public class ShipOrderCommandHandler : ICommandHandler<ShipOrderCommand, bool>
{
    private readonly IOrderRepository _repository;
    private readonly OrderDbContext _dbContext;
    private readonly IOutboxRepository _outboxRepository;

    public ShipOrderCommandHandler(
        IOrderRepository repository,
        OrderDbContext dbContext,
        IOutboxRepository outboxRepository)
    {
        _repository = repository;
        _dbContext = dbContext;
        _outboxRepository = outboxRepository;
    }

    public async Task<bool> Handle(ShipOrderCommand command, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(command.OrderId, cancellationToken);
        if (order == null) return false;

        order.Ship(command.TrackingNumber);

        foreach (var domainEvent in order.DomainEvents)
        {
            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = domainEvent.EventType,
                EventData = JsonSerializer.Serialize(domainEvent),
                CreatedAt = DateTime.UtcNow,
                Status = "Pending"
            };
            await _outboxRepository.AddAsync(outboxMessage, cancellationToken);
        }

        order.ClearDomainEvents();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}

public class DeliverOrderCommandHandler : ICommandHandler<DeliverOrderCommand, bool>
{
    private readonly IOrderRepository _repository;
    private readonly OrderDbContext _dbContext;
    private readonly IOutboxRepository _outboxRepository;

    public DeliverOrderCommandHandler(
        IOrderRepository repository,
        OrderDbContext dbContext,
        IOutboxRepository outboxRepository)
    {
        _repository = repository;
        _dbContext = dbContext;
        _outboxRepository = outboxRepository;
    }

    public async Task<bool> Handle(DeliverOrderCommand command, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(command.OrderId, cancellationToken);
        if (order == null) return false;

        order.Deliver();

        foreach (var domainEvent in order.DomainEvents)
        {
            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = domainEvent.EventType,
                EventData = JsonSerializer.Serialize(domainEvent),
                CreatedAt = DateTime.UtcNow,
                Status = "Pending"
            };
            await _outboxRepository.AddAsync(outboxMessage, cancellationToken);
        }

        order.ClearDomainEvents();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}

public class CancelOrderCommandHandler : ICommandHandler<CancelOrderCommand, bool>
{
    private readonly IOrderRepository _repository;
    private readonly OrderDbContext _dbContext;
    private readonly IOutboxRepository _outboxRepository;

    public CancelOrderCommandHandler(
        IOrderRepository repository,
        OrderDbContext dbContext,
        IOutboxRepository outboxRepository)
    {
        _repository = repository;
        _dbContext = dbContext;
        _outboxRepository = outboxRepository;
    }

    public async Task<bool> Handle(CancelOrderCommand command, CancellationToken cancellationToken = default)
    {
        var order = await _repository.GetByIdAsync(command.OrderId, cancellationToken);
        if (order == null) return false;

        order.Cancel();

        foreach (var domainEvent in order.DomainEvents)
        {
            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = domainEvent.EventType,
                EventData = JsonSerializer.Serialize(domainEvent),
                CreatedAt = DateTime.UtcNow,
                Status = "Pending"
            };
            await _outboxRepository.AddAsync(outboxMessage, cancellationToken);
        }

        order.ClearDomainEvents();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}
