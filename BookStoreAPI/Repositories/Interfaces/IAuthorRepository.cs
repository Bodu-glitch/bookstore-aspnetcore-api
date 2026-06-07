using BookStoreAPI.Models;

namespace BookStoreAPI.Repositories.Interfaces;

public interface IAuthorRepository : IGenericRepository<Author>
{
    Task<IEnumerable<Author>> GetAuthorsWithBookCountAsync();
}
