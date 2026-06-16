using MicroServices.SharedKernel.CQRS;

namespace MicroServices.ProductService.Application.Commands;

public record CreateProductCommand : ICommand<Guid>
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int Stock { get; init; }
    public string Category { get; init; } = string.Empty;
}

public record UpdateProductCommand : ICommand<bool>
{
    public Guid ProductId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Category { get; init; } = string.Empty;
}

public record UpdateProductStockCommand : ICommand<bool>
{
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
}

public record DeactivateProductCommand : ICommand<bool>
{
    public Guid ProductId { get; init; }
}
