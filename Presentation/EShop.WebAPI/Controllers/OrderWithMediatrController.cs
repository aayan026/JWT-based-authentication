using EShop.Application.Behavior.Common.Query.Order.GetAll;
using EShop.Application.Behavior.Common.Query.Product.GetAll;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EShop.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderWithMediatrController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrderWithMediatrController(IMediator mediator)
    {
        _mediator = mediator;
    }



    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 0,
        [FromQuery] int pageSize = 10)
    {
        var response = await _mediator.Send(new GetAllOrderRequest
        {
            Page = page,
            PageSize = pageSize
        });

        return Ok(response);
    }
}
