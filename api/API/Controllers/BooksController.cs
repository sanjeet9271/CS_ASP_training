using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using api.Core.Models;
using api.Application.DTOs;
using api.Application.Interfaces;
using api.Core.Exceptions;
using api.Application.Helpers;

namespace api.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;

        public BooksController(IBookRepository bookRepository, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _mapper = mapper;
        }

        // GET: api/books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks([FromQuery] QueryObject query)
        {
            var (books, totalCount) = await _bookRepository.GetAllAsync(query);
            
            var bookDtos = _mapper.Map<List<BookDto>>(books);
            
            // Add pagination metadata to response headers
            var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);
            
            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Page-Number", query.PageNumber.ToString());
            Response.Headers.Append("X-Page-Size", query.PageSize.ToString());
            Response.Headers.Append("X-Total-Pages", totalPages.ToString());
            Response.Headers.Append("X-Has-Previous", (query.PageNumber > 1).ToString());
            Response.Headers.Append("X-Has-Next", (query.PageNumber < totalPages).ToString());
            
            return Ok(bookDtos);
        }

        // GET: api/books/available
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAvailableBooks()
        {
            var books = await _bookRepository.GetAvailableBooksAsync();
            var bookDtos = _mapper.Map<List<BookDto>>(books);
            return Ok(bookDtos);
        }

        // GET: api/books/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetBook(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);

            if (book == null)
            {
                throw new NotFoundException($"Book with ID {id} not found");
            }

            var bookDto = _mapper.Map<BookDto>(book);
            return Ok(bookDto);
        }

        // POST: api/books
        // Only Librarians and Admins can create books
        [Authorize(Roles = "Librarian,Admin")]
        [HttpPost]
        public async Task<ActionResult<BookDto>> CreateBook(CreateBookDto createDto)
        {
            // FluentValidation already checks ISBN uniqueness
            // But we can add extra business logic here if needed
            
            var book = _mapper.Map<Book>(createDto);
            book.IsDeleted = false;

            var createdBook = await _bookRepository.AddAsync(book);
            var bookDto = _mapper.Map<BookDto>(createdBook);

            return CreatedAtAction(
                nameof(GetBook),
                new { id = createdBook.Id },
                bookDto
            );
        }

        // PUT: api/books/5
        // Only Librarians and Admins can update books
        [Authorize(Roles = "Librarian,Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, UpdateBookDto updateDto)
        {
            var book = await _bookRepository.GetByIdAsync(id);

            if (book == null)
            {
                throw new NotFoundException($"Book with ID {id} not found");
            }

            // Update properties
            book.Title = updateDto.Title;
            book.Author = updateDto.Author;
            book.TotalCopies = updateDto.TotalCopies;
            book.AvailableCopies = updateDto.AvailableCopies;

            await _bookRepository.UpdateAsync(book);

            return NoContent();
        }

        // DELETE: api/books/5
        // Only Librarians and Admins can delete books
        [Authorize(Roles = "Librarian,Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var success = await _bookRepository.DeleteAsync(id);

            if (!success)
            {
                throw new NotFoundException($"Book with ID {id} not found");
            }

            return NoContent();
        }
    }
}
