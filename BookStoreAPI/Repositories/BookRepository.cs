using BookStoreAPI.Data;
using BookStoreAPI.Models;
using BookStoreAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Repositories;

public class BookRepository : GenericRepository<Book>, IBookRepository
{
    public BookRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Book>> GetBooksWithDetailsAsync()
        => await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Book?> GetBookWithDetailsAsync(int id)
        => await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IEnumerable<Book>> SearchBooksAsync(
        string keyword, int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var query = _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.ToLower();
            query = query.Where(b =>
                b.Title.ToLower().Contains(kw) ||
                b.Author.Name.ToLower().Contains(kw) ||
                (b.Description != null && b.Description.ToLower().Contains(kw)));
        }

        if (categoryId.HasValue)
            query = query.Where(b => b.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(b => b.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(b => b.Price <= maxPrice.Value);

        return await query.OrderBy(b => b.Title).ToListAsync();
    }

    public async Task<(IEnumerable<Book> Books, int TotalCount)> GetPagedAsync(int page, int pageSize)
    {
        var totalCount = await _context.Books.CountAsync();
        var books = await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsNoTracking()
            .OrderBy(b => b.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (books, totalCount);
    }
}
