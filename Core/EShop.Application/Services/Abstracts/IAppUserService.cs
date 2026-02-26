using EShop.Application.DTOS;
using EShop.Application.DTOS.Product;
using EShop.Application.Mappers.DTOS.Category;
using EShop.Application.Mappers.DTOS.Customer;
using EShop.Domain.Entities.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Services.Abstracts
{
    public interface IAppUserService
    {
        Task<IEnumerable<AppUserDto>> GetAllAsync(PaginationDTO model);
        Task<AppUserDto> GetByIdAsync(int id);
        Task<List<AppUserDto>> GetCustomerWithOrders();

        Task<Response<bool>> AddAsync(CreateAppUserDto model);
        Task<Response<bool>> DeleteAsync(int id);
        Task<Response<bool>> UpdateAsync(int id, CreateAppUserDto model);
    }
}
