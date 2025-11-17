using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using api.Infrastructure.Data;
using api.Core.Models;
using api.Application.DTOs;
using api.Core.Exceptions;

namespace api.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private const int MAX_ACTIVE_LOANS = 3;
        private const decimal FINE_PER_DAY = 1.0m;

        public LoansController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // POST: api/loans/checkout
        [HttpPost("checkout")]
        public async Task<ActionResult<CheckoutResponseDto>> CheckoutBook(CheckoutDto checkoutDto)
        {
            // Check if member exists
            var member = await _context.Members
                .Include(m => m.Loans)
                .FirstOrDefaultAsync(m => m.Id == checkoutDto.MemberId && !m.IsDeleted);
            
            if (member == null)
            {
                throw new NotFoundException($"Member with ID {checkoutDto.MemberId} not found");
            }

            // Check active loans count (business rule: max 3 active loans)
            var activeLoansCount = member.Loans.Count(l => l.ReturnDate == null);
            if (activeLoansCount >= MAX_ACTIVE_LOANS)
            {
                throw new BadRequestException($"Member has reached the maximum limit of {MAX_ACTIVE_LOANS} active loans");
            }

            // Check if book exists and is not deleted
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == checkoutDto.BookId && !b.IsDeleted);
            
            if (book == null)
            {
                throw new NotFoundException($"Book with ID {checkoutDto.BookId} not found");
            }

            // Check if book is available
            if (book.AvailableCopies <= 0)
            {
                throw new BadRequestException($"Book '{book.Title}' is not available for checkout");
            }

            // Decrease available count
            book.AvailableCopies--;

            // Create new loan
            var loan = new Loan
            {
                BookId = checkoutDto.BookId,
                MemberId = checkoutDto.MemberId,
                LoanDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14), // 2 weeks loan period
                ReturnDate = null,
                FineAmount = 0,
                IsFinePaid = false
            };

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            var response = new CheckoutResponseDto
            {
                LoanId = loan.Id,
                BookTitle = book.Title,
                DueDate = loan.DueDate,
                Message = $"Book '{book.Title}' successfully checked out. Due date: {loan.DueDate:yyyy-MM-dd}"
            };

            return CreatedAtAction(nameof(GetLoan), new { id = loan.Id }, response);
        }

        // POST: api/loans/return
        [HttpPost("return")]
        public async Task<ActionResult<ReturnResponseDto>> ReturnBook(ReturnBookDto returnDto)
        {
            // Get loan with related book
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == returnDto.LoanId);

            if (loan == null)
            {
                throw new NotFoundException($"Loan with ID {returnDto.LoanId} not found");
            }

            // Check if already returned
            if (loan.ReturnDate != null)
            {
                throw new BadRequestException("This book has already been returned");
            }

            // Set return date
            loan.ReturnDate = DateTime.Now;

            // Calculate fine if overdue ($1/day)
            var daysOverdue = 0;
            if (loan.ReturnDate > loan.DueDate)
            {
                daysOverdue = (loan.ReturnDate.Value - loan.DueDate).Days;
                loan.FineAmount = daysOverdue * FINE_PER_DAY;
            }

            // Increase available count
            loan.Book.AvailableCopies++;

            await _context.SaveChangesAsync();

            var response = new ReturnResponseDto
            {
                LoanId = loan.Id,
                BookTitle = loan.Book.Title,
                ReturnDate = loan.ReturnDate.Value,
                FineAmount = loan.FineAmount,
                DaysOverdue = daysOverdue,
                Message = daysOverdue > 0 
                    ? $"Book returned late. Fine: ${loan.FineAmount} ({daysOverdue} days overdue)"
                    : "Book returned on time. No fine."
            };

            return Ok(response);
        }

        // GET: api/loans/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<LoanDto>> GetLoan(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan == null)
            {
                throw new NotFoundException($"Loan with ID {id} not found");
            }

            var loanDto = _mapper.Map<LoanDto>(loan);
            return Ok(loanDto);
        }
    }
}

