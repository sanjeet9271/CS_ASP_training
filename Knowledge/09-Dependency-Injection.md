# Dependency Injection (DI)

## What is Dependency Injection?

Dependency Injection is a design pattern where **objects receive their dependencies from external sources** rather than creating them internally.

## The Problem Without DI

```csharp
// Controller creates its own dependencies - BAD
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    
    public BooksController()
    {
        // Creating dependencies manually
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlite("Data Source=library.db");
        _context = new AppDbContext(optionsBuilder.Options);
        
        var config = new MapperConfiguration(cfg => {
            cfg.AddProfile<MappingProfile>();
        });
        _mapper = config.CreateMapper();
    }
}
```

**Problems:**
- Tightly coupled to specific implementations
- Hard to test
- Must manage object lifetimes manually
- Violates Single Responsibility Principle

## The Solution With DI

```csharp
// Dependencies are injected - GOOD
public class BooksController : ControllerBase
{
    private readonly IBookRepository _repository;
    private readonly IMapper _mapper;
    
    // Dependencies injected through constructor
    public BooksController(IBookRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
}
```

**Benefits:**
- Loosely coupled
- Easy to test (can inject mocks)
- Framework manages lifetimes
- Clean separation of concerns

## Node.js Analogy

**Without DI (Manual):**
```javascript
// Express - creating dependencies manually
class BooksController {
  constructor() {
    this.db = new Database();           // Creating manually
    this.logger = new Logger();         // Creating manually
  }
  
  async getBooks(req, res) {
    const books = await this.db.query('SELECT * FROM books');
    res.json(books);
  }
}
```

**With DI:**
```javascript
// Express with DI (using libraries like Awilix or InversifyJS)
class BooksController {
  constructor(database, logger) {       // Dependencies injected
    this.db = database;
    this.logger = logger;
  }
  
  async getBooks(req, res) {
    const books = await this.db.query('SELECT * FROM books');
    res.json(books);
  }
}

// Container
container.register({
  database: asClass(Database).singleton(),
  logger: asClass(Logger).singleton(),
  booksController: asClass(BooksController).scoped()
});
```

## How It Works in ASP.NET Core

### Step 1: Register Services (Program.cs)

```csharp
var builder = WebApplication.CreateBuilder(args);

// Register services with the DI container
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddControllers();

var app = builder.Build();
```

### Step 2: Inject Services (Controller)

```csharp
public class BooksController : ControllerBase
{
    private readonly IBookRepository _bookRepository;
    private readonly IMapper _mapper;
    
    // ASP.NET Core automatically injects registered services
    public BooksController(IBookRepository bookRepository, IMapper mapper)
    {
        _bookRepository = bookRepository;
        _mapper = mapper;
    }
    
    [HttpGet]
    public async Task<ActionResult> GetBooks()
    {
        // Use injected dependencies
        var books = await _bookRepository.GetAllAsync();
        var bookDtos = _mapper.Map<List<BookDto>>(books);
        return Ok(bookDtos);
    }
}
```

## Service Lifetimes

ASP.NET Core has **three service lifetimes**:

### 1. Transient (`AddTransient`)

**New instance created every time** it's requested.

```csharp
builder.Services.AddTransient<IEmailService, EmailService>();
```

**Use when:**
- Lightweight, stateless services
- Service doesn't hold state

**Example:**
```csharp
public class EmailService : IEmailService
{
    public Task SendEmailAsync(string to, string subject, string body)
    {
        // Stateless operation
        // New instance each time is fine
    }
}
```

### 2. Scoped (`AddScoped`)

**One instance per HTTP request**. Same instance throughout the request.

```csharp
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddDbContext<AppDbContext>(); // Scoped by default
```

**Use when:**
- Database operations (repositories, DbContext)
- Per-request services

**Example:**
```csharp
// Same repository instance throughout the request
public class BooksController : ControllerBase
{
    private readonly IBookRepository _repository;
    
    public BooksController(IBookRepository repository)
    {
        _repository = repository; // Same instance for this request
    }
}
```

**Visual:**
```
Request 1: New AppDbContext → New BookRepository → Controller
Request 2: New AppDbContext → New BookRepository → Controller
```

### 3. Singleton (`AddSingleton`)

**One instance for the entire application lifetime**.

```csharp
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
builder.Services.AddSingleton<ICacheService, CacheService>();
```

**Use when:**
- Configuration
- Caching
- Logging
- Thread-safe services

**Example:**
```csharp
public class CacheService : ICacheService
{
    private readonly Dictionary<string, object> _cache = new();
    
    // Same instance shared across ALL requests
    public void Set(string key, object value)
    {
        _cache[key] = value;
    }
}
```

**Visual:**
```
App Start: Create CacheService instance
Request 1: Use same CacheService
Request 2: Use same CacheService
Request 3: Use same CacheService
```

## Lifetime Comparison

