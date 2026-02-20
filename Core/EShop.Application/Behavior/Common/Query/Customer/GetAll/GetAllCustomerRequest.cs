using EShop.Application.Mappers.DTOS.Customer;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Behavior.Common.Query.Customer.GetAll;

public class GetAllCustomerRequest : IRequest<GetAllCustomerResponse>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
}
