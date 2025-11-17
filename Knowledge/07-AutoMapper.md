# AutoMapper - Automatic Object Mapping

## What is AutoMapper?

AutoMapper is a **library that automatically maps properties** from one object to another. It eliminates repetitive mapping code.

## The Problem Without AutoMapper

```csharp
// Manual mapping - repetitive and error-prone
var bookDto = new BookDto
{
    Id = book.Id,
    Title = book.Title,
    Author = book.Author,
    ISBN = book.ISBN,
    IsAvailable = book.IsAvailable
};

// For a list - even more code!
var bookDtos = books.Select(b => new BookDto
{
    Id = b.Id,
    Title = b.Title,
    Author = b.Author,
    ISBN = b.ISBN,
    IsAvailable = b.IsAvailable
}).ToList();
```

**Problems:**
- Repetitive code
- Easy to forget properties
- Hard to maintain
- Time-consuming

## The Solution With AutoMapper

```csharp
// One line!
var bookDto = _mapper.Map<BookDto>(book);

// For a list - still one line!
var bookDtos = _mapper.Map<List<BookDto>>(books);
```

## Setup

### Step 1: Install Package

```bash
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection
```

### Step 2: Create Mapping Profile

Create `MappingProfile.cs` in the project root:

```csharp
using AutoMapper;
using api.Models;
using api.DTO;

namespace api
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Book mappings
            CreateMap<Book, BookDto>();
            CreateMap<CreateBookDto, Book>();
            CreateMap<UpdateBookDto, Book>();
            
            // Member mappings
            CreateMap<Member, MemberDto>();
            CreateMap<CreateMemberDto, Member>();
            CreateMap<UpdateMemberDto, Member>();
            
            // Review mappings
            CreateMap<Review, ReviewDto>();
            CreateMap<CreateReviewDto, Review>();
            CreateMap<UpdateReviewDto, Review>();
        }
    }
}
```

### Step 3: Register in Program.cs

```csharp
// Program.cs
builder.Services.AddAutoMapper(typeof(Program));
```

### Step 4: Inject and Use

```csharp
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper; // Inject AutoMapper
    
    public BooksController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks()
    {
        var books = await _context.Books.ToListAsync();
        
        // Use AutoMapper
        var bookDtos = _mapper.Map<List<BookDto>>(books);
        
        return Ok(bookDtos);
    }
}
```

## Basic Mapping

### Convention-Based Mapping

AutoMapper automatically maps properties with **matching names**:

```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
}

public class BookDto
{
    public int Id { get; set; }       // ✅ Matches Book.Id
    public string Title { get; set; } // ✅ Matches Book.Title
    public string Author { get; set; } // ✅ Matches Book.Author
}

// Configuration
CreateMap<Book, BookDto>(); // That's it!

// Usage
var bookDto = _mapper.Map<BookDto>(book);
```

## Advanced Mapping

### Custom Property Mapping

```csharp
public class Review
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
}

public class ReviewDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty; // ❌ Doesn't match!
}

// Configuration - custom mapping
CreateMap<Review, ReviewDto>()
    .ForMember(
        dest => dest.MemberName,                    // Destination property
        opt => opt.MapFrom(src => src.Member.Name)  // Source property
    );

// Usage
var reviewDto = _mapper.Map<ReviewDto>(review);
// reviewDto.MemberName will be populated from review.Member.Name
```

### Ignoring Properties

```csharp
CreateMap<Book, BookDto>()
    .ForMember(dest => dest.SomeProperty, opt => opt.Ignore());
```

### Conditional Mapping

```csharp
CreateMap<Book, BookDto>()
    .ForMember(
        dest => dest.IsAvailable,
        opt => opt.MapFrom(src => !src.IsDeleted && src.IsAvailable)
    );
```

## Real-World Usage Examples

### GET - Entity to DTO

```csharp
[HttpGet("{id}")]
public async Task<ActionResult<BookDto>> GetBook(int id)
{
    var book = await _context.Books.FindAsync(id);
    
    if (book == null)
    {
        return NotFound();
    }
    
    // Map Model to DTO
    var bookDto = _mapper.Map<BookDto>(book);
    
    return Ok(bookDto);
}
```

### GET List - Entities to DTOs

```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks()
{
    var books = await _context.Books.ToListAsync();
    
    // Map List<Book> to List<BookDto>
    var bookDtos = _mapper.Map<List<BookDto>>(books);
    
    return Ok(bookDtos);
}
```

### POST - DTO to Entity

