using System.Text.Json;
using MicroServices.ProductService.Domain.Entities;
using MicroServices.ProductService.Domain.Events;
using MicroServices.ProductService.Infrastructure.Data;
using MicroServices.SharedKernel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MicroServices.ProductService.Application.EventHandlers;

public class ProductEventHandler
{
    private readonly ProductDbContext _dbContext;
    private readonly IInboxRepository _inboxRepository;

    public ProductEventHandler(ProductDbContext dbContext, IInboxRepository inboxRepository)
    {
        _dbContext = dbContext;
        _inboxRepository = inboxRepository;
    }

    public async Task HandleProductCreatedAsync(ProductCreatedEvent @event, CancellationToken cancellationToken = default)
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

        var readModel = new ProductReadModel
        {
            Id = @event.ProductId,
            Name = @event.Name,
            Description = @event.Description,
            Price = @event.Price,
            Stock = @event.Stock,
            Category = @event.Category,
            IsActive = true,
            LastUpdated = DateTime.UtcNow
        };

        _dbContext.ProductReadModels.Add(readModel);
        await _dbContext.SaveChangesAsync(cancellationToken);

        inboxMessage.Status = "Processed";
        inboxMessage.ProcessedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task HandleProductUpdatedAsync(ProductUpdatedEvent @event, CancellationToken cancellationToken = default)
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

        var readModel = await _dbContext.ProductReadModels
            .FirstOrDefaultAsync(p => p.Id == @event.ProductId, cancellationToken);

        if (readModel != null)
        {
            readModel.Name = @event.Name;
            readModel.Description = @event.Description;
            readModel.Price = @event.Price;
            readModel.Category = @event.Category;
            readModel.LastUpdated = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        inboxMessage.Status = "Processed";
        inboxMessage.ProcessedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task HandleProductStockUpdatedAsync(ProductStockUpdatedEvent @event, CancellationToken cancellationToken = default)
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

        var readModel = await _dbContext.ProductReadModels
            .FirstOrDefaultAsync(p => p.Id == @event.ProductId, cancellationToken);

        if (readModel != null)
        {
            readModel.Stock = @event.NewStock;
            readModel.LastUpdated = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        inboxMessage.Status = "Processed";
        inboxMessage.ProcessedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task HandleProductDeactivatedAsync(ProductDeactivatedEvent @event, CancellationToken cancellationToken = default)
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

        var readModel = await _dbContext.ProductReadModels
            .FirstOrDefaultAsync(p => p.Id == @event.ProductId, cancellationToken);

        if (readModel != null)
        {
            readModel.IsActive = false;
            readModel.LastUpdated = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        inboxMessage.Status = "Processed";
        inboxMessage.ProcessedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
