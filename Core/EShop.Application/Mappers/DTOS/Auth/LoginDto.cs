using EShop.Application.Validations.FluentValidation.Abstract;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Mappers.DTOS.Auth
{
    public class LoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }

    }
}
