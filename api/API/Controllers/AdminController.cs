using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using api.Infrastructure.Data;
using api.Application.DTOs;

namespace api.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]  // Only admins can access these endpoints
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/admin/dashboard
        [HttpGet("dashboard")]
        public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats()
        {
            // Get most borrowed books (top 10)
            var mostBorrowedBooks = await _context.Loans
                .GroupBy(l => new { l.BookId, l.Book.Title, l.Book.Author })
                .Select(g => new MostBorrowedBookDto
                {
                    BookId = g.Key.BookId,
                    Title = g.Key.Title,
                    Author = g.Key.Author,
                    BorrowCount = g.Count()
                })
                .OrderByDescending(b => b.BorrowCount)
                .Take(10)
                .ToListAsync();

            // Get total active loans (loans without return date)
            var totalActiveLoans = await _context.Loans
                .CountAsync(l => l.ReturnDate == null);

            // Get total fines collected (only paid fines)
            var totalFinesCollected = await _context.Loans
                .Where(l => l.IsFinePaid)
                .SumAsync(l => l.FineAmount);

            // Get total members (not deleted)
            var totalMembers = await _context.Members
                .CountAsync(m => !m.IsDeleted);

            // Get total books (not deleted)
            var totalBooks = await _context.Books
                .CountAsync(b => !b.IsDeleted);

            var stats = new DashboardStatsDto
            {
                MostBorrowedBooks = mostBorrowedBooks,
                TotalActiveLoans = totalActiveLoans,
                TotalFinesCollected = totalFinesCollected,
                TotalMembers = totalMembers,
                TotalBooks = totalBooks
            };

            return Ok(stats);
        }
    }
}

