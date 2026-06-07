using AutoMapper;
using BookStoreAPI.DTOs.Category;
using BookStoreAPI.Models;
using BookStoreAPI.Repositories.Interfaces;
using BookStoreAPI.Services.Interfaces;

namespace BookStoreAPI.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetCategoriesWithBookCountAsync();
        return categories.Select(c => new CategoryResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            BookCount = c.Books.Count
        });
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        var categories = await _categoryRepository.GetCategoriesWithBookCountAsync();
        var category = categories.FirstOrDefault(c => c.Id == id);
        if (category is null) return null;
        return new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            BookCount = category.Books.Count
        };
    }

    public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto)
    {
        var category = _mapper.Map<Category>(dto);
        var created = await _categoryRepository.CreateAsync(category);
        return new CategoryResponseDto
        {
            Id = created.Id,
            Name = created.Name,
            Description = created.Description,
            BookCount = 0
        };
    }

    public async Task<CategoryResponseDto?> UpdateAsync(int id, CreateCategoryDto dto)
    {
        var existing = await _categoryRepository.GetByIdAsync(id);
        if (existing is null) return null;

        existing.Name = dto.Name;
        existing.Description = dto.Description;

        await _categoryRepository.UpdateAsync(existing);
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null) return false;
        await _categoryRepository.DeleteAsync(category);
        return true;
    }
}
