# Navigation Properties and Relationships

## What are Navigation Properties?

Navigation properties are **properties in your models that represent relationships** with other models. They allow you to navigate between related entities.

## Node.js Analogy

**Sequelize:**
```javascript
// Book model
const Book = sequelize.define('Book', {
  title: DataTypes.STRING
});

// Review model
const Review = sequelize.define('Review', {
  rating: DataTypes.INTEGER
});

// Define relationship
Book.hasMany(Review);
Review.belongsTo(Book);

// Usage
const book = await Book.findByPk(1, {
  include: [Review]  // Load reviews with book
});
console.log(book.reviews); // Access related reviews
```

**Entity Framework Core:**
```csharp
// Book model
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    
    // Navigation property
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

// Review model
public class Review
{
    public int Id { get; set; }
    public int BookId { get; set; }  // Foreign key
    public int Rating { get; set; }
    
    // Navigation property
    public Book Book { get; set; } = null!;
}

// Usage
var book = await _context.Books
    .Include(b => b.Reviews)  // Load reviews with book
    .FirstOrDefaultAsync(b => b.Id == 1);
Console.WriteLine(book.Reviews.Count); // Access related reviews
```

## Types of Relationships

### 1. One-to-Many

**Example:** One Book has Many Reviews

```csharp
// Parent (One side)
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    
    // Collection navigation property
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

// Child (Many side)
public class Review
{
    public int Id { get; set; }
    public int Rating { get; set; }
    
    // Foreign key
    public int BookId { get; set; }
    
    // Reference navigation property
    public Book Book { get; set; } = null!;
}
```

**Database:**
```sql
CREATE TABLE Books (
    Id INTEGER PRIMARY KEY,
    Title TEXT
);

CREATE TABLE Reviews (
    Id INTEGER PRIMARY KEY,
    Rating INTEGER,
    BookId INTEGER,
    FOREIGN KEY (BookId) REFERENCES Books(Id)
);
```

### 2. Many-to-One

Same as One-to-Many, just viewed from the other direction.

```csharp
// Many Reviews belong to One Book
public class Review
{
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;  // Many-to-One
}
```

### 3. Many-to-Many

**Example:** Books and Authors (a book can have multiple authors, an author can write multiple books)

```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    
    // Many-to-Many
    public ICollection<Author> Authors { get; set; } = new List<Author>();
}

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    // Many-to-Many
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
```

**EF Core automatically creates join table:**
```sql
CREATE TABLE BookAuthor (
    BooksId INTEGER,
    AuthorsId INTEGER,
    PRIMARY KEY (BooksId, AuthorsId),
    FOREIGN KEY (BooksId) REFERENCES Books(Id),
    FOREIGN KEY (AuthorsId) REFERENCES Authors(Id)
);
```

### 4. One-to-One

**Example:** User and UserProfile

```csharp
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    
    // One-to-One
    public UserProfile Profile { get; set; } = null!;
}

public class UserProfile
{
    public int Id { get; set; }
    public int UserId { get; set; }  // Foreign key
    public string Bio { get; set; } = string.Empty;
    
    // One-to-One
    public User User { get; set; } = null!;
}
```

## Configuring Relationships

### Using Data Annotations

```csharp
using System.ComponentModel.DataAnnotations.Schema;

public class Review
{
    public int Id { get; set; }
    
    [ForeignKey("Book")]
    public int BookId { get; set; }
    
    public Book Book { get; set; } = null!;
}
```

### Using Fluent API (Recommended)

```csharp
public class AppDbContext : DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Review> Reviews { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure One-to-Many relationship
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

## Delete Behaviors

```csharp
// Cascade - Delete reviews when book is deleted
.OnDelete(DeleteBehavior.Cascade)

// Restrict - Prevent deleting book if it has reviews
.OnDelete(DeleteBehavior.Restrict)

// SetNull - Set BookId to null when book is deleted
.OnDelete(DeleteBehavior.SetNull)

// NoAction - Do nothing (may cause errors)
.OnDelete(DeleteBehavior.NoAction)
```

## Complete Example: Library System

```csharp
// Book.cs
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } = false;
    
    // Navigation properties
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}

