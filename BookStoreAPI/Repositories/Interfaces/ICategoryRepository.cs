using BookStoreAPI.Models;

namespace BookStoreAPI.Repositories.Interfaces;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<IEnumerable<Category>> GetCategoriesWithBookCountAsync();
}
