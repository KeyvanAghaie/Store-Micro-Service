using System.Text.Json;
using MicroServices.OrderService.Domain.Entities;
using MicroServices.OrderService.Domain.Events;
using MicroServices.OrderService.Infrastructure.Data;
using MicroServices.SharedKernel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MicroServices.OrderService.Application.EventHandlers;

public class OrderEventHandler
{
    private readonly OrderDbContext _dbContext;
    private readonly IInboxRepository _inboxRepository;

    public OrderEventHandler(OrderDbContext dbContext, IInboxRepository inboxRepository)
    {
        _dbContext = dbContext;
        _inboxRepository = inboxRepository;
    }

    public async Task HandleOrderCreatedAsync(OrderCreatedEvent @event, CancellationToken cancellationToken = default)
    {
        var messageId = @event.EventId.ToString();

        if (await _inboxRepository.ExistsAsync(messageId, cancellationToken))
            return;

        var inboxMessage = new InboxMessage
        {
            Id = Guid.NewGuid(),
            MessageId = messageId,
            EventType = @event.EventType,
            EventData = JsonSerializer.Serialize(@event),
            ReceivedAt = DateTime.UtcNow,
            Status = "Processing"
        };
        await _inboxRepository.AddAsync(inboxMessage, cancellationToken);

        var readModel = new OrderReadModel
        {
            Id = @event.OrderId,
            CustomerId = @event.CustomerId,
            TotalAmount = @event.TotalAmount,
            Status = "Pending",
            OrderDate = DateTime.UtcNow,
            ShippingAddress = @event.ShippingAddress,
            LastUpdated = DateTime.UtcNow
        };

        _dbContext.OrderReadModels.Add(readModel);

        foreach (var item in @event.Items)
        {
            var itemReadModel = new OrderItemReadModel
            {
                Id = Guid.NewGuid(),
                OrderId = @event.OrderId,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            };
            _dbContext.OrderItemReadModels.Add(itemReadModel);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        inboxMessage.Status = "Processed";
        inboxMessage.ProcessedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task HandleOrderConfirmedAsync(OrderConfirmedEvent @event, CancellationToken cancellationToken = default)
    {
        var messageId = @event.EventId.ToString();

        if (await _inboxRepository.ExistsAsync(messageId, cancellationToken))
            return;

        var inboxMessage = new InboxMessage
        {
            Id = Guid.NewGuid(),
            MessageId = messageId,
            EventType = @event.EventType,
            EventData = JsonSerializer.Serialize(@event),
            ReceivedAt = DateTime.UtcNow,
            Status = "Processing"
        };
        await _inboxRepository.AddAsync(inboxMessage, cancellationToken);

        var readModel = await _dbContext.OrderReadModels
            .FirstOrDefaultAsync(o => o.Id == @event.OrderId, cancellationToken);

        if (readModel != null)
        {
            readModel.Status = "Confirmed";
            readModel.LastUpdated = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        inboxMessage.Status = "Processed";
        inboxMessage.ProcessedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task HandleOrderShippedAsync(OrderShippedEvent @event, CancellationToken cancellationToken = default)
    {
        var messageId = @event.EventId.ToString();

        if (await _inboxRepository.ExistsAsync(messageId, cancellationToken))
            return;

        var inboxMessage = new InboxMessage
        {
            Id = Guid.NewGuid(),
            MessageId = messageId,
            EventType = @event.EventType,
            EventData = JsonSerializer.Serialize(@event),
            ReceivedAt = DateTime.UtcNow,
            Status = "Processing"
        };
        await _inboxRepository.AddAsync(inboxMessage, cancellationToken);

        var readModel = await _dbContext.OrderReadModels
            .FirstOrDefaultAsync(o => o.Id == @event.OrderId, cancellationToken);

        if (readModel != null)
        {
            readModel.Status = "Shipped";
            readModel.LastUpdated = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        inboxMessage.Status = "Processed";
        inboxMessage.ProcessedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task HandleOrderDeliveredAsync(OrderDeliveredEvent @event, CancellationToken cancellationToken = default)
    {
        var messageId = @event.EventId.ToString();

        if (await _inboxRepository.ExistsAsync(messageId, cancellationToken))
            return;

        var inboxMessage = new InboxMessage
        {
            Id = Guid.NewGuid(),
            MessageId = messageId,
            EventType = @event.EventType,
            EventData = JsonSerializer.Serialize(@event),
            ReceivedAt = DateTime.UtcNow,
            Status = "Processing"
        };
        await _inboxRepository.AddAsync(inboxMessage, cancellationToken);

        var readModel = await _dbContext.OrderReadModels
            .FirstOrDefaultAsync(o => o.Id == @event.OrderId, cancellationToken);

        if (readModel != null)
        {
            readModel.Status = "Delivered";
            readModel.LastUpdated = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        inboxMessage.Status = "Processed";
        inboxMessage.ProcessedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task HandleOrderCancelledAsync(OrderCancelledEvent @event, CancellationToken cancellationToken = default)
    {
        var messageId = @event.EventId.ToString();

        if (await _inboxRepository.ExistsAsync(messageId, cancellationToken))
            return;

        var inboxMessage = new InboxMessage
        {
            Id = Guid.NewGuid(),
            MessageId = messageId,
            EventType = @event.EventType,
            EventData = JsonSerializer.Serialize(@event),
            ReceivedAt = DateTime.UtcNow,
            Status = "Processing"
        };
        await _inboxRepository.AddAsync(inboxMessage, cancellationToken);

        var readModel = await _dbContext.OrderReadModels
            .FirstOrDefaultAsync(o => o.Id == @event.OrderId, cancellationToken);

        if (readModel != null)
        {
            readModel.Status = "Cancelled";
            readModel.LastUpdated = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        inboxMessage.Status = "Processed";
        inboxMessage.ProcessedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
