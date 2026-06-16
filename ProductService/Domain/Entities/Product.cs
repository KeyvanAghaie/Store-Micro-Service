using MicroServices.SharedKernel.Domain.Entities;
using MicroServices.SharedKernel.Domain.Events;
using MicroServices.ProductService.Domain.Events;

namespace MicroServices.ProductService.Domain.Entities;

public class Product : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public string Category { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    internal Product() { }

    public static Product Create(string name, string description, decimal price, int stock, string category)
    {
        var product = new Product();
        var @event = new ProductCreatedEvent
        {
            ProductId = Guid.NewGuid(),
            Name = name,
            Description = description,
            Price = price,
            Stock = stock,
            Category = category
        };
        product.Apply(@event);
        return product;
    }

    public void Update(string name, string description, decimal price, string category)
    {
        var @event = new ProductUpdatedEvent
        {
            ProductId = Id,
            Name = name,
            Description = description,
            Price = price,
            Category = category
        };
        Apply(@event);
    }

    public void UpdateStock(int quantity)
    {
        if (Stock + quantity < 0)
            throw new InvalidOperationException("Insufficient stock");

        var @event = new ProductStockUpdatedEvent
        {
            ProductId = Id,
            NewStock = Stock + quantity
        };
        Apply(@event);
    }

    public void Deactivate()
    {
        var @event = new ProductDeactivatedEvent
        {
            ProductId = Id
        };
        Apply(@event);
    }

    protected override void When(BaseEvent @event)
    {
        switch (@event)
        {
            case ProductCreatedEvent e:
                Id = e.ProductId;
                Name = e.Name;
                Description = e.Description;
                Price = e.Price;
                Stock = e.Stock;
                Category = e.Category;
                IsActive = true;
                break;
            case ProductUpdatedEvent e:
                Name = e.Name;
                Description = e.Description;
                Price = e.Price;
                Category = e.Category;
                break;
            case ProductStockUpdatedEvent e:
                Stock = e.NewStock;
                break;
            case ProductDeactivatedEvent:
                IsActive = false;
                break;
        }
    }
}