| Lifetime | When Created | When Disposed | Use Case |
|----------|--------------|---------------|----------|
| **Transient** | Every time requested | After use | Lightweight, stateless |
| **Scoped** | Once per request | End of request | Repositories, DbContext |
| **Singleton** | Once at startup | App shutdown | Configuration, caching |

## Real-World Examples

### Example 1: Repository Pattern

```csharp
// Program.cs
builder.Services.AddScoped<IBookRepository, BookRepository>();

// Controller
public class BooksController : ControllerBase
{
    private readonly IBookRepository _repository;
    
    public BooksController(IBookRepository repository)
    {
        _repository = repository; // Injected automatically
    }
}
```

### Example 2: Multiple Dependencies

```csharp
// Register multiple services
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<ILoanService, LoanService>();
builder.Services.AddAutoMapper(typeof(Program));

// Inject multiple services
public class LoansController : ControllerBase
{
    private readonly IBookRepository _bookRepo;
    private readonly IMemberRepository _memberRepo;
    private readonly ILoanService _loanService;
    private readonly IMapper _mapper;
    
    // All injected automatically
    public LoansController(
        IBookRepository bookRepo,
        IMemberRepository memberRepo,
        ILoanService loanService,
        IMapper mapper)
    {
        _bookRepo = bookRepo;
        _memberRepo = memberRepo;
        _loanService = loanService;
        _mapper = mapper;
    }
}
```

### Example 3: Injecting into Repositories

```csharp
// Repository also uses DI
public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context; // Injected
    
    public BookRepository(AppDbContext context)
    {
        _context = context;
    }
}
```

## Interface vs Implementation

Always register **interface → implementation**:

```csharp
// ✅ GOOD - Register interface
builder.Services.AddScoped<IBookRepository, BookRepository>();

// Constructor uses interface
public BooksController(IBookRepository repository) // Interface
{
    _repository = repository;
}

// ❌ BAD - Register concrete class
builder.Services.AddScoped<BookRepository>();

// Constructor uses concrete class
public BooksController(BookRepository repository) // Concrete
{
    _repository = repository;
}
```

**Why use interfaces?**
- Easy to swap implementations
- Easy to mock for testing
- Loose coupling

## Testing with DI

```csharp
// Easy to mock for unit tests
[Test]
public async Task GetBooks_ReturnsAllBooks()
{
    // Arrange - create mock
    var mockRepository = new Mock<IBookRepository>();
    mockRepository
        .Setup(r => r.GetAllAsync())
        .ReturnsAsync(new List<Book> { /* test data */ });
    
    var mockMapper = new Mock<IMapper>();
    
    // Act - inject mocks
    var controller = new BooksController(
        mockRepository.Object,  // Injected mock
        mockMapper.Object       // Injected mock
    );
    
    var result = await controller.GetBooks();
    
    // Assert
    Assert.IsType<OkObjectResult>(result);
}
```

## Built-in Services

ASP.NET Core has many built-in services:

```csharp
// Configuration
public class MyService
{
    private readonly IConfiguration _config;
    
    public MyService(IConfiguration config)
    {
        _config = config;
        var connString = _config.GetConnectionString("DefaultConnection");
    }
}

// Logger
public class BookRepository
{
    private readonly ILogger<BookRepository> _logger;
    
    public BookRepository(ILogger<BookRepository> logger)
    {
        _logger = logger;
        _logger.LogInformation("Repository created");
    }
}

// HTTP Context
public class MyController : ControllerBase
{
    private readonly IHttpContextAccessor _httpContext;
    
    public MyController(IHttpContextAccessor httpContext)
    {
        _httpContext = httpContext;
    }
}
```

## Common Patterns

### Repository + Service Pattern

```csharp
// Data Access Layer (Repository)
builder.Services.AddScoped<IBookRepository, BookRepository>();

// Business Logic Layer (Service)
builder.Services.AddScoped<IBookService, BookService>();

// Service uses Repository
public class BookService : IBookService
{
    private readonly IBookRepository _repository;
    
    public BookService(IBookRepository repository)
    {
        _repository = repository;
    }
    
    public async Task<Book> CreateBookAsync(CreateBookDto dto)
    {
        // Business logic here
        var book = new Book { Title = dto.Title };
        return await _repository.AddAsync(book);
    }
}

// Controller uses Service
public class BooksController : ControllerBase
{
    private readonly IBookService _service;
    
    public BooksController(IBookService service)
    {
        _service = service;
    }
}
```

## Summary

- **Dependency Injection** = Objects receive dependencies from outside
- **Benefits**: Loose coupling, testability, maintainability
- **Lifetimes**:
  - `AddTransient` = New instance every time
  - `AddScoped` = One instance per request (use for repositories)
  - `AddSingleton` = One instance for app lifetime
- **Registration**: `builder.Services.Add...`
- **Injection**: Through constructor parameters
- **Always use interfaces** for flexibility and testing

