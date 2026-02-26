using Castle.Core.Smtp;
using EShop.Application;
using EShop.Application.Mappers.DTOS.Auth;
using EShop.Application.Mappers.DTOS.PasswordResetDtos;
using EShop.Application.Mappers.DTOS.ResetPassword;
using EShop.Application.Repositories;
using EShop.Application.Services.Abstracts;
using EShop.Application.Validations.FluentValidation.Concrete;
using EShop.Domain.Entities.Concretes;
using EShop.Persistence.Repositories;

namespace EShop.Persistence.Services.Concretes;

public class AuthService : IAuthService
{
    private readonly ITokenService _tokenService;
    private readonly IAppUserReadRepository _appUserReadRepository;
    private readonly IAppUserWriteRepository _appUserWriteRepository;
    private readonly IEmailService _emailService;

    public AuthService(ITokenService tokenService, IAppUserReadRepository appUserReadRepository, IAppUserWriteRepository appUserWriteRepository, IEmailService emailService)
    {
        _tokenService = tokenService;
        _appUserReadRepository = appUserReadRepository;
        _appUserWriteRepository = appUserWriteRepository;
        _emailService = emailService;
    }

    public async Task<Response<bool>> Login(LoginDto loginDto)
    {
        var userFind = await _appUserReadRepository.GetUserByUsernameAndPassword(loginDto.Username, loginDto.Password);

        if (userFind == null)
        {
            return new Response<bool>
            {
                Data = false,
                Success = false,
                Message = "bu username ve password ile user tapilmadi"
            };
        }

        var token = _tokenService.CreateToken(userFind);

        return new Response<bool>
        {
            Data = true,
            Success = true,
            Message = "token: " + token
        };
    }

    public async Task<Response<bool>> Register(RegisterDto registerDto)
    {
        var user = await _appUserReadRepository.GetUserByUsername(registerDto.Username);


        if (user is not null)
            return new Response<bool>
            {
                Data = false,
                Success = false,
                Message = "Bu username artiq movcuddur"
            };
        var validator = new RegisterValidator();

        var result = validator.Validate(registerDto);

        if (!result.IsValid)
        {
            return new Response<bool>
            {
                Data = false,
                Success = false,
                Message = string.Join(", ", result.Errors.Select(e => e.ErrorMessage))
            };
        }
        var newUser = new AppUser()
        {
            Name = registerDto.Name,
            Surname = registerDto.Surname,
            Email = registerDto.Email,
            Username = registerDto.Username,
            Password = registerDto.Password,
            Role = registerDto.Role
        };

        await _appUserWriteRepository.AddAsync(newUser);
        await _appUserWriteRepository.SaveChangeAsync();
        return new Response<bool>
        {
            Data = true,
            Success = true,
            Message = "user ugurla qeydiyyatdan kecdi"
        };
    }
    public async Task<Response<bool>> ForgotPassword(ForgotPasswordRequestDto model)
    {
        var user = await _appUserReadRepository.GetUserByEmail(model.Email);
        if (user == null)
        {
            return new Response<bool>
            {
                Data = false,
                Success = false,
                Message = "Bu email ile user tapilmadi"
            };
        }

        var token = Guid.NewGuid().ToString();

        user.RePasswordToken = token;
        user.RePasswordExpireDate = DateTime.UtcNow.AddMinutes(15);

        await _appUserWriteRepository.Update(user);
        await _appUserWriteRepository.SaveChangeAsync();

        var resetLink = $"https://localhost:7178/api/Auth/ResetPassword?email={model.Email}&token={Uri.EscapeDataString(token)}";

        await _emailService.SendResetPasswordEmail(resetLink, user.Email);
        return new Response<bool>
        {
            Data = true,
            Success = true,
            Message = "Şifrə sıfırlama linki email adresinize gönderildi."
        };
    }

    public async Task<Response<bool>> ResetPassword(ResetPasswordRequestDto model)
    {
        var user = await _appUserReadRepository.GetUserByEmail(model.Email);

        if (user == null || user.RePasswordToken != model.Token)
            return new Response<bool> { Success = false, Message = "Token yanlisdir" };

        if (user.RePasswordExpireDate < DateTime.UtcNow)
            return new Response<bool> { Success = false, Message = "Token muddeti bitib" };

        user.Password = model.Password;
        user.RePasswordToken = null;      
        user.RePasswordExpireDate = null;

        await _appUserWriteRepository.Update(user);
        await _appUserWriteRepository.SaveChangeAsync();

        return new Response<bool>
        {
            Data = true,
            Success = true,
            Message = "Şifre sıfırlama işlemi başarılı oldu."
        };



    }
}
