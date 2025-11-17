# Controllers - HTTP Request Handlers

## What are Controllers?

Controllers are **classes that handle HTTP requests** and return responses. They define your API endpoints.

## Node.js Analogy

**Express.js:**
```javascript
const express = require('express');
const app = express();

// Route handler
app.get('/api/books', async (req, res) => {
  const books = await Book.findAll();
  res.json(books);
});

app.post('/api/books', async (req, res) => {
  const book = await Book.create(req.body);
  res.status(201).json(book);
});
```

**ASP.NET Core:**
```csharp
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
    {
        var books = await _context.Books.ToListAsync();
        return Ok(books);
    }
    
    [HttpPost]
    public async Task<ActionResult<Book>> CreateBook(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
    }
}
```

## Controller Structure

### Basic Controller

```csharp
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]                      // Enables API features
    [Route("api/[controller]")]          // Route template
    public class BooksController : ControllerBase
    {
        // Dependency Injection
        private readonly AppDbContext _context;
        
        public BooksController(AppDbContext context)
        {
            _context = context;
        }
        
        // Action methods go here
    }
}
```

### Key Attributes

**`[ApiController]`** - Enables:
- Automatic model validation
- Automatic 400 responses for invalid models
- Binding source inference

**`[Route("api/[controller]")]`** - Defines base route:
- `[controller]` is replaced with controller name
- `BooksController` → `/api/books`
- `MembersController` → `/api/members`

## HTTP Methods (Actions)

### GET - Retrieve Data

```csharp
// GET: api/books
[HttpGet]
public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks()
{
    var books = await _context.Books.ToListAsync();
    return Ok(books); // 200 OK
}

// GET: api/books/5
[HttpGet("{id}")]
public async Task<ActionResult<BookDto>> GetBook(int id)
{
    var book = await _context.Books.FindAsync(id);
    
    if (book == null)
    {
        return NotFound(); // 404 Not Found
    }
    
    return Ok(book); // 200 OK
}
```

### POST - Create Data

```csharp
// POST: api/books
[HttpPost]
public async Task<ActionResult<BookDto>> CreateBook(CreateBookDto createDto)
{
    var book = new Book
    {
        Title = createDto.Title,
        Author = createDto.Author,
        ISBN = createDto.ISBN
    };
    
    _context.Books.Add(book);
    await _context.SaveChangesAsync();
    
    return CreatedAtAction(
        nameof(GetBook),           // Route name
        new { id = book.Id },       // Route values
        book                        // Response body
    ); // 201 Created with Location header
}
```

### PUT - Update Data

```csharp
// PUT: api/books/5
[HttpPut("{id}")]
public async Task<IActionResult> UpdateBook(int id, UpdateBookDto updateDto)
{
    var book = await _context.Books.FindAsync(id);
    
    if (book == null)
    {
        return NotFound(); // 404
    }
    
    book.Title = updateDto.Title;
    book.Author = updateDto.Author;
    
    await _context.SaveChangesAsync();
    
    return NoContent(); // 204 No Content
}
```

### DELETE - Remove Data

```csharp
// DELETE: api/books/5
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteBook(int id)
{
    var book = await _context.Books.FindAsync(id);
    
    if (book == null)
    {
        return NotFound(); // 404
    }
    
    // Soft delete
    book.IsDeleted = true;
    await _context.SaveChangesAsync();
    
    return NoContent(); // 204 No Content
}
```

## Return Types

### ActionResult<T>

Most flexible return type:

```csharp
public async Task<ActionResult<BookDto>> GetBook(int id)
{
    var book = await _context.Books.FindAsync(id);
    
    if (book == null)
    {
        return NotFound();     // Returns 404
    }
    
    return Ok(book);           // Returns 200 with book
    // OR
    return book;               // Also returns 200 with book (implicit)
}
```

### Status Code Helpers

| Method | Status Code | Usage |
|--------|-------------|-------|
| `Ok(data)` | 200 | Successful GET |
| `CreatedAtAction(...)` | 201 | Successful POST |
| `NoContent()` | 204 | Successful PUT/DELETE |
| `BadRequest(error)` | 400 | Validation error |
| `NotFound()` | 404 | Resource not found |
| `Forbid()` | 403 | Not authorized |
| `Unauthorized()` | 401 | Not authenticated |

## Route Parameters

### URL Parameters

```csharp
// GET: api/books/5
[HttpGet("{id}")]
public async Task<ActionResult> GetBook(int id)
{
    // id comes from URL
}

// GET: api/books/5/reviews
[HttpGet("{bookId}/reviews")]
public async Task<ActionResult> GetReviews(int bookId)
{
    // bookId comes from URL
}
```

### Query Parameters

```csharp
// GET: api/books?title=Harry&author=Rowling
[HttpGet]
public async Task<ActionResult> GetBooks([FromQuery] string? title, [FromQuery] string? author)
{
    var query = _context.Books.AsQueryable();
    
    if (!string.IsNullOrEmpty(title))
    {
        query = query.Where(b => b.Title.Contains(title));
    }
    
    if (!string.IsNullOrEmpty(author))
    {
        query = query.Where(b => b.Author.Contains(author));
    }
    
    return Ok(await query.ToListAsync());
}

// Using QueryObject
[HttpGet]
public async Task<ActionResult> GetBooks([FromQuery] QueryObject query)
{
    // ASP.NET Core automatically maps query params to object
}
```

### Body Parameters

```csharp
// POST: api/books
[HttpPost]
public async Task<ActionResult> CreateBook([FromBody] CreateBookDto dto)
{
    // dto comes from request body (JSON)
}
```

## Nested Routes

```csharp
[ApiController]
[Route("api")]
public class ReviewsController : ControllerBase
{
    // GET: api/books/5/reviews
    [HttpGet("books/{bookId}/reviews")]
    public async Task<ActionResult> GetBookReviews(int bookId)
    {
        var reviews = await _context.Reviews
            .Where(r => r.BookId == bookId)
            .ToListAsync();
        return Ok(reviews);
    }
    
    // POST: api/books/5/reviews
    [HttpPost("books/{bookId}/reviews")]
    public async Task<ActionResult> CreateReview(int bookId, CreateReviewDto dto)
    {
        var review = new Review
        {
            BookId = bookId,
            MemberId = dto.MemberId,
            Rating = dto.Rating
        };
        
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
        
        return CreatedAtAction(nameof(GetBookReviews), new { bookId }, review);
    }
}
```

## Validation

Controllers automatically validate with `[ApiController]`:

```csharp
public class CreateBookDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
}

[HttpPost]
public async Task<ActionResult> CreateBook(CreateBookDto dto)
{
    // If dto is invalid, automatically returns 400 Bad Request
    // No need to manually check ModelState
    
    // If we reach here, dto is valid
    var book = new Book { Title = dto.Title };
    // ...
}
```

## Summary

- **Controllers** = Handle HTTP requests (like Express routes)
- **Actions** = Methods that handle specific endpoints
- **`[HttpGet]`, `[HttpPost]`** = HTTP verb attributes
- **`[Route]`** = Defines URL pattern
- **`ActionResult<T>`** = Flexible return type
- **Status codes** = `Ok()`, `NotFound()`, `BadRequest()`, etc.
- **Parameters** = From URL, query string, or body

