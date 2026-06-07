using BookStoreAPI.DTOs.Author;

namespace BookStoreAPI.Services.Interfaces;

public interface IAuthorService
{
    Task<IEnumerable<AuthorResponseDto>> GetAllAsync();
    Task<AuthorResponseDto?> GetByIdAsync(int id);
    Task<AuthorResponseDto> CreateAsync(CreateAuthorDto dto);
    Task<AuthorResponseDto?> UpdateAsync(int id, CreateAuthorDto dto);
    Task<bool> DeleteAsync(int id);
}
