using EShop.Application.Behavior.Common.Query.Customer.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EShop.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomerWithMediatrController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomerWithMediatrController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 0,
        [FromQuery] int pageSize = 10)
    {
        var response = await _mediator.Send(new GetAllCustomerRequest
        {
            Page = page,
            PageSize = pageSize
        });

        return Ok(response);
    }
}
