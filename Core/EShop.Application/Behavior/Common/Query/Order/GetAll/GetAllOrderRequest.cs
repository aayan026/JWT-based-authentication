using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Behavior.Common.Query.Order.GetAll;

public class GetAllOrderRequest :IRequest<GetAllOrderResponse>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
}
