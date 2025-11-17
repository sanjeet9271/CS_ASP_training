using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using api.Infrastructure.Data;
using api.Core.Models;
using api.Application.DTOs;

namespace api.API.Controllers
{
    [ApiController]
    [Route("api")]
    public class ReviewsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ReviewsController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/books/{bookId}/reviews
        [HttpGet("books/{bookId}/reviews")]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetBookReviews(int bookId)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == bookId && !b.IsDeleted);

            if (book == null)
            {
                return NotFound(new { error = "Book not found" });
            }

            var reviews = await _context.Reviews
                .Include(r => r.Member)  // This loads the Member data along with Review
                .Where(r => r.BookId == bookId && !r.IsDeleted)
                .ToListAsync();

            var reviewDtos = _mapper.Map<List<ReviewDto>>(reviews);
            return Ok(reviewDtos);
        }

        // POST: api/books/{bookId}/reviews
        // Members can create reviews (also Librarians and Admins)
        [Authorize(Roles = "Member,Librarian,Admin")]
        [HttpPost("books/{bookId}/reviews")]
        public async Task<ActionResult<ReviewDto>> CreateReview(int bookId, CreateReviewDto createDto)
        {
            // Check if book exists
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == bookId && !b.IsDeleted);

            if (book == null)
            {
                return NotFound(new { error = "Book not found" });
            }

            // Check if member exists
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.Id == createDto.MemberId && !m.IsDeleted);

            if (member == null)
            {
                return NotFound(new { error = "Member not found" });
            }

            // Validate that member has borrowed this book
            var hasBorrowed = await _context.Loans
                .AnyAsync(l => l.BookId == bookId && l.MemberId == createDto.MemberId);

            if (!hasBorrowed)
            {
                return BadRequest(new { error = "Members can only review books they have borrowed" });
            }

            // Check if member already reviewed this book
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.BookId == bookId && r.MemberId == createDto.MemberId && !r.IsDeleted);

            if (existingReview != null)
            {
                return BadRequest(new { error = "You have already reviewed this book" });
            }

            var review = _mapper.Map<Review>(createDto);
            review.BookId = bookId;
            review.CreatedDate = DateTime.Now;
            review.IsDeleted = false;

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            // Load member data for response
            var createdReview = await _context.Reviews
                .Include(r => r.Member)
                .FirstOrDefaultAsync(r => r.Id == review.Id);

            var reviewDto = _mapper.Map<ReviewDto>(createdReview);

            return CreatedAtAction(
                nameof(GetBookReviews),
                new { bookId = bookId },
                reviewDto
            );
        }

        // PUT: api/reviews/{id}
        [HttpPut("reviews/{id}")]
        public async Task<IActionResult> UpdateReview(int id, UpdateReviewDto updateDto, [FromQuery] int memberId)
        {
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted);

            if (review == null)
            {
                return NotFound(new { error = "Review not found" });
            }

            // Check if the member owns this review
            if (review.MemberId != memberId)
            {
                return Forbid(); // 403 Forbidden - user can only edit their own reviews
            }

            review.Rating = updateDto.Rating;
            review.Comment = updateDto.Comment;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/reviews/{id}
        [HttpDelete("reviews/{id}")]
        public async Task<IActionResult> DeleteReview(int id, [FromQuery] int memberId)
        {
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted);

            if (review == null)
            {
                return NotFound(new { error = "Review not found" });
            }

            // Check if the member owns this review
            if (review.MemberId != memberId)
            {
                return Forbid(); // 403 Forbidden - user can only delete their own reviews
            }

            review.IsDeleted = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

