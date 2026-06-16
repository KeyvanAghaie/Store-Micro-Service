using MicroServices.ProductService.Domain.Entities;
using MicroServices.SharedKernel.CQRS;

namespace MicroServices.ProductService.Application.Queries;

public record GetAllProductsQuery : IQuery<List<ProductReadModel>>;

public record GetProductByIdQuery : IQuery<ProductReadModel?>
{
    public Guid ProductId { get; init; }
}

public record GetProductsByCategoryQuery : IQuery<List<ProductReadModel>>
{
    public string Category { get; init; } = string.Empty;
}
