# Repository Pattern - Data Access Abstraction

## What is the Repository Pattern?

The Repository Pattern **abstracts data access logic** into separate classes. Instead of controllers talking directly to the database, they go through repositories.

## The Problem Without Repositories

```csharp
// Controllers directly using DbContext - BAD
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;
    
    [HttpGet]
    public async Task<ActionResult> GetBooks()
    {
        var books = await _context.Books
            .Where(b => !b.IsDeleted)
            .ToListAsync();
        return Ok(books);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult> GetBook(int id)
    {
        var book = await _context.Books
            .Where(b => b.Id == id && !b.IsDeleted)
            .FirstOrDefaultAsync();
        return Ok(book);
    }
}
```

**Problems:**
- Repeated `!b.IsDeleted` logic everywhere
- Controllers are tightly coupled to DbContext
- Hard to test
- Data access logic scattered across controllers
- Can't reuse queries

## The Solution With Repositories

```csharp
// Repository handles all data access - GOOD
public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;
    
    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await _context.Books
            .Where(b => !b.IsDeleted) // Logic in ONE place
            .ToListAsync();
    }
    
    public async Task<Book?> GetByIdAsync(int id)
    {
        return await _context.Books
            .Where(b => b.Id == id && !b.IsDeleted)
            .FirstOrDefaultAsync();
    }
}

// Controller uses Repository
public class BooksController : ControllerBase
{
    private readonly IBookRepository _repository;
    
    [HttpGet]
    public async Task<ActionResult> GetBooks()
    {
        var books = await _repository.GetAllAsync(); // Clean!
        return Ok(books);
    }
}
```

## Node.js Analogy

**Without Repository (Direct database access):**
```javascript
// Controller directly queries database
app.get('/api/books', async (req, res) => {
  const books = await Book.findAll({ where: { isDeleted: false } });
  res.json(books);
});

app.get('/api/books/:id', async (req, res) => {
  const book = await Book.findOne({ 
    where: { id: req.params.id, isDeleted: false } 
  });
  res.json(book);
});
```

**With Repository:**
```javascript
// Repository
class BookRepository {
  async getAll() {
    return await Book.findAll({ where: { isDeleted: false } });
  }
  
  async getById(id) {
    return await Book.findOne({ 
      where: { id, isDeleted: false } 
    });
  }
}

// Controller
app.get('/api/books', async (req, res) => {
  const books = await bookRepository.getAll();
  res.json(books);
});
```

## Implementation

### Step 1: Create Generic Interface

`Interfaces/IRepository.cs`:

```csharp
namespace api.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
    }
}
```

### Step 2: Create Generic Repository

`Repositories/Repository.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using api.Data;
using api.Interfaces;

namespace api.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;
        
        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        
        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }
        
        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
        
        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
        
        public virtual async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
        
        public virtual async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return false;
            
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
```

### Step 3: Create Specific Interface

`Interfaces/IBookRepository.cs`:

```csharp
using api.Models;

namespace api.Interfaces
{
    public interface IBookRepository : IRepository<Book>
    {
        // Custom methods for Book
        Task<IEnumerable<Book>> GetAvailableBooksAsync();
        Task<bool> ISBNExistsAsync(string isbn);
    }
}
```

### Step 4: Create Specific Repository

`Repositories/BookRepository.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using api.Data;
using api.Models;
using api.Interfaces;

namespace api.Repositories
{
    public class BookRepository : Repository<Book>, IBookRepository
    {
        public BookRepository(AppDbContext context) : base(context)
        {
        }
        
        // Override to add soft delete logic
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
        
        // Custom method
        public async Task<IEnumerable<Book>> GetAvailableBooksAsync()
        {
            return await _dbSet
                .Where(b => !b.IsDeleted && b.IsAvailable)
                .ToListAsync();
        }
        
        // Custom method
        public async Task<bool> ISBNExistsAsync(string isbn)
        {
            return await _dbSet
                .AnyAsync(b => b.ISBN == isbn && !b.IsDeleted);
        }
    }
}
```

