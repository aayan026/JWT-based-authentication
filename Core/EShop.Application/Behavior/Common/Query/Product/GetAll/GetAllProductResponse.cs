using EShop.Application.DTOS.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Behavior.Common.Query.Product.GetAll
{
    public class GetAllProductResponse
    {
        public IEnumerable<ProductDto> Products { get; set; }
    }
}
