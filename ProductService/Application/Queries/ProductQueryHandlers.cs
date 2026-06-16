using MediatR;
using MicroServices.ProductService.Domain.Entities;
using MicroServices.ProductService.Infrastructure.Data;
using MicroServices.SharedKernel.CQRS;
using Microsoft.EntityFrameworkCore;

namespace MicroServices.ProductService.Application.Queries;

public class GetAllProductsQueryHandler : IQueryHandler<GetAllProductsQuery, List<ProductReadModel>>
{
    private readonly ProductDbContext _dbContext;

    public GetAllProductsQueryHandler(ProductDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<ProductReadModel>> Handle(GetAllProductsQuery query, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProductReadModels
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }
}

public class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, ProductReadModel?>
{
    private readonly ProductDbContext _dbContext;

    public GetProductByIdQueryHandler(ProductDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ProductReadModel?> Handle(GetProductByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProductReadModels
            .FirstOrDefaultAsync(p => p.Id == query.ProductId, cancellationToken);
    }
}

public class GetProductsByCategoryQueryHandler : IQueryHandler<GetProductsByCategoryQuery, List<ProductReadModel>>
{
    private readonly ProductDbContext _dbContext;

    public GetProductsByCategoryQueryHandler(ProductDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<ProductReadModel>> Handle(GetProductsByCategoryQuery query, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProductReadModels
            .Where(p => p.Category == query.Category && p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }
}
