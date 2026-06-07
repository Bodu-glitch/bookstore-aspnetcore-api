using BookStoreAPI.DTOs.Book;
using BookStoreAPI.Helpers;

namespace BookStoreAPI.Services.Interfaces;

public interface IBookService
{
    Task<IEnumerable<BookResponseDto>> GetAllAsync();
    Task<BookResponseDto?> GetByIdAsync(int id);
    Task<BookResponseDto> CreateAsync(CreateBookDto dto);
    Task<BookResponseDto?> UpdateAsync(int id, UpdateBookDto dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<BookResponseDto>> SearchAsync(string keyword, int? categoryId, decimal? minPrice, decimal? maxPrice);
    Task<PagedResult<BookResponseDto>> GetPagedAsync(int page, int pageSize);
}
