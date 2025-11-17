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

---

## Fluent API Deep Dive

### What is Fluent API?

**Fluent API** is a method of configuring your database schema using C# code (instead of attributes/annotations). It uses method chaining for a readable, "fluent" syntax.

**Node.js Analogy (Sequelize):**
```javascript
// Sequelize model definition (similar to Fluent API)
User.hasMany(Post, {
  foreignKey: 'userId',
  onDelete: 'CASCADE'
});

Post.belongsTo(User, {
  foreignKey: 'userId'
});
```

### Three Ways to Configure EF Core

| Method | Where | When to Use |
|--------|-------|-------------|
| **Conventions** | Automatic | Simple, standard naming (`PostId` for `Post`) |
| **Data Annotations** | On model properties | Simple validations and constraints |
| **Fluent API** | In `OnModelCreating` | Complex configs, non-standard naming, full control |

### Why Use Fluent API?

1. **Non-conventional naming** - FK isn't named `{NavigationName}Id`
2. **Complex relationships** - Many-to-many with extra data
3. **Centralized configuration** - All DB config in one place
4. **Full control** - More options than Data Annotations
5. **Clean models** - No attributes cluttering your classes

### Fluent API Syntax Breakdown

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Product>()      // Start with entity
        .HasOne(p => p.Category)        // Product has ONE Category
        .WithMany(c => c.Products)      // Category has MANY Products
        .HasForeignKey(p => p.CategoryRef);  // FK is CategoryRef (not CategoryId!)
}
```

**Reading the fluent chain:**
1. `Entity<Product>()` - "I'm configuring the Product entity"
2. `.HasOne(p => p.Category)` - "Product has ONE Category navigation"
3. `.WithMany(c => c.Products)` - "That Category has MANY Products"
4. `.HasForeignKey(p => p.CategoryRef)` - "The FK column is CategoryRef"

### Common Fluent API Patterns

#### 1. One-to-Many with Non-Standard FK

```csharp
// Models
public class Category
{
    public int CategoryId { get; set; }
    public List<Product> Products { get; set; }
}

public class Product
{
    public int ProductId { get; set; }
    public int CategoryRef { get; set; }  // Non-standard name!
    public Category Category { get; set; }
}

// Configuration
modelBuilder.Entity<Product>()
    .HasOne(p => p.Category)
    .WithMany(c => c.Products)
    .HasForeignKey(p => p.CategoryRef);  // Tell EF explicitly
```

#### 2. Configure Primary Keys

```csharp
// Non-standard PK name
modelBuilder.Entity<Product>()
    .HasKey(p => p.ProductId);  // Tell EF this is the PK

// Composite primary key
modelBuilder.Entity<OrderItem>()
    .HasKey(oi => new { oi.OrderId, oi.ProductId });
```

#### 3. Configure Delete Behaviors

```csharp
modelBuilder.Entity<Review>()
    .HasOne(r => r.Book)
    .WithMany(b => b.Reviews)
    .OnDelete(DeleteBehavior.Cascade);  // Delete reviews when book deleted
```

**Delete Behavior Options:**

| Behavior | What Happens |
|----------|--------------|
| `Cascade` | Delete child when parent deleted |
| `Restrict` | Prevent deleting parent if children exist |
| `SetNull` | Set FK to null when parent deleted |
| `NoAction` | Do nothing (may cause DB errors) |

#### 4. Required vs Optional Relationships

```csharp
// Required - Product MUST have a Category
modelBuilder.Entity<Product>()
    .HasOne(p => p.Category)
    .WithMany(c => c.Products)
    .IsRequired();

// Optional - Product can exist without Category
modelBuilder.Entity<Product>()
    .HasOne(p => p.Category)
    .WithMany(c => c.Products)
    .IsRequired(false);
```

#### 5. Configure Properties

```csharp
modelBuilder.Entity<Product>()
    .Property(p => p.Name)
    .IsRequired()                    // NOT NULL
    .HasMaxLength(200);              // VARCHAR(200)

modelBuilder.Entity<Product>()
    .Property(p => p.Price)
    .HasPrecision(18, 2);           // DECIMAL(18,2)
