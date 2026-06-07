using BookStoreAPI.Models;

namespace BookStoreAPI.Repositories.Interfaces;

public interface IBookRepository : IGenericRepository<Book>
{
    Task<IEnumerable<Book>> GetBooksWithDetailsAsync();
    Task<Book?> GetBookWithDetailsAsync(int id);
    Task<IEnumerable<Book>> SearchBooksAsync(string keyword, int? categoryId, decimal? minPrice, decimal? maxPrice);
    Task<(IEnumerable<Book> Books, int TotalCount)> GetPagedAsync(int page, int pageSize);
}
