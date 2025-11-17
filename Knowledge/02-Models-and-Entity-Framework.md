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

---

## Lessons Learned: Navigation Properties Deep Dive

### The Key Truth: Navigation Properties Are NOT Database Columns!

```csharp
public class Post
{
    public int Id { get; set; }              // ✅ Database column
    public string Title { get; set; }        // ✅ Database column
    public List<Comment> Comments { get; set; }  // ❌ NOT a database column!
}

public class Comment
{
    public int Id { get; set; }              // ✅ Database column
    public int PostId { get; set; }          // ✅ Database column (Foreign Key)
    public string Text { get; set; }         // ✅ Database column
    public Post Post { get; set; }           // ❌ NOT a database column!
}
```

### What's Actually in the Database

**Posts Table:**
```
┌────┬─────────┬──────────┐
│ Id │  Title  │ Content  │
├────┼─────────┼──────────┤
│ 1  │ "Hello" │ "..."    │
└────┴─────────┴──────────┘
```

**Comments Table:**
```
┌────┬────────┬──────────┐
│ Id │ PostId │   Text   │  ← PostId is the Foreign Key
├────┼────────┼──────────┤
│ 1  │   1    │ "Nice!"  │
│ 2  │   1    │ "Great!" │
└────┴────────┴──────────┘
```

### Foreign Key vs Navigation Property

| Property | Purpose | In Database? | Example |
|----------|---------|--------------|---------|
| `public int PostId` | Store the relationship | ✅ Yes (column) | Stores `1`, `2`, etc. |
| `public Post Post` | Navigate to related object | ❌ No (C# helper) | Used with `.Include()` |

### The `.Include()` Mystery Solved

**WITHOUT `.Include()`:**
```csharp
var post = await _context.Posts.FirstOrDefaultAsync();
// SQL: SELECT * FROM Posts
// Result: post.Comments = [] (empty list!)
```

**WITH `.Include()`:**
```csharp
var post = await _context.Posts
    .Include(p => p.Comments)
    .FirstOrDefaultAsync();
    
// SQL: SELECT * FROM Posts p 
//      LEFT JOIN Comments c ON p.Id = c.PostId
// Result: post.Comments = [Comment1, Comment2, ...] (populated!)
```

**Key Insight:** Navigation properties are **lazy** by default. Without `.Include()`, they stay empty even if data exists in the database!

### How EF Core Discovers Foreign Keys (Convention over Configuration)

EF Core automatically detects relationships by following naming patterns:

```csharp
public class Comment
{
    public int PostId { get; set; }    // ← EF sees "PostId"
    public Post Post { get; set; }     // ← EF sees "Post" navigation
}
// EF's Logic: "PostId must be the FK for Post navigation!"
```

**Convention Pattern:** `{NavigationPropertyName}Id`
- `PostId` → FK for `Post`
- `BookId` → FK for `Book`
- `MemberId` → FK for `Member`

### The Circular Reference Problem

**❌ DON'T DO THIS:**
```csharp
[HttpPost("seed")]
public async Task<IActionResult> CreatePost()
{
    var post = new Post { Title = "Hello" };
    _context.Posts.Add(post);
    await _context.SaveChangesAsync();
    
    return Ok(post);  // 💥 BOOM! Circular reference error!
}
```

**Why it fails:**
```
Post → Comments → Post → Comments → Post → Comments → ∞
```

JSON serializer tries to serialize:
1. Post object
2. Its Comments navigation property
3. Each Comment's Post navigation property
4. That Post's Comments again...
5. **INFINITE LOOP!** 💥

**✅ DO THIS INSTEAD:**
```csharp
return Ok(new {
    postId = post.Id,
    title = post.Title,
    commentsCount = post.Comments.Count
    // Don't include the full navigation properties!
});
```

### The Three Layers of Truth

| Layer | What You See | Reality |
|-------|-------------|---------|
| **Database** | `Posts` table with `Id`, `Title` columns<br>`Comments` table with `Id`, `PostId`, `Text` columns | Foreign keys connect tables |
| **C# Models** | `Post` class with `Comments` navigation<br>`Comment` class with `Post` navigation | Navigation properties are C# helpers |
| **Runtime (no .Include)** | `post.Comments = []` (empty) | Not loaded from database |
| **Runtime (with .Include)** | `post.Comments = [...]` (populated) | EF runs JOIN query |

### Practical Rules to Remember

1. **Foreign Keys are real** → They exist as columns in the database
2. **Navigation Properties are virtual** → They don't exist in the database
3. **Always use `.Include()`** → To load related data via navigation properties
4. **Never return raw entities** → Use DTOs/anonymous objects to avoid circular references
5. **EF follows conventions** → Name your FKs as `{NavigationName}Id` for automatic discovery

### When to Use What

```csharp
// ✅ Access FK directly (always works, no .Include needed)
var postId = comment.PostId;  // Just a number from the database

// ❌ Access navigation without .Include (will be null/empty)
var title = comment.Post.Title;  // 💥 NullReferenceException!

// ✅ Access navigation with .Include (works!)
var comment = await _context.Comments
    .Include(c => c.Post)
    .FirstOrDefaultAsync();
var title = comment.Post.Title;  // ✅ Works!
```

