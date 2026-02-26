using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Services.Abstracts;

public interface IEmailService
{
    Task SendResetPasswordEmail(string resetPasswordEmailLink, string ToEmail);
}

