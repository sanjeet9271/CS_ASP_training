# Sorting - Ordering Query Results

## What is Sorting?

Sorting is **arranging query results in a specific order** (ascending or descending) based on one or more columns.

## Why Database Sorting Matters

```csharp
// ❌ BAD - Application sorts (slow)
var books = await _context.Books.ToListAsync();  // Get all books
var sorted = books.OrderBy(b => b.Title).ToList();  // Sort in memory

// ✅ GOOD - Database sorts (fast)
var books = await _context.Books
    .OrderBy(b => b.Title)
    .ToListAsync();  // Database returns sorted data
```

**Benefit:** Database engines are optimized for sorting large datasets.

## Node.js Analogy

**Sequelize:**
```javascript
// Ascending
const books = await Book.findAll({
  order: [['title', 'ASC']]
});

// Descending
const books = await Book.findAll({
  order: [['author', 'DESC']]
});

// Multiple columns
const books = await Book.findAll({
  order: [
    ['author', 'ASC'],
    ['title', 'DESC']
  ]
});
```

**Entity Framework Core:**
```csharp
// Ascending
var books = await _context.Books
    .OrderBy(b => b.Title)
    .ToListAsync();

// Descending
var books = await _context.Books
    .OrderByDescending(b => b.Author)
    .ToListAsync();

// Multiple columns
var books = await _context.Books
    .OrderBy(b => b.Author)
    .ThenByDescending(b => b.Title)
    .ToListAsync();
```

## Basic Sorting

### OrderBy - Ascending

```csharp
// Sort by title A→Z
var books = await _context.Books
    .OrderBy(b => b.Title)
    .ToListAsync();
```

**SQL:** `ORDER BY Title ASC`

### OrderByDescending - Descending

```csharp
// Sort by title Z→A
var books = await _context.Books
    .OrderByDescending(b => b.Title)
    .ToListAsync();
```

**SQL:** `ORDER BY Title DESC`

### Multiple Sort Columns

```csharp
// Sort by Author, then by Title within each author
var books = await _context.Books
    .OrderBy(b => b.Author)
    .ThenBy(b => b.Title)
    .ToListAsync();

// Sort by Author desc, then Title asc
var books = await _context.Books
    .OrderByDescending(b => b.Author)
    .ThenBy(b => b.Title)
    .ToListAsync();
```

**SQL:** `ORDER BY Author DESC, Title ASC`

## Dynamic Sorting with Query Parameters

### QueryObject

```csharp
// Helpers/QueryObject.cs
public class QueryObject
{
    // Filtering
    public string? Title { get; set; }
    public string? Author { get; set; }
    public bool? IsAvailable { get; set; }
    
    // Sorting
    public string? SortBy { get; set; }        // "Title", "Author", "ISBN"
    public bool IsDescending { get; set; } = false;  // Default: Ascending
    
    // Pagination
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
```

### Controller

```csharp
// GET: /api/books?sortBy=Title&isDescending=false
[HttpGet]
public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks([FromQuery] QueryObject query)
{
    var books = await _bookRepository.GetAllAsync(query);
    var bookDtos = _mapper.Map<List<BookDto>>(books);
    return Ok(bookDtos);
}
```

### Repository Implementation

```csharp
public async Task<IEnumerable<Book>> GetAllAsync(QueryObject query)
{
    // Build query
    var books = _dbSet.AsQueryable();
    
    // === FILTERING ===
    books = books.Where(b => !b.IsDeleted);
    
    if (!string.IsNullOrWhiteSpace(query.Title))
    {
        books = books.Where(b => b.Title.Contains(query.Title));
    }
    
    // === SORTING ===
    if (!string.IsNullOrWhiteSpace(query.SortBy))
    {
        // Sort by Title
        if (query.SortBy.Equals("Title", StringComparison.OrdinalIgnoreCase))
        {
            books = query.IsDescending
                ? books.OrderByDescending(b => b.Title)
                : books.OrderBy(b => b.Title);
        }
        
        // Sort by Author
        else if (query.SortBy.Equals("Author", StringComparison.OrdinalIgnoreCase))
        {
            books = query.IsDescending
                ? books.OrderByDescending(b => b.Author)
                : books.OrderBy(b => b.Author);
        }
        
        // Sort by ISBN
        else if (query.SortBy.Equals("ISBN", StringComparison.OrdinalIgnoreCase))
        {
            books = query.IsDescending
                ? books.OrderByDescending(b => b.ISBN)
                : books.OrderBy(b => b.ISBN);
        }
    }
    else
    {
        // Default sort (if no sortBy provided)
        books = books.OrderBy(b => b.Id);
    }
    
    // === PAGINATION ===
    var skipNumber = (query.PageNumber - 1) * query.PageSize;
    books = books.Skip(skipNumber).Take(query.PageSize);
    
    // Execute
    return await books.ToListAsync();
}
```

