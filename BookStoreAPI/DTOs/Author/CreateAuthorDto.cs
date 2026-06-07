using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.DTOs.Author;

public class CreateAuthorDto
{
    [Required(ErrorMessage = "Tên tác giả không được để trống")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public string? Bio { get; set; }

    public DateTime? DateOfBirth { get; set; }
}
