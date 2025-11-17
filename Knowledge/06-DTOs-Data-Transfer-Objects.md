# DTOs - Data Transfer Objects

## What are DTOs?

DTOs are **simple objects used to transfer data** between the API and clients. They separate your database models from what clients see.

## Why Use DTOs?

### Problem Without DTOs

```csharp
// Exposing the Model directly
[HttpGet]
public async Task<ActionResult<Book>> GetBook(int id)
{
    var book = await _context.Books.FindAsync(id);
    return Ok(book); // ❌ Exposes everything!
}
```

**Issues:**
1. Exposes internal properties (`IsDeleted`, `CreatedBy`)
2. Can't customize response shape
3. Tight coupling between API and database
4. Security risks
5. No flexibility

### Solution With DTOs

```csharp
// Using DTOs
[HttpGet]
public async Task<ActionResult<BookDto>> GetBook(int id)
{
    var book = await _context.Books.FindAsync(id);
    var bookDto = new BookDto
    {
        Id = book.Id,
        Title = book.Title,
        Author = book.Author
        // IsDeleted NOT exposed ✅
    };
    return Ok(bookDto);
}
```

## Node.js Analogy

**Without DTOs (Bad):**
```javascript
// Express - exposes everything
app.get('/api/users/:id', async (req, res) => {
  const user = await User.findByPk(req.params.id);
  res.json(user); // ❌ Includes password hash, internal fields
});
```

**With DTOs (Good):**
```javascript
// Express - selective exposure
app.get('/api/users/:id', async (req, res) => {
  const user = await User.findByPk(req.params.id);
  const userDto = {
    id: user.id,
    name: user.name,
    email: user.email
    // password NOT included ✅
  };
  res.json(userDto);
});
```

## Types of DTOs

### 1. Read DTO (Response)

Used to **return data to clients**:

```csharp
public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    // No IsDeleted, CreatedDate, etc.
}
```

### 2. Create DTO (Input)

Used to **create new entities**:

```csharp
public class CreateBookDto
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;
    
    [Required]
    [RegularExpression(@"^\d{10}(\d{3})?$")]
    public string ISBN { get; set; } = string.Empty;
    
    // No Id (auto-generated)
    // No IsDeleted (set by system)
}
```

### 3. Update DTO (Input)

Used to **update existing entities**:

```csharp
public class UpdateBookDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;
    
    public bool IsAvailable { get; set; }
    
    // No ISBN (usually shouldn't change)
    // No Id (comes from URL)
}
```

## Real-World Example

### Model (Database Entity)

```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
    public bool IsDeleted { get; set; } = false;           // Internal
    public DateTime CreatedDate { get; set; } = DateTime.Now; // Internal
    public string CreatedBy { get; set; } = string.Empty;   // Internal
}
```

### DTOs

```csharp
// What clients see when reading
public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}

// What clients send when creating
public class CreateBookDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    public string Author { get; set; } = string.Empty;
    
    [Required]
    public string ISBN { get; set; } = string.Empty;
}

// What clients send when updating
public class UpdateBookDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    public string Author { get; set; } = string.Empty;
    
    public bool IsAvailable { get; set; }
}
```

### Controller Usage

```csharp
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;
    
    // GET: api/books
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks()
    {
        var books = await _context.Books
            .Where(b => !b.IsDeleted)
            .ToListAsync();
        
        // Manual mapping
        var bookDtos = books.Select(b => new BookDto
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            ISBN = b.ISBN,
            IsAvailable = b.IsAvailable
        }).ToList();
        
        return Ok(bookDtos);
    }
    
    // POST: api/books
    [HttpPost]
    public async Task<ActionResult<BookDto>> CreateBook(CreateBookDto createDto)
    {
        // Map DTO to Model
        var book = new Book
        {
            Title = createDto.Title,
            Author = createDto.Author,
            ISBN = createDto.ISBN,
            IsAvailable = true,
            IsDeleted = false,
            CreatedDate = DateTime.Now
        };
        
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        
        // Map Model to DTO for response
        var bookDto = new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            ISBN = book.ISBN,
            IsAvailable = book.IsAvailable
        };
        
        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, bookDto);
    }
    
    // PUT: api/books/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(int id, UpdateBookDto updateDto)
    {
        var book = await _context.Books.FindAsync(id);
        
        if (book == null)
        {
            return NotFound();
        }
        
        // Map DTO properties to Model
        book.Title = updateDto.Title;
        book.Author = updateDto.Author;
        book.IsAvailable = updateDto.IsAvailable;
        
        await _context.SaveChangesAsync();
        
        return NoContent();
    }
}
```

## DTO Benefits

### 1. Security
```csharp
// Model has sensitive data
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty; // ❌ Don't expose!
    public string Salt { get; set; } = string.Empty;         // ❌ Don't expose!
}

// DTO exposes only safe data
public class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    // No password fields ✅
}
```

### 2. Flexibility
```csharp
// Model
public class Review
{
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
}

// DTO - flattened for convenience
public class ReviewDto
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty; // ✅ Computed field
}
```

### 3. Validation
```csharp
public class CreateBookDto
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;
    
    [RegularExpression(@"^\d{10}(\d{3})?$", ErrorMessage = "Invalid ISBN")]
    public string ISBN { get; set; } = string.Empty;
}
```

### 4. API Versioning
```csharp
// v1
public class BookDtoV1
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
}

// v2 - different shape
public class BookDtoV2
{
    public int BookId { get; set; }  // Renamed
    public string BookTitle { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty; // New field
}
```

## DTO Naming Conventions

| Name | Purpose | Example |
|------|---------|---------|
| `EntityDto` | Read/Response | `BookDto`, `MemberDto` |
| `CreateEntityDto` | Create input | `CreateBookDto` |
| `UpdateEntityDto` | Update input | `UpdateBookDto` |
| `EntityDetailDto` | Detailed view | `BookDetailDto` (with reviews) |

## Summary

- **DTOs** = Objects for data transfer (not database entities)
- **Separation** = API shape vs database shape
- **Security** = Don't expose sensitive fields
- **Validation** = Add rules to DTOs
- **Flexibility** = Customize API responses
- **Three types**: Read DTO, Create DTO, Update DTO
- **AutoMapper** = Tool to automate DTO mapping (next topic)

