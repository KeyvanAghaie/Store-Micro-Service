using System.Text.Json;
using MediatR;
using MicroServices.ProductService.Domain.Entities;
using MicroServices.ProductService.Domain.Events;
using MicroServices.ProductService.Infrastructure.Data;
using MicroServices.ProductService.Infrastructure.Repositories;
using MicroServices.SharedKernel.CQRS;
using MicroServices.SharedKernel.Infrastructure.Data;
using MicroServices.SharedKernel.Infrastructure.Messaging;

namespace MicroServices.ProductService.Application.Commands;

public class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, Guid>
{
    private readonly IProductRepository _repository;
    private readonly ProductDbContext _dbContext;
    private readonly IOutboxRepository _outboxRepository;

    public CreateProductCommandHandler(
        IProductRepository repository,
        ProductDbContext dbContext,
        IOutboxRepository outboxRepository)
    {
        _repository = repository;
        _dbContext = dbContext;
        _outboxRepository = outboxRepository;
    }

    public async Task<Guid> Handle(CreateProductCommand command, CancellationToken cancellationToken = default)
    {
        var product = Product.Create(
            command.Name,
            command.Description,
            command.Price,
            command.Stock,
            command.Category);

        await _repository.AddAsync(product, cancellationToken);

        foreach (var domainEvent in product.DomainEvents)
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

        product.ClearDomainEvents();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}

public class UpdateProductCommandHandler : ICommandHandler<UpdateProductCommand, bool>
{
    private readonly IProductRepository _repository;
    private readonly ProductDbContext _dbContext;
    private readonly IOutboxRepository _outboxRepository;

    public UpdateProductCommandHandler(
        IProductRepository repository,
        ProductDbContext dbContext,
        IOutboxRepository outboxRepository)
    {
        _repository = repository;
        _dbContext = dbContext;
        _outboxRepository = outboxRepository;
    }

    public async Task<bool> Handle(UpdateProductCommand command, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(command.ProductId, cancellationToken);
        if (product == null) return false;

        product.Update(command.Name, command.Description, command.Price, command.Category);

        foreach (var domainEvent in product.DomainEvents)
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

        product.ClearDomainEvents();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}

public class UpdateProductStockCommandHandler : ICommandHandler<UpdateProductStockCommand, bool>
{
    private readonly IProductRepository _repository;
    private readonly ProductDbContext _dbContext;
    private readonly IOutboxRepository _outboxRepository;

    public UpdateProductStockCommandHandler(
        IProductRepository repository,
        ProductDbContext dbContext,
        IOutboxRepository outboxRepository)
    {
        _repository = repository;
        _dbContext = dbContext;
        _outboxRepository = outboxRepository;
    }

    public async Task<bool> Handle(UpdateProductStockCommand command, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(command.ProductId, cancellationToken);
        if (product == null) return false;

        product.UpdateStock(command.Quantity);

        foreach (var domainEvent in product.DomainEvents)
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

        product.ClearDomainEvents();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}

public class DeactivateProductCommandHandler : ICommandHandler<DeactivateProductCommand, bool>
{
    private readonly IProductRepository _repository;
    private readonly ProductDbContext _dbContext;
    private readonly IOutboxRepository _outboxRepository;

    public DeactivateProductCommandHandler(
        IProductRepository repository,
        ProductDbContext dbContext,
        IOutboxRepository outboxRepository)
    {
        _repository = repository;
        _dbContext = dbContext;
        _outboxRepository = outboxRepository;
    }

    public async Task<bool> Handle(DeactivateProductCommand command, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(command.ProductId, cancellationToken);
        if (product == null) return false;

        product.Deactivate();

        foreach (var domainEvent in product.DomainEvents)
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

        product.ClearDomainEvents();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}
