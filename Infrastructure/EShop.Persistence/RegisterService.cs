using EShop.Application.Repositories;
using EShop.Persistence.Datas;
using EShop.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using EShop.Application.Mappers;
using EShop.Persistence.Services.Concretes;
using EShop.Application.Services.Abstracts;
namespace EShop.Persistence;

public static class RegisterService
{
    public static void AddPersistenceRegister(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(opt =>
        {
            opt.UseLazyLoadingProxies()
               .UseSqlServer(
                    configuration.GetConnectionString("SqlServer")
                );
        });

        AddRepositoriesExtention(services);
        AddServiceExtention(services);
    }

    private static void AddRepositoriesExtention(IServiceCollection services)
    {
        //services.AddScoped<IProductRepository, ProductRepository>();
        //services.AddScoped<ICategoryRepository, CategoryRepository>();


        // Read
        services.AddScoped<IOrderReadRepository, OrderReadRepository>();
        services.AddScoped<ICategoryReadRepository, CategoryReadRepository>();
        services.AddScoped<IAppUserReadRepository, AppUserReadRepository>();
        services.AddScoped<IProductReadRepository, ProductReadRepository>();

        // Write
        services.AddScoped<IOrderWriteRepository, OrderWriteRepository>();
        services.AddScoped<ICategoryWriteRepository, CategoryWriteRepository>();
        services.AddScoped<IAppUserWriteRepository, AppUserWriteRepository>();
        services.AddScoped<IProductWriteRepository, ProductWriteRepository>();


        services.AddAutoMapper(typeof(MappingProfile));


    }

    private static void AddServiceExtention(IServiceCollection services)
    {
        // 
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IAppUserService, CustomerService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IAuthService, AuthService>();
    }
}
