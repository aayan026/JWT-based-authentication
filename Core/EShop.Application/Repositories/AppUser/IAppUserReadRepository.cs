using EShop.Domain.Entities.Concretes;
using EShop.Application.Repositories.Common;
using EShop.Application.Mappers.DTOS.Customer;

namespace EShop.Application.Repositories;

public interface IAppUserReadRepository : IReadGenericRepository<AppUser>
{
    Task<List<AppUser>> GetCustomerWithOrders();

    Task<AppUser> GetUserByEmail(string email);
    Task<AppUser> GetUserByUsername(string username);
    Task<AppUser> GetUserByUsernameAndPassword(string username, string password);
    Task<bool> CheckUserByUsernameAndPassword(string username, string password);
}
