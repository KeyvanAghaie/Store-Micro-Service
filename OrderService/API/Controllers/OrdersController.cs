using MediatR;
using MicroServices.OrderService.Application.Commands;
using MicroServices.OrderService.Application.Queries;
using Microsoft.AspNetCore.Mvc;

namespace MicroServices.OrderService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var orders = await _mediator.Send(new GetAllOrdersQuery(), cancellationToken);
        return Ok(orders);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var order = await _mediator.Send(new GetOrderByIdQuery { OrderId = id }, cancellationToken);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpGet("customer/{customerId:guid}")]
    public async Task<IActionResult> GetByCustomer(Guid customerId, CancellationToken cancellationToken)
    {
        var orders = await _mediator.Send(new GetOrdersByCustomerQuery { CustomerId = customerId }, cancellationToken);
        return Ok(orders);
    }

    [HttpGet("{id:guid}/items")]
    public async Task<IActionResult> GetItems(Guid id, CancellationToken cancellationToken)
    {
        var items = await _mediator.Send(new GetOrderItemsQuery { OrderId = id }, cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var orderId = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = orderId }, new { id = orderId });
    }

    [HttpPut("{id:guid}/confirm")]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ConfirmOrderCommand { OrderId = id }, cancellationToken);
        if (!result) return NotFound();
        return NoContent();
    }

    [HttpPut("{id:guid}/ship")]
    public async Task<IActionResult> Ship(Guid id, [FromBody] ShipOrderCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command with { OrderId = id }, cancellationToken);
        if (!result) return NotFound();
        return NoContent();
    }

    [HttpPut("{id:guid}/deliver")]
    public async Task<IActionResult> Deliver(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeliverOrderCommand { OrderId = id }, cancellationToken);
        if (!result) return NotFound();
        return NoContent();
    }

    [HttpPut("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CancelOrderCommand { OrderId = id }, cancellationToken);
        if (!result) return NotFound();
        return NoContent();
    }
}
