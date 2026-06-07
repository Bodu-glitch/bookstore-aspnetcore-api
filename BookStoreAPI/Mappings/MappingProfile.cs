using AutoMapper;
using BookStoreAPI.DTOs.Author;
using BookStoreAPI.DTOs.Book;
using BookStoreAPI.DTOs.Category;
using BookStoreAPI.Models;

namespace BookStoreAPI.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Book
        CreateMap<Book, BookResponseDto>()
            .ForMember(d => d.AuthorName, o => o.MapFrom(s => s.Author.Name))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name));

        CreateMap<CreateBookDto, Book>();

        // Author
        CreateMap<Author, AuthorResponseDto>()
            .ForMember(d => d.BookCount, o => o.MapFrom(s => s.Books.Count));
        CreateMap<CreateAuthorDto, Author>();

        // Category
        CreateMap<Category, CategoryResponseDto>()
            .ForMember(d => d.BookCount, o => o.MapFrom(s => s.Books.Count));
        CreateMap<CreateCategoryDto, Category>();
    }
}
