# Filtering - Searching and Filtering Data

## What is Filtering?

Filtering is **narrowing down query results** based on specific criteria. Instead of getting all records, you get only the ones that match your conditions.

## Why Filtering Matters

```csharp
// Without filtering - inefficient
var allBooks = await _context.Books.ToListAsync();  // 10,000 books
var harryPotterBooks = allBooks
    .Where(b => b.Title.Contains("Harry Potter"))
    .ToList();  // Filter 10,000 in memory

// With filtering - efficient
var harryPotterBooks = await _context.Books
    .Where(b => b.Title.Contains("Harry Potter"))
    .ToListAsync();  // Database returns only matches
```

**Benefit:** Database does the work, not your application.

## Node.js Analogy

**Sequelize:**
```javascript
// Filter by title
const books = await Book.findAll({
  where: {
    title: { [Op.like]: '%Harry%' },
    isAvailable: true
  }
});

// Dynamic filtering
const where = {};
if (titleFilter) where.title = { [Op.like]: `%${titleFilter}%` };
if (authorFilter) where.author = { [Op.like]: `%${authorFilter}%` };

const books = await Book.findAll({ where });
```

**Entity Framework Core:**
```csharp
// Filter by title
var books = await _context.Books
    .Where(b => b.Title.Contains("Harry") && b.IsAvailable)
    .ToListAsync();

// Dynamic filtering
var query = _context.Books.AsQueryable();
if (!string.IsNullOrEmpty(titleFilter))
    query = query.Where(b => b.Title.Contains(titleFilter));
if (!string.IsNullOrEmpty(authorFilter))
    query = query.Where(b => b.Author.Contains(authorFilter));

var books = await query.ToListAsync();
```

## Query Parameters

### Using Query Strings

```
GET /api/books?title=Harry&author=Rowling&isAvailable=true
```

Query parameters allow users to filter results through the URL.

### Controller Implementation

```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks(
    [FromQuery] string? title,
    [FromQuery] string? author,
    [FromQuery] bool? isAvailable)
{
    var query = _context.Books.AsQueryable();
    
    if (!string.IsNullOrWhiteSpace(title))
    {
        query = query.Where(b => b.Title.Contains(title));
    }
    
    if (!string.IsNullOrWhiteSpace(author))
    {
        query = query.Where(b => b.Author.Contains(author));
    }
    
    if (isAvailable.HasValue)
    {
        query = query.Where(b => b.IsAvailable == isAvailable.Value);
    }
    
    var books = await query.ToListAsync();
    var bookDtos = _mapper.Map<List<BookDto>>(books);
    
    return Ok(bookDtos);
}
```

## Query Object Pattern

Instead of many parameters, use a single object:

### Step 1: Create QueryObject

```csharp
// Helpers/QueryObject.cs
namespace api.Helpers
{
    public class QueryObject
    {
        // Filtering properties
        public string? Title { get; set; } = null;
        public string? Author { get; set; } = null;
        public string? ISBN { get; set; } = null;
        public bool? IsAvailable { get; set; } = null;
        
        // Sorting properties
        public string? SortBy { get; set; } = null;
        public bool IsDescending { get; set; } = false;
        
        // Pagination properties
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
```

### Step 2: Use in Controller

```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks([FromQuery] QueryObject query)
{
    // ASP.NET Core automatically maps query params to object properties
    var books = await _bookRepository.GetAllAsync(query);
    var bookDtos = _mapper.Map<List<BookDto>>(books);
    return Ok(bookDtos);
}
```

**Request:**
```
GET /api/books?title=Harry&isAvailable=true&pageNumber=1&pageSize=10
```

**Mapped to:**
```csharp
{
    Title = "Harry",
    Author = null,
    ISBN = null,
    IsAvailable = true,
    SortBy = null,
    IsDescending = false,
    PageNumber = 1,
    PageSize = 10
}
```

### Step 3: Implement in Repository

