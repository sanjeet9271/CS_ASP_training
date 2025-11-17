using Microsoft.EntityFrameworkCore;
using api.Infrastructure.Data;
using api.Core.Models;
using api.Application.Interfaces;
using api.Application.Helpers;

namespace api.Infrastructure.Repositories
{
    public class BookRepository : Repository<Book>, IBookRepository
    {
        public BookRepository(AppDbContext context) : base(context)
        {
        }

        // Override to exclude soft-deleted books
        public override async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _dbSet
                .Where(b => !b.IsDeleted)
                .ToListAsync();
        }

        public override async Task<Book?> GetByIdAsync(int id)
        {
            return await _dbSet
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var book = await GetByIdAsync(id);
            if (book == null) return false;

            // Soft delete
            book.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        // Custom method from IBookRepository
        public async Task<IEnumerable<Book>> GetAvailableBooksAsync()
        {
            return await _dbSet
                .Where(b => !b.IsDeleted && b.AvailableCopies > 0)
                .ToListAsync();
        }

        // Check if ISBN already exists
        public async Task<bool> ISBNExistsAsync(string isbn)
        {
            return await _dbSet
                .AnyAsync(b => b.ISBN == isbn && !b.IsDeleted);
        }

        public async Task<(IEnumerable<Book> books, int totalCount)> GetAllAsync(QueryObject query)
        {
            var books = _dbSet.AsQueryable();
            
            books = books.Where(b => !b.IsDeleted);
            
            if (!string.IsNullOrWhiteSpace(query.Title))
            {
                books = books.Where(b => b.Title.Contains(query.Title));
            }
            
            // Filter by Author
            if (!string.IsNullOrWhiteSpace(query.Author))
            {
                books = books.Where(b => b.Author.Contains(query.Author));
            }
            
            // Filter by ISBN
            if (!string.IsNullOrWhiteSpace(query.ISBN))
            {
                books = books.Where(b => b.ISBN.Contains(query.ISBN));
            }
            
            // Filter by Availability
            if (query.IsAvailable.HasValue)
            {
                books = books.Where(b => 
                    query.IsAvailable.Value ? b.AvailableCopies > 0 : b.AvailableCopies == 0);
            }
            
            // Count before pagination
            var totalCount = await books.CountAsync();
            
            // Sorting
            if (!string.IsNullOrWhiteSpace(query.SortBy))
            {
                if (query.SortBy.Equals("Title", StringComparison.OrdinalIgnoreCase))
                {
                    books = query.IsDescending 
                        ? books.OrderByDescending(b => b.Title)
                        : books.OrderBy(b => b.Title);
                }
                else if (query.SortBy.Equals("Author", StringComparison.OrdinalIgnoreCase))
                {
                    books = query.IsDescending 
                        ? books.OrderByDescending(b => b.Author)
                        : books.OrderBy(b => b.Author);
                }
                else if (query.SortBy.Equals("ISBN", StringComparison.OrdinalIgnoreCase))
                {
                    books = query.IsDescending 
                        ? books.OrderByDescending(b => b.ISBN)
                        : books.OrderBy(b => b.ISBN);
                }
            }
            else
            {
                books = books.OrderBy(b => b.Id);
            }
            
            // Pagination
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            books = books.Skip(skipNumber).Take(query.PageSize);
            
            // Execute
            var booksList = await books.ToListAsync();
            
            return (booksList, totalCount);
        }
    }
}
