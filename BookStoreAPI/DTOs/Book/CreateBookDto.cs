using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.DTOs.Book;

public class CreateBookDto
{
    [Required(ErrorMessage = "Tên sách không được để trống")]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    [Range(0, 999999, ErrorMessage = "Giá phải từ 0 đến 999,999")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [Required]
    public DateTime PublishedAt { get; set; }

    public string? CoverImageUrl { get; set; }

    [Required]
    public int AuthorId { get; set; }

    [Required]
    public int CategoryId { get; set; }
}
