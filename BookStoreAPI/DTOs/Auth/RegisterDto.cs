using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.DTOs.Auth;

public class RegisterDto
{
    [Required]
    [MinLength(3, ErrorMessage = "Username tối thiểu 3 ký tự")]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
    public string Password { get; set; } = string.Empty;
}
