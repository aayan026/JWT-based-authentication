using EShop.Application.DTOS.Product;
using EShop.Application.Mappers.DTOS.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Behavior.Common.Query.Category.GetAll;

public class GetAllCategoryResponse
{
    public IEnumerable<CategoryDto> Categories { get; set; }
}
