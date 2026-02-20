using EShop.Application.Mappers.DTOS.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Behavior.Common.Query.Order.GetAll;

public class GetAllOrderResponse
{
    public IEnumerable<OrderDto> Orders { get; set; }
}
