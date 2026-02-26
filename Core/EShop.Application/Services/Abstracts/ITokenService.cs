using EShop.Domain.Entities.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Services.Abstracts
{
    public interface ITokenService
    {
        string CreateToken(AppUser appUser);
    }
}
