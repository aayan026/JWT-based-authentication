using EShop.Application.Behavior.Common.Query.Category.GetAll;
using EShop.Application.Behavior.Common.Query.Product.GetAll;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EShop.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryMediatrController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryMediatrController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 0,
            [FromQuery] int pageSize = 10)
        {
            var response = await _mediator.Send(new GetAllCategoryRequest
            {
                Page = page,
                PageSize = pageSize
            });

            return Ok(response);
        }
    }

}
