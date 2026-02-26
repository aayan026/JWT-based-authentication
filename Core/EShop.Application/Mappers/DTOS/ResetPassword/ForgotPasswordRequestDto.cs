using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Mappers.DTOS.ResetPassword
{
    public class ForgotPasswordRequestDto
    {
        public string Email { get; set; }

    }
}
