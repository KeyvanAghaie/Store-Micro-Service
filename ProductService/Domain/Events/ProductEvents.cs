using MicroServices.SharedKernel.Domain.Events;

namespace MicroServices.ProductService.Domain.Events;

public class ProductCreatedEvent : BaseEvent
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Category { get; set; } = string.Empty;
}

public class ProductUpdatedEvent : BaseEvent
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
}

public class ProductStockUpdatedEvent : BaseEvent
{
    public Guid ProductId { get; set; }
    public int NewStock { get; set; }
}

public class ProductDeactivatedEvent : BaseEvent
{
    public Guid ProductId { get; set; }
}
