using GoodHamburguer.Application.Common.Results;
using GoodHamburguer.Application.UseCases.Orders.Commands.Create;
using GoodHamburguer.Application.UseCases.Orders.Commands.Delete;
using GoodHamburguer.Application.UseCases.Orders.Commands.Update;
using GoodHamburguer.Application.UseCases.Orders.Queries.Get;
using GoodHamburguer.Application.UseCases.Orders.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GoodHamburguer.API.Controllers.Order;

[ApiController]
[Route("[controller]")]
public class OrderController(ISender mediator) : ControllerBase
{
    private readonly ISender _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderCommand createOrderCommand)
    {
        var result = await _mediator.Send(createOrderCommand);
        
        return ToActionResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _mediator.Send(new GetOrdersQuery());
        return ToActionResult(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(id));
        return ToActionResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateOrderCommand updateOrderCommand)
    {
        var result = await _mediator.Send(updateOrderCommand);
        return ToActionResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteOrderCommand(id));
        return ToActionResult(result);
    }

    private IActionResult ToActionResult(Result result)
    {
        if (result.IsSuccess)
            return Ok(result);

        var statusCode = int.TryParse(result.Error.Code, out var code) ? code : StatusCodes.Status400BadRequest;
        return StatusCode(statusCode, result);
    }
}