### Step 5: Register with Dependency Injection

`Program.cs`:

```csharp
// Register repositories
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
```

### Step 6: Use in Controller

```csharp
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using api.Interfaces;
using api.DTO;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;
        
        // Inject repository instead of DbContext
        public BooksController(IBookRepository bookRepository, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _mapper = mapper;
        }
        
        // GET: api/books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks()
        {
            var books = await _bookRepository.GetAllAsync();
            var bookDtos = _mapper.Map<List<BookDto>>(books);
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
                return NotFound();
            }
            
            var bookDto = _mapper.Map<BookDto>(book);
            return Ok(bookDto);
        }
        
        // POST: api/books
        [HttpPost]
        public async Task<ActionResult<BookDto>> CreateBook(CreateBookDto createDto)
        {
            // Use custom repository method
            if (await _bookRepository.ISBNExistsAsync(createDto.ISBN))
            {
                return BadRequest(new { error = "ISBN already exists" });
            }
            
            var book = _mapper.Map<Book>(createDto);
            var createdBook = await _bookRepository.AddAsync(book);
            var bookDto = _mapper.Map<BookDto>(createdBook);
            
            return CreatedAtAction(nameof(GetBook), new { id = createdBook.Id }, bookDto);
        }
        
        // DELETE: api/books/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var success = await _bookRepository.DeleteAsync(id);
            
            if (!success)
            {
                return NotFound();
            }
            
            return NoContent();
        }
    }
}
```

## Benefits

### 1. Separation of Concerns
- Controllers handle HTTP logic
- Repositories handle data access
- Each has a single responsibility

### 2. Reusability
```csharp
// Same repository method used in multiple controllers
var availableBooks = await _bookRepository.GetAvailableBooksAsync();
```

### 3. Testability
```csharp
// Easy to mock for unit tests
var mockRepository = new Mock<IBookRepository>();
mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeBooks);

var controller = new BooksController(mockRepository.Object, mapper);
```

### 4. Centralized Logic
```csharp
// Soft delete logic in ONE place
public override async Task<IEnumerable<Book>> GetAllAsync()
{
    return await _dbSet.Where(b => !b.IsDeleted).ToListAsync();
}
```

### 5. Flexibility
```csharp
// Easy to switch data sources (SQL → NoSQL → API)
public class BookApiRepository : IBookRepository
{
    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        // Call external API instead of database
        return await _httpClient.GetFromJsonAsync<List<Book>>("api/books");
    }
}
```

## Generic vs Specific Repositories

### Generic Repository
- Common CRUD operations
- Shared across all entities
- Base functionality

### Specific Repository
- Custom queries for specific entity
- Business logic related to entity
- Inherits from generic

```csharp
// Generic - shared by all
Task<T> GetByIdAsync(int id);

// Specific - only for Books
Task<IEnumerable<Book>> GetAvailableBooksAsync();

// Specific - only for Members
Task<Member?> GetByEmailAsync(string email);
```

## Folder Structure

```
api/
├── Interfaces/
│   ├── IRepository.cs           # Generic interface
│   ├── IBookRepository.cs       # Book-specific interface
│   └── IMemberRepository.cs     # Member-specific interface
├── Repositories/
│   ├── Repository.cs            # Generic implementation
│   ├── BookRepository.cs        # Book-specific implementation
│   └── MemberRepository.cs      # Member-specific implementation
└── Controllers/
    ├── BooksController.cs       # Uses IBookRepository
    └── MembersController.cs     # Uses IMemberRepository
```

## Summary

- **Repository Pattern** = Abstraction layer for data access
- **Benefits**: Separation of concerns, reusability, testability
- **Generic Repository**: Common CRUD operations
- **Specific Repository**: Custom methods per entity
- **Controllers**: Use repositories, not DbContext directly
- **Dependency Injection**: Register with `AddScoped`


