# DbContext - Database Context

## What is DbContext?

`DbContext` is the **main class** that coordinates Entity Framework functionality for your data model. It represents a session with the database.

## Node.js Analogy

**Sequelize:**
```javascript
const sequelize = new Sequelize('database', 'username', 'password', {
  host: 'localhost',
  dialect: 'sqlite'
});

// Access models
const books = await sequelize.models.Book.findAll();
```

**Entity Framework Core:**
```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<Book> Books { get; set; }
    public DbSet<Member> Members { get; set; }
}

// Usage
var books = await _context.Books.ToListAsync();
```

## Key Components

### 1. DbContext Class

```csharp
using Microsoft.EntityFrameworkCore;
using api.Models;

namespace api.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor - receives configuration
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options)
        {
        }
        
        // DbSet represents a table
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Review> Reviews { get; set; }
    }
}
```

### 2. DbSet<T>

`DbSet<T>` represents a **table** in the database:

```csharp
public DbSet<Book> Books { get; set; }
// Books table with Book entities
```

Usage:
```csharp
// Query the Books table
var allBooks = await _context.Books.ToListAsync();
var book = await _context.Books.FindAsync(1);
var available = await _context.Books.Where(b => b.IsAvailable).ToListAsync();
```

### 3. Configuration (Program.cs)

**Register DbContext with Dependency Injection:**

```csharp
// Program.cs
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
```

**Connection String (appsettings.json):**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=library.db"
  }
}
```

### 4. OnModelCreating - Configure Relationships

```csharp
public class AppDbContext : DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Review> Reviews { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure relationships
        modelBuilder.Entity<Review>()
            .HasOne(r => r.Book)           // Review has one Book
            .WithMany(b => b.Reviews)       // Book has many Reviews
            .HasForeignKey(r => r.BookId);  // Foreign key is BookId
            
        // Configure delete behavior
        modelBuilder.Entity<Review>()
            .HasOne(r => r.Book)
            .WithMany(b => b.Reviews)
            .OnDelete(DeleteBehavior.Cascade); // Delete reviews when book deleted
    }
}
```

## Using DbContext

### Dependency Injection

```csharp
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;
    
    // DbContext is injected automatically
    public BooksController(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<ActionResult> GetBooks()
    {
        var books = await _context.Books.ToListAsync();
        return Ok(books);
    }
}
```

### CRUD Operations

```csharp
// CREATE
var book = new Book { Title = "1984", Author = "Orwell" };
_context.Books.Add(book);
await _context.SaveChangesAsync();

// READ
var books = await _context.Books.ToListAsync();
var book = await _context.Books.FindAsync(1);

// UPDATE
book.Title = "Animal Farm";
_context.Books.Update(book);
await _context.SaveChangesAsync();

// DELETE
_context.Books.Remove(book);
await _context.SaveChangesAsync();
```

## Key Methods

| Method | Purpose | Example |
|--------|---------|---------|
| `Add()` | Add entity | `_context.Books.Add(book)` |
| `Update()` | Update entity | `_context.Books.Update(book)` |
| `Remove()` | Delete entity | `_context.Books.Remove(book)` |
| `SaveChangesAsync()` | Commit changes | `await _context.SaveChangesAsync()` |
| `FindAsync()` | Find by primary key | `await _context.Books.FindAsync(1)` |

## Database Providers

Different databases use different providers:

```csharp
// SQLite
options.UseSqlite("Data Source=library.db")

// SQL Server
options.UseSqlServer("Server=...;Database=...")

// PostgreSQL
options.UseNpgsql("Host=...;Database=...")

// MySQL
options.UseMySql("Server=...;Database=...")
```

## Summary

- **DbContext** = Database session (like Sequelize instance)
- **DbSet<T>** = Represents a table
- **OnModelCreating** = Configure relationships
- **Dependency Injection** = Automatic injection into controllers/repositories
- **SaveChangesAsync()** = Commits all changes to database

