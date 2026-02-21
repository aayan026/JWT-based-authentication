using EShop.Application.Behavior.Common.Query.Category.GetAll;
using EShop.Application.Services.Abstracts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Behavior.Common.Query.Customer.GetAll;

public class GetAllCustomerHandler : IRequestHandler<GetAllCustomerRequest, GetAllCustomerResponse>
{
    private readonly ICustomerService _customerService;

    public GetAllCustomerHandler(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<GetAllCustomerResponse> Handle(GetAllCustomerRequest request, CancellationToken cancellationToken)
    {
        var customer = await _customerService.GetAllAsync(new DTOS.PaginationDTO
        {
            Page = request.Page,
            PageSize = request.PageSize
        });
        return new GetAllCustomerResponse
        {
            Customers = customer
        };
    }
}
