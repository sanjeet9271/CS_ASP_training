using api.Core.Models;
using api.Application.Helpers;

namespace api.Application.Interfaces
{
    public interface IBookRepository : IRepository<Book>
    {
        Task<IEnumerable<Book>> GetAvailableBooksAsync();
        Task<bool> ISBNExistsAsync(string isbn);
        Task<(IEnumerable<Book> books, int totalCount)> GetAllAsync(QueryObject query);
    }
}