```csharp
[HttpPost]
public async Task<ActionResult<BookDto>> CreateBook(CreateBookDto createDto)
{
    // Map CreateBookDto to Book
    var book = _mapper.Map<Book>(createDto);
    
    // Set properties not in DTO
    book.IsAvailable = true;
    book.IsDeleted = false;
    book.CreatedDate = DateTime.Now;
    
    _context.Books.Add(book);
    await _context.SaveChangesAsync();
    
    // Map Book back to BookDto for response
    var bookDto = _mapper.Map<BookDto>(book);
    
    return CreatedAtAction(nameof(GetBook), new { id = book.Id }, bookDto);
}
```

### PUT - DTO to Entity

```csharp
[HttpPut("{id}")]
public async Task<IActionResult> UpdateBook(int id, UpdateBookDto updateDto)
{
    var book = await _context.Books.FindAsync(id);
    
    if (book == null)
    {
        return NotFound();
    }
    
    // Map UpdateBookDto properties to existing Book
    _mapper.Map(updateDto, book);
    // This updates book's properties from updateDto
    
    await _context.SaveChangesAsync();
    
    return NoContent();
}
```

## Mapping with Navigation Properties

### Example: Reviews with Member Names

```csharp
// Models
public class Review
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public int Rating { get; set; }
    public Member Member { get; set; } = null!;
}

// DTO
public class ReviewDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public int Rating { get; set; }
    public string MemberName { get; set; } = string.Empty;
}

// Mapping Configuration
CreateMap<Review, ReviewDto>()
    .ForMember(
        dest => dest.MemberName,
        opt => opt.MapFrom(src => src.Member.Name)
    );

// Controller
[HttpGet("books/{bookId}/reviews")]
public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews(int bookId)
{
    var reviews = await _context.Reviews
        .Include(r => r.Member) // IMPORTANT: Load Member data
        .Where(r => r.BookId == bookId)
        .ToListAsync();
    
    // AutoMapper will map Member.Name to MemberName
    var reviewDtos = _mapper.Map<List<ReviewDto>>(reviews);
    
    return Ok(reviewDtos);
}
```

## Node.js Analogy

There's no direct equivalent, but similar concept:

```javascript
// Manual mapping in Node.js
const bookDto = {
  id: book.id,
  title: book.title,
  author: book.author,
  isbn: book.isbn
};

// Using lodash.pick (similar concept)
const _ = require('lodash');
const bookDto = _.pick(book, ['id', 'title', 'author', 'isbn']);

// TypeScript with class-transformer (closest to AutoMapper)
import { plainToClass } from 'class-transformer';
const bookDto = plainToClass(BookDto, book);
```

## Common Mapping Scenarios

### 1. Reverse Mapping

```csharp
CreateMap<Book, BookDto>().ReverseMap();
// Creates both:
// - Book → BookDto
// - BookDto → Book
```

### 2. Flattening

```csharp
public class Book
{
    public int Id { get; set; }
    public Author Author { get; set; } = null!;
}

public class BookDto
{
    public int Id { get; set; }
    public string AuthorName { get; set; } = string.Empty;
}

// AutoMapper automatically flattens
CreateMap<Book, BookDto>()
    .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.Name));
```

### 3. Value Transformations

```csharp
CreateMap<Book, BookDto>()
    .ForMember(
        dest => dest.Title,
        opt => opt.MapFrom(src => src.Title.ToUpper())
    );
```

## Best Practices

1. **Keep mappings simple** - Complex logic belongs in services
2. **One Profile per context** - `BookMappingProfile`, `MemberMappingProfile`
3. **Test mappings** - Verify they work as expected
4. **Use ReverseMap carefully** - Only when bidirectional mapping makes sense

## Troubleshooting

### "Missing type map configuration"

**Error:** Tried to map types that aren't configured

**Solution:** Add mapping to Profile:
```csharp
CreateMap<Book, BookDto>();
```

### Null Reference When Mapping Navigation Properties

**Problem:** Forgot to `Include()` related data

**Solution:**
```csharp
var reviews = await _context.Reviews
    .Include(r => r.Member) // ✅ Load related data
    .ToListAsync();
```

## Summary

- **AutoMapper** = Automatic object-to-object mapping
- **Eliminates** repetitive mapping code
- **Setup**: Install package, create Profile, register in Program.cs
- **Basic usage**: `_mapper.Map<Destination>(source)`
- **Custom mapping**: Use `.ForMember()` for complex scenarios
- **Navigation properties**: Remember to use `.Include()` in EF Core

