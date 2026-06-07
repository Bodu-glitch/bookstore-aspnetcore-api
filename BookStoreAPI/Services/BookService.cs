using AutoMapper;
using BookStoreAPI.DTOs.Book;
using BookStoreAPI.Helpers;
using BookStoreAPI.Models;
using BookStoreAPI.Repositories.Interfaces;
using BookStoreAPI.Services.Interfaces;

namespace BookStoreAPI.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IMapper _mapper;

    public BookService(IBookRepository bookRepository, IMapper mapper)
    {
        _bookRepository = bookRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BookResponseDto>> GetAllAsync()
    {
        var books = await _bookRepository.GetBooksWithDetailsAsync();
        return _mapper.Map<IEnumerable<BookResponseDto>>(books);
    }

    public async Task<BookResponseDto?> GetByIdAsync(int id)
    {
        var book = await _bookRepository.GetBookWithDetailsAsync(id);
        return book is null ? null : _mapper.Map<BookResponseDto>(book);
    }

    public async Task<BookResponseDto> CreateAsync(CreateBookDto dto)
    {
        var book = _mapper.Map<Book>(dto);
        var created = await _bookRepository.CreateAsync(book);
        var bookWithDetails = await _bookRepository.GetBookWithDetailsAsync(created.Id);
        return _mapper.Map<BookResponseDto>(bookWithDetails!);
    }

    public async Task<BookResponseDto?> UpdateAsync(int id, UpdateBookDto dto)
    {
        var existing = await _bookRepository.GetByIdAsync(id);
        if (existing is null) return null;

        if (dto.Title != null) existing.Title = dto.Title;
        if (dto.Description != null) existing.Description = dto.Description;
        if (dto.Price.HasValue) existing.Price = dto.Price.Value;
        if (dto.Stock.HasValue) existing.Stock = dto.Stock.Value;
        if (dto.PublishedAt.HasValue) existing.PublishedAt = dto.PublishedAt.Value;
        if (dto.CoverImageUrl != null) existing.CoverImageUrl = dto.CoverImageUrl;
        if (dto.AuthorId.HasValue) existing.AuthorId = dto.AuthorId.Value;
        if (dto.CategoryId.HasValue) existing.CategoryId = dto.CategoryId.Value;

        await _bookRepository.UpdateAsync(existing);
        var updated = await _bookRepository.GetBookWithDetailsAsync(id);
        return _mapper.Map<BookResponseDto>(updated!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null) return false;
        await _bookRepository.DeleteAsync(book);
        return true;
    }

    public async Task<IEnumerable<BookResponseDto>> SearchAsync(
        string keyword, int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var books = await _bookRepository.SearchBooksAsync(keyword, categoryId, minPrice, maxPrice);
        return _mapper.Map<IEnumerable<BookResponseDto>>(books);
    }

    public async Task<PagedResult<BookResponseDto>> GetPagedAsync(int page, int pageSize)
    {
        var (books, totalCount) = await _bookRepository.GetPagedAsync(page, pageSize);
        return new PagedResult<BookResponseDto>
        {
            Data = _mapper.Map<IEnumerable<BookResponseDto>>(books),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
