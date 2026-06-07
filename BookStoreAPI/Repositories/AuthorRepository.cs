using BookStoreAPI.Data;
using BookStoreAPI.Models;
using BookStoreAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Repositories;

public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
{
    public AuthorRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Author>> GetAuthorsWithBookCountAsync()
        => await _context.Authors
            .Include(a => a.Books)
            .AsNoTracking()
            .ToListAsync();
}