```

#### 6. Indexes

```csharp
// Create index for faster queries
modelBuilder.Entity<Product>()
    .HasIndex(p => p.Name);

// Unique index
modelBuilder.Entity<User>()
    .HasIndex(u => u.Email)
    .IsUnique();
```

### Convention vs Fluent API Examples

#### Example 1: Standard Naming (Convention Works)

```csharp
// Models - EF auto-detects everything!
public class Post
{
    public int Id { get; set; }
    public List<Comment> Comments { get; set; }
}

public class Comment
{
    public int Id { get; set; }
    public int PostId { get; set; }  // Convention: {NavigationName}Id
    public Post Post { get; set; }
}

// No Fluent API needed! EF figures it out.
```

#### Example 2: Non-Standard Naming (Fluent API Required)

```csharp
// Models - EF can't auto-detect
public class Post
{
    public int PostIdentifier { get; set; }  // Not "Id"!
    public List<Comment> Comments { get; set; }
}

public class Comment
{
    public int CommentIdentifier { get; set; }  // Not "Id"!
    public int ParentPostId { get; set; }       // Not "PostId"!
    public Post Post { get; set; }
}

// Fluent API REQUIRED
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Configure PKs
    modelBuilder.Entity<Post>()
        .HasKey(p => p.PostIdentifier);
    
    modelBuilder.Entity<Comment>()
        .HasKey(c => c.CommentIdentifier);
    
    // Configure relationship
    modelBuilder.Entity<Comment>()
        .HasOne(c => c.Post)
        .WithMany(p => p.Comments)
        .HasForeignKey(c => c.ParentPostId);
}
```

### Relationship Patterns Cheat Sheet

| Pattern | From Side | To Side | Example |
|---------|-----------|---------|---------|
| **One-to-Many** | `.HasOne()` → `.WithMany()` | Category → Products |
| **Many-to-One** | `.HasMany()` → `.WithOne()` | Products → Category |
| **One-to-One** | `.HasOne()` → `.WithOne()` | User → Profile |
| **Many-to-Many** | `.HasMany()` → `.WithMany()` | Students ↔ Courses |

### Complete Real Example

```csharp
public class AppDbContext : DbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure Product-Category relationship
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)              // Product has ONE Category
            .WithMany(c => c.Products)            // Category has MANY Products
            .HasForeignKey(p => p.CategoryRef)    // FK is CategoryRef
            .OnDelete(DeleteBehavior.Cascade);    // Delete products when category deleted
        
        // Configure Product properties
        modelBuilder.Entity<Product>()
            .Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);                 // Money format
        
        // Configure indexes
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Name);               // Speed up searches by name
        
        // Configure Category
        modelBuilder.Entity<Category>()
            .Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(50);
    }
}
```

### When to Use What?

**Use Conventions when:**
- ✅ Standard naming (`Id`, `PostId`, etc.)
- ✅ Simple relationships
- ✅ Default behaviors work

**Use Data Annotations when:**
- ✅ Simple validation (`[Required]`, `[MaxLength]`)
- ✅ Display attributes
- ✅ Single property constraints

**Use Fluent API when:**
- ✅ Non-standard naming
- ✅ Complex relationships
- ✅ Delete behaviors
- ✅ Composite keys
- ✅ Indexes
- ✅ You want clean model classes
- ✅ You need full control

### Common Mistakes & Fixes

❌ **Mistake 1: Forgetting IsRequired()**
```csharp
public int CategoryRef { get; set; }  // Can be 0!
```

✅ **Fix:**
```csharp
modelBuilder.Entity<Product>()
    .HasOne(p => p.Category)
    .WithMany(c => c.Products)
    .IsRequired();  // CategoryRef cannot be null/0
```

❌ **Mistake 2: Configuring Both Sides**
```csharp
// DON'T configure from both entities!
modelBuilder.Entity<Product>()...
modelBuilder.Entity<Category>()...  // Configure from ONE side only
```

✅ **Fix:** Configure from the "many" side (Product has one Category)

❌ **Mistake 3: Wrong Order**
```csharp
.WithMany(c => c.Products)    // Wrong order!
.HasOne(p => p.Category)
```

✅ **Fix:** Always `HasOne/HasMany` first, then `WithOne/WithMany`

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