```csharp
public async Task<IEnumerable<Book>> GetAllAsync(QueryObject query)
{
    // Start building query
    var books = _dbSet.AsQueryable();
    
    // Base filter (soft delete)
    books = books.Where(b => !b.IsDeleted);
    
    // Title filter
    if (!string.IsNullOrWhiteSpace(query.Title))
    {
        books = books.Where(b => b.Title.Contains(query.Title));
    }
    
    // Author filter
    if (!string.IsNullOrWhiteSpace(query.Author))
    {
        books = books.Where(b => b.Author.Contains(query.Author));
    }
    
    // ISBN filter
    if (!string.IsNullOrWhiteSpace(query.ISBN))
    {
        books = books.Where(b => b.ISBN.Contains(query.ISBN));
    }
    
    // Availability filter
    if (query.IsAvailable.HasValue)
    {
        books = books.Where(b => b.IsAvailable == query.IsAvailable.Value);
    }
    
    // Execute query
    return await books.ToListAsync();
}
```

## Common Filtering Operations

### Exact Match

```csharp
// Exact ISBN match
books = books.Where(b => b.ISBN == "978-0451524935");
```

**SQL:** `WHERE ISBN = '978-0451524935'`

### Contains (Substring)

```csharp
// Title contains "Harry"
books = books.Where(b => b.Title.Contains("Harry"));
```

**SQL:** `WHERE Title LIKE '%Harry%'`

### Starts With

```csharp
// Title starts with "The"
books = books.Where(b => b.Title.StartsWith("The"));
```

**SQL:** `WHERE Title LIKE 'The%'`

### Ends With

```csharp
// Title ends with "Rings"
books = books.Where(b => b.Title.EndsWith("Rings"));
```

**SQL:** `WHERE Title LIKE '%Rings'`

### Case-Insensitive Search

```csharp
// Case-insensitive title search
books = books.Where(b => b.Title.ToLower().Contains(query.Title.ToLower()));

// Or use EF.Functions
books = books.Where(b => EF.Functions.Like(b.Title, $"%{query.Title}%"));
```

### Numeric Comparisons

```csharp
// Rating greater than or equal to 4
reviews = reviews.Where(r => r.Rating >= 4);

// Rating between 3 and 5
reviews = reviews.Where(r => r.Rating >= 3 && r.Rating <= 5);
```

### Date Filtering

```csharp
// Loans in the last 30 days
var cutoffDate = DateTime.Now.AddDays(-30);
loans = loans.Where(l => l.LoanDate >= cutoffDate);

// Loans between dates
loans = loans.Where(l => l.LoanDate >= startDate && l.LoanDate <= endDate);

// Loans not returned yet
loans = loans.Where(l => l.ReturnDate == null);
```

### Multiple Conditions (AND)

```csharp
// Title contains "Harry" AND IsAvailable = true
books = books.Where(b => b.Title.Contains("Harry") && b.IsAvailable);
```

**SQL:** `WHERE Title LIKE '%Harry%' AND IsAvailable = 1`

### Multiple Conditions (OR)

```csharp
// Title contains "Harry" OR Author contains "Rowling"
books = books.Where(b => b.Title.Contains("Harry") || b.Author.Contains("Rowling"));
```

**SQL:** `WHERE Title LIKE '%Harry%' OR Author LIKE '%Rowling%'`

### Collection Filters

```csharp
// Books in a list of ISBNs
var isbnList = new List<string> { "978-0451524935", "978-0060935467" };
books = books.Where(b => isbnList.Contains(b.ISBN));
```

**SQL:** `WHERE ISBN IN ('978-0451524935', '978-0060935467')`

### Null Checks

```csharp
// Loans with return date
loans = loans.Where(l => l.ReturnDate != null);

// Loans without return date
loans = loans.Where(l => l.ReturnDate == null);
```

## Advanced Filtering

### Filtering Related Data

```csharp
// Books with at least one 5-star review
books = books.Where(b => b.Reviews.Any(r => r.Rating == 5));

// Books with more than 10 reviews
books = books.Where(b => b.Reviews.Count() > 10);

// Books by members from specific email domain
books = books.Where(b => b.Loans.Any(l => l.Member.Email.EndsWith("@example.com")));
```

### Complex Conditions

```csharp
// Available books OR books with no loans
books = books.Where(b => b.IsAvailable || !b.Loans.Any());

// Books with average rating >= 4
books = books.Where(b => b.Reviews.Any() && b.Reviews.Average(r => r.Rating) >= 4);
```

