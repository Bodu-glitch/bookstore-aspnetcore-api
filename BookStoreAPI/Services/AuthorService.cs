using AutoMapper;
using BookStoreAPI.DTOs.Author;
using BookStoreAPI.Models;
using BookStoreAPI.Repositories.Interfaces;
using BookStoreAPI.Services.Interfaces;

namespace BookStoreAPI.Services;

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _authorRepository;
    private readonly IMapper _mapper;

    public AuthorService(IAuthorRepository authorRepository, IMapper mapper)
    {
        _authorRepository = authorRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AuthorResponseDto>> GetAllAsync()
    {
        var authors = await _authorRepository.GetAuthorsWithBookCountAsync();
        return authors.Select(a => new AuthorResponseDto
        {
            Id = a.Id,
            Name = a.Name,
            Bio = a.Bio,
            DateOfBirth = a.DateOfBirth,
            BookCount = a.Books.Count
        });
    }

    public async Task<AuthorResponseDto?> GetByIdAsync(int id)
    {
        var authors = await _authorRepository.GetAuthorsWithBookCountAsync();
        var author = authors.FirstOrDefault(a => a.Id == id);
        if (author is null) return null;
        return new AuthorResponseDto
        {
            Id = author.Id,
            Name = author.Name,
            Bio = author.Bio,
            DateOfBirth = author.DateOfBirth,
            BookCount = author.Books.Count
        };
    }

    public async Task<AuthorResponseDto> CreateAsync(CreateAuthorDto dto)
    {
        var author = _mapper.Map<Author>(dto);
        var created = await _authorRepository.CreateAsync(author);
        return new AuthorResponseDto
        {
            Id = created.Id,
            Name = created.Name,
            Bio = created.Bio,
            DateOfBirth = created.DateOfBirth,
            BookCount = 0
        };
    }

    public async Task<AuthorResponseDto?> UpdateAsync(int id, CreateAuthorDto dto)
    {
        var existing = await _authorRepository.GetByIdAsync(id);
        if (existing is null) return null;

        existing.Name = dto.Name;
        existing.Bio = dto.Bio;
        existing.DateOfBirth = dto.DateOfBirth;

        await _authorRepository.UpdateAsync(existing);
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var author = await _authorRepository.GetByIdAsync(id);
        if (author is null) return false;
        await _authorRepository.DeleteAsync(author);
        return true;
    }
}
