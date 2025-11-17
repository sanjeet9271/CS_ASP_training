using api.Models;
using api.Helpers;

namespace api.Interfaces
{
    public interface IBookRepository : IRepository<Book>
    {
        Task<IEnumerable<Book>> GetAvailableBooksAsync();
        Task<bool> ISBNExistsAsync(string isbn);
        Task<(IEnumerable<Book> books, int totalCount)> GetAllAsync(QueryObject query);
    }
}