## Understanding the Ternary Operator

```csharp
books = query.IsDescending
    ? books.OrderByDescending(b => b.Title)  // If IsDescending is true
    : books.OrderBy(b => b.Title);           // If IsDescending is false
```

**This is shorthand for:**
```csharp
if (query.IsDescending)
{
    books = books.OrderByDescending(b => b.Title);
}
else
{
    books = books.OrderBy(b => b.Title);
}
```

## StringComparison.OrdinalIgnoreCase

```csharp
query.SortBy.Equals("Title", StringComparison.OrdinalIgnoreCase)
```

**What it does:**
- **Case-insensitive comparison**: "title", "Title", "TITLE" all match
- **Ordinal**: Fast byte-by-byte comparison
- **Works for**: English and most languages

**Alternative (for special Unicode):**
```csharp
query.SortBy.Equals("Title", StringComparison.InvariantCultureIgnoreCase)
// Use for exotic characters (tildes, accents, etc.)
```

## Testing Examples

```
# Sort by title ascending
GET /api/books?sortBy=Title&isDescending=false

# Sort by author descending
GET /api/books?sortBy=Author&isDescending=true

# Filter + Sort
GET /api/books?author=Rowling&sortBy=Title&isDescending=false

# Filter + Sort + Page
GET /api/books?isAvailable=true&sortBy=Title&pageNumber=1&pageSize=10
```

## SQL Generated

### Example 1: Sort by Title Ascending
**Request:** `GET /api/books?sortBy=Title&isDescending=false`

**SQL:**
```sql
SELECT * FROM Books
WHERE IsDeleted = 0
ORDER BY Title ASC
LIMIT 20 OFFSET 0
```

### Example 2: Sort by Author Descending
**Request:** `GET /api/books?sortBy=Author&isDescending=true`

**SQL:**
```sql
SELECT * FROM Books
WHERE IsDeleted = 0
ORDER BY Author DESC
LIMIT 20 OFFSET 0
```

### Example 3: Filter + Sort
**Request:** `GET /api/books?author=Rowling&sortBy=Title&isDescending=false`

**SQL:**
```sql
SELECT * FROM Books
WHERE IsDeleted = 0
  AND Author LIKE '%Rowling%'
ORDER BY Title ASC
LIMIT 20 OFFSET 0
```

## Advanced Sorting

### Sorting by Related Data

```csharp
// Sort by review count
books = books.OrderByDescending(b => b.Reviews.Count());

// Sort by average rating
books = books.OrderByDescending(b => b.Reviews.Average(r => (double?)r.Rating) ?? 0);

// Sort by latest loan date
books = books.OrderByDescending(b => b.Loans.Max(l => (DateTime?)l.LoanDate));
```

### Custom Sort Logic

```csharp
// Sort: Available books first, then by title
books = books
    .OrderByDescending(b => b.IsAvailable)
    .ThenBy(b => b.Title);
```

**SQL:** `ORDER BY IsAvailable DESC, Title ASC`

### Enum-Based Sorting

```csharp
public enum SortOrder
{
    TitleAsc,
    TitleDesc,
    AuthorAsc,
    AuthorDesc,
    RatingDesc
}

public class QueryObject
{
    public SortOrder? SortBy { get; set; }
}

// In repository
switch (query.SortBy)
{
    case SortOrder.TitleAsc:
        books = books.OrderBy(b => b.Title);
        break;
    case SortOrder.TitleDesc:
        books = books.OrderByDescending(b => b.Title);
        break;
    case SortOrder.AuthorAsc:
        books = books.OrderBy(b => b.Author);
        break;
    case SortOrder.AuthorDesc:
        books = books.OrderByDescending(b => b.Author);
        break;
    case SortOrder.RatingDesc:
        books = books.OrderByDescending(b => b.Reviews.Average(r => (double?)r.Rating) ?? 0);
        break;
    default:
        books = books.OrderBy(b => b.Id);
        break;
}
```

## Order of Operations

**Correct order for optimal performance:**

```csharp
var query = _dbSet.AsQueryable();

// 1. FILTER first (reduce dataset)
query = query.Where(b => !b.IsDeleted);
query = query.Where(b => b.IsAvailable);

// 2. SORT next (on filtered data)
query = query.OrderBy(b => b.Title);

// 3. PAGINATE last (on filtered + sorted data)
query = query.Skip(10).Take(5);

// 4. EXECUTE
return await query.ToListAsync();
```

**Why this order?**
1. **Filter** → Fewer rows to sort
2. **Sort** → Sorted data ready for pagination
3. **Paginate** → Get only the page needed
4. **Execute** → Database does everything in one optimized query

## Sorting + Pagination Example

