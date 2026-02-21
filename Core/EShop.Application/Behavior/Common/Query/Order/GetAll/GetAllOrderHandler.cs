using EShop.Application.Services.Abstracts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Behavior.Common.Query.Order.GetAll;

public class GetAllOrderHandler : IRequestHandler<GetAllOrderRequest, GetAllOrderResponse>
{
    private readonly IOrderService _orderService;

    public GetAllOrderHandler(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<GetAllOrderResponse> Handle(GetAllOrderRequest request, CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetAllAsync(new DTOS.PaginationDTO
        {
            Page = request.Page,
            PageSize = request.PageSize
        });
        return new GetAllOrderResponse
        {
            Orders = orders
        };
    }
}