// Member.cs
public class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } = false;
    
    // Navigation properties
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}

// Review.cs
public class Review
{
    public int Id { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    
    // Foreign keys
    public int BookId { get; set; }
    public int MemberId { get; set; }
    
    // Navigation properties
    public Book Book { get; set; } = null!;
    public Member Member { get; set; } = null!;
}

// Loan.cs
public class Loan
{
    public int Id { get; set; }
    public DateTime LoanDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    
    // Foreign keys
    public int BookId { get; set; }
    public int MemberId { get; set; }
    
    // Navigation properties
    public Book Book { get; set; } = null!;
    public Member Member { get; set; } = null!;
}

// DbContext configuration
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Book-Review relationship
    modelBuilder.Entity<Review>()
        .HasOne(r => r.Book)
        .WithMany(b => b.Reviews)
        .HasForeignKey(r => r.BookId);
    
    // Member-Review relationship
    modelBuilder.Entity<Review>()
        .HasOne(r => r.Member)
        .WithMany(m => m.Reviews)
        .HasForeignKey(r => r.MemberId);
    
    // Book-Loan relationship
    modelBuilder.Entity<Loan>()
        .HasOne(l => l.Book)
        .WithMany(b => b.Loans)
        .HasForeignKey(l => l.BookId);
    
    // Member-Loan relationship
    modelBuilder.Entity<Loan>()
        .HasOne(l => l.Member)
        .WithMany(m => m.Loans)
        .HasForeignKey(l => l.MemberId);
}
```

## Understanding `= null!`

```csharp
public Book Book { get; set; } = null!;
```

**What does this mean?**
- `null!` tells the compiler: "I know this might be null, but trust me, it won't be"
- Used for navigation properties that EF Core will populate
- Avoids nullable reference warnings

**Alternative:**
```csharp
public Book? Book { get; set; }  // Nullable
// OR
public Book Book { get; set; } = default!; // Same as null!
```

## Using Navigation Properties

### Accessing Related Data

```csharp
// Load book with reviews
var book = await _context.Books
    .Include(b => b.Reviews)  // MUST use Include()
    .FirstOrDefaultAsync(b => b.Id == 1);

// Now can access reviews
foreach (var review in book.Reviews)
{
    Console.WriteLine($"Rating: {review.Rating}");
}

// Without Include() - reviews will be empty!
var book2 = await _context.Books.FirstOrDefaultAsync(b => b.Id == 1);
// book2.Reviews is empty (not loaded)
```

### Nested Navigation

```csharp
// Load book → reviews → member
var book = await _context.Books
    .Include(b => b.Reviews)
        .ThenInclude(r => r.Member)  // Nested include
    .FirstOrDefaultAsync(b => b.Id == 1);

// Access nested data
foreach (var review in book.Reviews)
{
    Console.WriteLine($"Review by {review.Member.Name}: {review.Rating}/5");
}
```

## Common Patterns

### Pattern 1: Checking Related Data

```csharp
// Check if book has reviews
var book = await _context.Books
    .Include(b => b.Reviews)
    .FirstOrDefaultAsync(b => b.Id == 1);

if (book.Reviews.Any())
{
    var avgRating = book.Reviews.Average(r => r.Rating);
}
```

### Pattern 2: Filtering Related Data

```csharp
// Only load high-rated reviews
var book = await _context.Books
    .Include(b => b.Reviews.Where(r => r.Rating >= 4))
    .FirstOrDefaultAsync(b => b.Id == 1);
```

### Pattern 3: Counting Related Data

```csharp
// Get book with review count (without loading reviews)
var booksWithCounts = await _context.Books
    .Select(b => new
    {
        b.Id,
        b.Title,
        ReviewCount = b.Reviews.Count()
    })
    .ToListAsync();
```

## Summary

- **Navigation Properties** = Properties that represent relationships
- **Foreign Key** = Column that references another table's primary key
- **One-to-Many** = Most common (e.g., Book has many Reviews)
- **Configure** = Use Fluent API in `OnModelCreating()`
- **`= null!`** = Tells compiler property will be populated by EF Core
- **Must use `Include()`** = To load related data (covered in next topic)
- **Delete Behaviors** = Control what happens when parent is deleted