```csharp
// Request: Page 2, 5 books per page, sorted by title
GET /api/books?sortBy=Title&pageNumber=2&pageSize=5

// Database: 20 books total, after filtering

Step 1: Filter → 20 books
Step 2: Sort → Books sorted A-Z
Step 3: Skip(5) → Skip first 5 books (page 1)
Step 4: Take(5) → Take next 5 books (page 2)
Step 5: Return → Books 6-10
```

## Common Patterns

### Pattern 1: Default Sort

```csharp
// Always have a default sort order
if (string.IsNullOrWhiteSpace(query.SortBy))
{
    books = books.OrderBy(b => b.Title);  // Default to title
}
```

### Pattern 2: Multiple Sort Options

```csharp
switch (query.SortBy?.ToLower())
{
    case "title":
        books = query.IsDescending 
            ? books.OrderByDescending(b => b.Title)
            : books.OrderBy(b => b.Title);
        break;
    
    case "author":
        books = query.IsDescending 
            ? books.OrderByDescending(b => b.Author)
            : books.OrderBy(b => b.Author);
        break;
    
    case "rating":
        books = query.IsDescending 
            ? books.OrderByDescending(b => b.Reviews.Average(r => (double?)r.Rating) ?? 0)
            : books.OrderBy(b => b.Reviews.Average(r => (double?)r.Rating) ?? 0);
        break;
    
    default:
        books = books.OrderBy(b => b.Id);
        break;
}
```

### Pattern 3: Reusable Sort Helper

```csharp
private IQueryable<Book> ApplySorting(IQueryable<Book> query, string? sortBy, bool isDescending)
{
    if (string.IsNullOrWhiteSpace(sortBy))
        return query.OrderBy(b => b.Id);
    
    return sortBy.ToLower() switch
    {
        "title" => isDescending ? query.OrderByDescending(b => b.Title) : query.OrderBy(b => b.Title),
        "author" => isDescending ? query.OrderByDescending(b => b.Author) : query.OrderBy(b => b.Author),
        "isbn" => isDescending ? query.OrderByDescending(b => b.ISBN) : query.OrderBy(b => b.ISBN),
        _ => query.OrderBy(b => b.Id)
    };
}

// Usage
books = ApplySorting(books, query.SortBy, query.IsDescending);
```

## Best Practices

### 1. Always Provide Default Sort

```csharp
// ✅ GOOD - has default
if (string.IsNullOrWhiteSpace(query.SortBy))
{
    books = books.OrderBy(b => b.Id);
}

// ❌ BAD - no default, results order is unpredictable
```

### 2. Sort Before Pagination

```csharp
// ✅ GOOD - sort then paginate
books = books.OrderBy(b => b.Title);
books = books.Skip(10).Take(5);

// ❌ BAD - paginate then sort (sorts only the page!)
books = books.Skip(10).Take(5);
books = books.OrderBy(b => b.Title);
```

### 3. Use Indexes for Sorted Columns

In production, add database indexes on frequently sorted columns:

```sql
CREATE INDEX idx_books_title ON Books(Title);
CREATE INDEX idx_books_author ON Books(Author);
```

### 4. Case-Insensitive Column Names

```csharp
// ✅ GOOD - case insensitive
query.SortBy.Equals("Title", StringComparison.OrdinalIgnoreCase)

// ❌ BAD - case sensitive
query.SortBy == "Title"  // Won't match "title" or "TITLE"
```

## Common Mistakes

### Mistake 1: Sorting After ToList()

```csharp
// ❌ BAD - sorts in memory
var books = await _context.Books.ToListAsync();
books = books.OrderBy(b => b.Title).ToList();

// ✅ GOOD - database sorts
var books = await _context.Books
    .OrderBy(b => b.Title)
    .ToListAsync();
```

### Mistake 2: Using OrderBy Multiple Times

```csharp
// ❌ BAD - second OrderBy replaces first
books = books.OrderBy(b => b.Author);
books = books.OrderBy(b => b.Title);  // Author sort lost!

// ✅ GOOD - use ThenBy for secondary sort
books = books.OrderBy(b => b.Author).ThenBy(b => b.Title);
```

### Mistake 3: Forgetting Nullable Averages

```csharp
// ❌ BAD - throws exception if no reviews
books = books.OrderByDescending(b => b.Reviews.Average(r => r.Rating));

// ✅ GOOD - handles empty reviews
books = books.OrderByDescending(b => b.Reviews.Average(r => (double?)r.Rating) ?? 0);
```

## Summary

- **Sorting** = Ordering results by specific columns
- **OrderBy()** = Ascending sort (A→Z, 1→9)
- **OrderByDescending()** = Descending sort (Z→A, 9→1)
- **ThenBy()** = Secondary sort column
- **Dynamic sorting** = Use query parameters with string comparison
- **Ternary operator** = `condition ? true : false`
- **Order matters**: Filter → Sort → Paginate → Execute
- **Database sorting** = Much faster than application sorting
- **Always have default** = Consistent results


