# Models and Entity Framework Core

## What are Models?

Models are **C# classes that represent database tables**. Each property in the class represents a column in the table.

## Node.js Analogy

**Mongoose (MongoDB):**
```javascript
const bookSchema = new mongoose.Schema({
  title: String,
  author: String,
  isbn: String,
  isAvailable: Boolean
});

const Book = mongoose.model('Book', bookSchema);
```

**Sequelize (SQL):**
```javascript
const Book = sequelize.define('Book', {
  title: DataTypes.STRING,
  author: DataTypes.STRING,
  isbn: DataTypes.STRING,
  isAvailable: DataTypes.BOOLEAN
});
```

**Entity Framework Core (C#):**
```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
}
```

## Key Concepts

### 1. Properties

```csharp
public class Book
{
    // Primary key (auto-increment)
    public int Id { get; set; }
    
    // String property with default value
    public string Title { get; set; } = string.Empty;
    
    // Boolean with default
    public bool IsAvailable { get; set; } = true;
    
    // DateTime with default to now
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    // Nullable property (can be null)
    public DateTime? ReturnDate { get; set; }
}
```

### 2. Data Annotations (Validation)

```csharp
using System.ComponentModel.DataAnnotations;

public class Book
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [RegularExpression(@"^\d{10}(\d{3})?$", ErrorMessage = "ISBN must be 10 or 13 digits")]
    public string ISBN { get; set; } = string.Empty;
    
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
    public int Rating { get; set; }
}
```

### 3. Navigation Properties (Relationships)

```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    
    // One-to-Many: One Book has Many Reviews
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

public class Review
{
    public int Id { get; set; }
    public int BookId { get; set; }  // Foreign key
    
    // Navigation property
    public Book Book { get; set; } = null!;
}
```

## What is Entity Framework Core?

**EF Core** is an ORM (Object-Relational Mapper) that:
- Converts C# objects to SQL queries
- Maps database tables to C# classes
- Handles CRUD operations

**Node.js equivalent:** Sequelize, TypeORM, Prisma

## How It Works

```csharp
// C# Code
var books = await _context.Books.Where(b => b.IsAvailable).ToListAsync();

// EF Core generates SQL
// SELECT * FROM Books WHERE IsAvailable = 1
```

## Common Data Types

| C# Type | SQL Type | JavaScript Equivalent |
|---------|----------|----------------------|
| `int` | INTEGER | `number` |
| `string` | TEXT/VARCHAR | `string` |
| `bool` | BOOLEAN | `boolean` |
| `DateTime` | DATETIME | `Date` |
| `decimal` | DECIMAL | `number` |
| `float/double` | FLOAT | `number` |

## Nullable vs Non-Nullable

```csharp
// Non-nullable (required)
public string Name { get; set; } = string.Empty;

// Nullable (optional) - notice the ?
public DateTime? ReturnDate { get; set; }
public string? Comment { get; set; }
```

## Summary

- **Models** = Database tables as C# classes
- **Properties** = Table columns
- **Data Annotations** = Validation rules
- **Navigation Properties** = Relationships between tables
- **EF Core** = ORM that translates C# to SQL

