namespace BookStoreAPI.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime PublishedAt { get; set; }
    public string? CoverImageUrl { get; set; }

    public int AuthorId { get; set; }
    public int CategoryId { get; set; }

    public Author Author { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