### Dynamic Search

```csharp
// Search in multiple fields
if (!string.IsNullOrWhiteSpace(query.SearchTerm))
{
    books = books.Where(b => 
        b.Title.Contains(query.SearchTerm) ||
        b.Author.Contains(query.SearchTerm) ||
        b.ISBN.Contains(query.SearchTerm)
    );
}
```

## Real-World Example

### Complete Repository Method

```csharp
public async Task<IEnumerable<Book>> GetAllAsync(QueryObject query)
{
    // Build query
    var books = _dbSet.AsQueryable();
    
    // === FILTERING ===
    
    // Always filter soft-deleted
    books = books.Where(b => !b.IsDeleted);
    
    // Title filter
    if (!string.IsNullOrWhiteSpace(query.Title))
    {
        books = books.Where(b => b.Title.Contains(query.Title));
    }
    
    // Author filter
    if (!string.IsNullOrWhiteSpace(query.Author))
    {
        books = books.Where(b => b.Author.Contains(query.Author));
    }
    
    // ISBN filter
    if (!string.IsNullOrWhiteSpace(query.ISBN))
    {
        books = books.Where(b => b.ISBN.Contains(query.ISBN));
    }
    
    // Availability filter
    if (query.IsAvailable.HasValue)
    {
        books = books.Where(b => b.IsAvailable == query.IsAvailable.Value);
    }
    
    // Minimum rating filter
    if (query.MinRating.HasValue)
    {
        books = books.Where(b => 
            b.Reviews.Any() && 
            b.Reviews.Average(r => r.Rating) >= query.MinRating.Value
        );
    }
    
    // Execute and return
    return await books.ToListAsync();
}
```

### SQL Generated

**Request:**
```
GET /api/books?title=Harry&author=Rowling&isAvailable=true
```

**SQL:**
```sql
SELECT * FROM Books
WHERE IsDeleted = 0
  AND Title LIKE '%Harry%'
  AND Author LIKE '%Rowling%'
  AND IsAvailable = 1
```

## Testing Filters

### Swagger/Postman Examples

```
# Get all books
GET /api/books

# Get books with "Harry" in title
GET /api/books?title=Harry

# Get available books by Rowling
GET /api/books?author=Rowling&isAvailable=true

# Complex filter
GET /api/books?title=Potter&author=Rowling&isAvailable=true&pageSize=5
```

## Best Practices

### 1. Always Use AsQueryable

```csharp
// ✅ GOOD - database filters
var query = _context.Books.AsQueryable();
query = query.Where(b => b.Title.Contains(title));
var books = await query.ToListAsync();

// ❌ BAD - application filters
var books = await _context.Books.ToListAsync();
books = books.Where(b => b.Title.Contains(title)).ToList();
```

### 2. Check for Null/Empty

```csharp
// ✅ GOOD - only filter if value provided
if (!string.IsNullOrWhiteSpace(query.Title))
{
    books = books.Where(b => b.Title.Contains(query.Title));
}

// ❌ BAD - filters even with null
books = books.Where(b => b.Title.Contains(query.Title));  // Throws exception
```

### 3. Use Nullable Types for Optional Filters

```csharp
// ✅ GOOD - can distinguish between null and false
public bool? IsAvailable { get; set; }

if (query.IsAvailable.HasValue)
{
    books = books.Where(b => b.IsAvailable == query.IsAvailable.Value);
}

// ❌ BAD - can't distinguish between not provided and false
public bool IsAvailable { get; set; }
```

### 4. Case-Insensitive Searches

```csharp
// Most databases are case-insensitive by default, but to be safe:
books = books.Where(b => b.Title.ToLower().Contains(query.Title.ToLower()));
```

## Summary

- **Filtering** = Narrowing down results based on criteria
- **Query Parameters** = Pass filters through URL
- **QueryObject** = Clean way to group filter parameters
- **AsQueryable()** = Build filters before executing
- **Database filtering** = Much faster than application filtering
- **Check for null** = Only apply filters when values provided
- **Common operations**: Contains, StartsWith, exact match, comparisons
- **SQL generated** = WHERE clause with all conditions


