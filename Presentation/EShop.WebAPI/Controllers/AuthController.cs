using EShop.Application.Mappers.DTOS.Auth;
using EShop.Application.Mappers.DTOS.PasswordResetDtos;
using EShop.Application.Mappers.DTOS.ResetPassword;
using EShop.Application.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EShop.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var result = await _authService.Login(loginDto);
            if (!result.Success) { return BadRequest($"{result.Message}"); }
            return (Ok(result.Message));
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var result = await _authService.Register(registerDto);
            if (!result.Success) { return BadRequest($"{result.Message}"); }
            return Ok($"{result.Message}");
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto forgotPasswordDto)
        {
            var result = await _authService.ForgotPassword(forgotPasswordDto);
            if (!result.Success) { return BadRequest($"{result.Message}"); }
            return Ok($"{result.Message}");
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto resetPasswordDto)
        {
            var result = await _authService.ResetPassword(resetPasswordDto);
            if (!result.Success) { return BadRequest($"{result.Message}"); }
            return Ok($"{result.Message}");
        }
    }
}
