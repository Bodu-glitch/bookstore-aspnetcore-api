using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.DTOs.Book;

public class UpdateBookDto
{
    [MaxLength(200)]
    public string? Title { get; set; }

    public string? Description { get; set; }

    [Range(0, 999999)]
    public decimal? Price { get; set; }

    [Range(0, int.MaxValue)]
    public int? Stock { get; set; }

    public DateTime? PublishedAt { get; set; }

    public string? CoverImageUrl { get; set; }

    public int? AuthorId { get; set; }

    public int? CategoryId { get; set; }
}
