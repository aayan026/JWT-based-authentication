
using EShop.Application.Services.Abstracts;
using MediatR;

namespace EShop.Application.Behavior.Common.Query.Category.GetAll;

public class GetAllCategoryHandler : IRequestHandler<GetAllCategoryRequest, GetAllCategoryResponse>
{
    private readonly ICategoryService _categoryService;

    public GetAllCategoryHandler(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<GetAllCategoryResponse> Handle(GetAllCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetAllAsync(new DTOS.PaginationDTO
        {
            Page = request.Page,
            PageSize=request.PageSize
        });

        return new GetAllCategoryResponse
        {
            Categories = category
        };
    }
}
