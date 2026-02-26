using EShop.Application.Mappers.DTOS.Auth;
using EShop.Application.Mappers.DTOS.PasswordResetDtos;
using EShop.Application.Mappers.DTOS.ResetPassword;

namespace EShop.Application.Services.Abstracts;

public interface IAuthService
{
    Task<Response<bool>> Login(LoginDto loginDto);
    Task<Response<bool>> Register(RegisterDto registerDto);

    Task<Response<bool>> ForgotPassword(ForgotPasswordRequestDto forgotPasswordDto);

    Task<Response<bool>> ResetPassword(ResetPasswordRequestDto resetPasswordDto);

}
