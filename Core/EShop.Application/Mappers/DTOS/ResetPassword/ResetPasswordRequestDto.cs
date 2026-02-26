using System.ComponentModel.DataAnnotations;


namespace EShop.Application.Mappers.DTOS.PasswordResetDtos;

public class ResetPasswordRequestDto
{

    [Required(ErrorMessage = "Email alanı boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
    [Display(Name = "Email :")]
    public string Email { get; set; }
    public string Token { get; set; }   
    
    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Şifre alanı boş bırakılamaz.")]
    [Display(Name = "Yeni şifre :")]
    public string Password { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Şifre aynı değildir.")]
    [Required(ErrorMessage = "Şifre tekrar alanı boş bırakılamaz")]
    [Display(Name = "Yeni şifre Tekrar :")]
    public string PasswordConfirm { get; set; }
}
