using MediatR;
using MicroServices.OrderService.Domain.Entities;
using MicroServices.OrderService.Infrastructure.Data;
using MicroServices.SharedKernel.CQRS;
using Microsoft.EntityFrameworkCore;

namespace MicroServices.OrderService.Application.Queries;

public class GetAllOrdersQueryHandler : IQueryHandler<GetAllOrdersQuery, List<OrderReadModel>>
{
    private readonly OrderDbContext _dbContext;

    public GetAllOrdersQueryHandler(OrderDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<OrderReadModel>> Handle(GetAllOrdersQuery query, CancellationToken cancellationToken = default)
    {
        return await _dbContext.OrderReadModels
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);
    }
}

public class GetOrderByIdQueryHandler : IQueryHandler<GetOrderByIdQuery, OrderReadModel?>
{
    private readonly OrderDbContext _dbContext;

    public GetOrderByIdQueryHandler(OrderDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<OrderReadModel?> Handle(GetOrderByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await _dbContext.OrderReadModels
            .FirstOrDefaultAsync(o => o.Id == query.OrderId, cancellationToken);
    }
}

public class GetOrdersByCustomerQueryHandler : IQueryHandler<GetOrdersByCustomerQuery, List<OrderReadModel>>
{
    private readonly OrderDbContext _dbContext;

    public GetOrdersByCustomerQueryHandler(OrderDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<OrderReadModel>> Handle(GetOrdersByCustomerQuery query, CancellationToken cancellationToken = default)
    {
        return await _dbContext.OrderReadModels
            .Where(o => o.CustomerId == query.CustomerId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);
    }
}

public class GetOrderItemsQueryHandler : IQueryHandler<GetOrderItemsQuery, List<OrderItemReadModel>>
{
    private readonly OrderDbContext _dbContext;

    public GetOrderItemsQueryHandler(OrderDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<OrderItemReadModel>> Handle(GetOrderItemsQuery query, CancellationToken cancellationToken = default)
    {
        return await _dbContext.OrderItemReadModels
            .Where(i => i.OrderId == query.OrderId)
            .ToListAsync(cancellationToken);
    }
}
