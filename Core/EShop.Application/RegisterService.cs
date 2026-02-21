using EShop.Application.Behavior.Common.Query.Category.GetAll;
using EShop.Application.Behavior.Common.Query.Customer.GetAll;
using EShop.Application.Behavior.Common.Query.Order.GetAll;
using EShop.Application.Behavior.Common.Query.Product.GetAll;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace EShop.Application;

public static class RegisterService
{
    public static void AddApplicationRegister(this IServiceCollection services)
    {
        services.AddMediatR(typeof(GetAllCustomerHandler).Assembly);
        services.AddMediatR(typeof(GetAllCategoryHandler).Assembly);
        services.AddMediatR(typeof(GetAllOrderHandler).Assembly);
    }
}
