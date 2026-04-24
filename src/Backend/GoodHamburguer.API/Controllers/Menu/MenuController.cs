using GoodHamburguer.Application.Common.Results;
using GoodHamburguer.Application.UseCases.Menu.Queries.Get;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GoodHamburguer.API.Controllers.Menu;

[ApiController]
[Route("[controller]")]
public class MenuController(ISender mediator) : ControllerBase
{
    private readonly ISender _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _mediator.Send(new GetMenuQuery());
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
