# Pagination - Breaking Data into Pages

## What is Pagination?

Pagination is **breaking large datasets into smaller chunks (pages)**. Instead of returning 10,000 records at once, you return 20 at a time.

## Why Pagination Matters

```csharp
// ❌ WITHOUT PAGINATION - Returns everything
var books = await _context.Books.ToListAsync();  // 10,000 books
// Response size: ~5 MB
// Memory usage: High
// Load time: Slow
// User experience: Overwhelming

// ✅ WITH PAGINATION - Returns one page
var books = await _context.Books
    .Skip(0)
    .Take(20)
    .ToListAsync();  // 20 books
// Response size: ~10 KB
// Memory usage: Low
// Load time: Fast
// User experience: Good
```

## Node.js Analogy

**Sequelize:**
```javascript
// Page 1, 20 items per page
const books = await Book.findAll({
  limit: 20,      // Page size
  offset: 0       // Skip first 0
});

// Page 2, 20 items per page
const books = await Book.findAll({
  limit: 20,      // Page size
  offset: 20      // Skip first 20
});
```

**Entity Framework Core:**
```csharp
// Page 1, 20 items per page
var books = await _context.Books
    .Skip(0)      // Skip first 0
    .Take(20)     // Take 20
    .ToListAsync();

// Page 2, 20 items per page
var books = await _context.Books
    .Skip(20)     // Skip first 20
    .Take(20)     // Take 20
    .ToListAsync();
```

## Skip and Take

### Skip() - Skip Items

```csharp
// Skip first 10 items
var books = await _context.Books
    .Skip(10)
    .ToListAsync();

// Returns items 11, 12, 13, ...
```

### Take() - Take Items

```csharp
// Take first 5 items
var books = await _context.Books
    .Take(5)
    .ToListAsync();

// Returns items 1, 2, 3, 4, 5
```

### Combined - Skip and Take

```csharp
// Skip first 10, take next 5
var books = await _context.Books
    .Skip(10)
    .Take(5)
    .ToListAsync();

// Returns items 11, 12, 13, 14, 15
```

**SQL Generated:**
```sql
SELECT * FROM Books
LIMIT 5 OFFSET 10
```

## The Pagination Formula

```csharp
int pageNumber = 2;  // Page to get
int pageSize = 20;   // Items per page

int skipNumber = (pageNumber - 1) * pageSize;
// skipNumber = (2 - 1) * 20 = 20

var books = await _context.Books
    .Skip(skipNumber)   // Skip 20
    .Take(pageSize)     // Take 20
    .ToListAsync();

// Returns items 21-40 (page 2)
```

### Calculation Examples

| Page | Page Size | Skip Calculation | Skip | Take | Items Returned |
|------|-----------|------------------|------|------|----------------|
| 1 | 20 | (1-1) × 20 | 0 | 20 | 1-20 |
| 2 | 20 | (2-1) × 20 | 20 | 20 | 21-40 |
| 3 | 20 | (3-1) × 20 | 40 | 20 | 41-60 |
| 1 | 10 | (1-1) × 10 | 0 | 10 | 1-10 |
| 5 | 10 | (5-1) × 10 | 40 | 10 | 41-50 |

## Implementation

### Step 1: Add to QueryObject

```csharp
// Helpers/QueryObject.cs
public class QueryObject
{
    // Filtering
    public string? Title { get; set; }
    public string? Author { get; set; }
    public bool? IsAvailable { get; set; }
    
    // Sorting
    public string? SortBy { get; set; }
    public bool IsDescending { get; set; } = false;
    
    // Pagination
    public int PageNumber { get; set; } = 1;      // Default: page 1
    public int PageSize { get; set; } = 20;       // Default: 20 items
}
```

### Step 2: Controller

```csharp
// GET: /api/books?pageNumber=2&pageSize=10
[HttpGet]
public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks([FromQuery] QueryObject query)
{
    var books = await _bookRepository.GetAllAsync(query);
    var bookDtos = _mapper.Map<List<BookDto>>(books);
    return Ok(bookDtos);
}
```

### Step 3: Repository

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
    
    if (!string.IsNullOrWhiteSpace(query.Author))
    {
        books = books.Where(b => b.Author.Contains(query.Author));
    }
    
    // === SORTING ===
    if (!string.IsNullOrWhiteSpace(query.SortBy))
    {
        if (query.SortBy.Equals("Title", StringComparison.OrdinalIgnoreCase))
        {
            books = query.IsDescending
                ? books.OrderByDescending(b => b.Title)
                : books.OrderBy(b => b.Title);
        }
        else if (query.SortBy.Equals("Author", StringComparison.OrdinalIgnoreCase))
        {
            books = query.IsDescending
                ? books.OrderByDescending(b => b.Author)
                : books.OrderBy(b => b.Author);
        }
    }
    else
    {
        books = books.OrderBy(b => b.Id);  // Default sort
    }
    
    // === PAGINATION ===
    var skipNumber = (query.PageNumber - 1) * query.PageSize;
    books = books.Skip(skipNumber).Take(query.PageSize);
    
    // Execute
    return await books.ToListAsync();
}
```

## Complete Query Example

**Request:**
```
GET /api/books?title=Harry&sortBy=Title&pageNumber=2&pageSize=5
```

**Steps:**
```
1. Filter: WHERE Title LIKE '%Harry%' AND IsDeleted = 0
   Result: 20 books match

2. Sort: ORDER BY Title ASC
   Result: Books sorted A→Z

3. Paginate: SKIP 5, TAKE 5
   Page 1 (skip 0): Books 1-5
   Page 2 (skip 5): Books 6-10 ✅ RETURN THESE

4. Execute: ToListAsync()
```

**SQL Generated:**
```sql
SELECT * FROM Books
WHERE Title LIKE '%Harry%' AND IsDeleted = 0
ORDER BY Title ASC
LIMIT 5 OFFSET 5
```

## Testing Examples

```
# Get page 1 (default)
GET /api/books

# Get page 2, 20 items
GET /api/books?pageNumber=2

# Get page 1, 10 items
GET /api/books?pageSize=10

# Get page 3, 5 items
GET /api/books?pageNumber=3&pageSize=5

# Filter + Sort + Paginate
GET /api/books?author=Rowling&sortBy=Title&pageNumber=1&pageSize=10
```

## Advanced Pagination

### Pagination with Total Count

Users often want to know:
- Total number of items
- Total number of pages

```csharp
public class PaginatedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;
}

// Repository
public async Task<PaginatedResult<Book>> GetPagedBooksAsync(QueryObject query)
{
    var query = _dbSet.AsQueryable();
    
    // Filtering
    query = query.Where(b => !b.IsDeleted);
    
    if (!string.IsNullOrWhiteSpace(query.Title))
    {
        query = query.Where(b => b.Title.Contains(query.Title));
    }
    
    // Get total count BEFORE pagination
    var totalCount = await query.CountAsync();
    
    // Sorting
    query = query.OrderBy(b => b.Title);
    
    // Pagination
    var skipNumber = (query.PageNumber - 1) * query.PageSize;
    var items = await query
        .Skip(skipNumber)
        .Take(query.PageSize)
        .ToListAsync();
    
    return new PaginatedResult<Book>
    {
        Items = items,
        PageNumber = query.PageNumber,
        PageSize = query.PageSize,
        TotalCount = totalCount
    };
}

// Controller
[HttpGet]
public async Task<ActionResult<PaginatedResult<BookDto>>> GetBooks([FromQuery] QueryObject query)
{
    var result = await _bookRepository.GetPagedBooksAsync(query);
    
    var paginatedDto = new PaginatedResult<BookDto>
    {
        Items = _mapper.Map<List<BookDto>>(result.Items),
        PageNumber = result.PageNumber,
        PageSize = result.PageSize,
        TotalCount = result.TotalCount
    };
    
    return Ok(paginatedDto);
}
```

**Response:**
```json
{
  "items": [
    { "id": 1, "title": "Book 1" },
    { "id": 2, "title": "Book 2" }
  ],
  "pageNumber": 2,
  "pageSize": 10,
  "totalCount": 47,
  "totalPages": 5,
  "hasPrevious": true,
  "hasNext": true
}
```

### Pagination Metadata in Headers

Alternative: Send pagination info in response headers:

```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks([FromQuery] QueryObject query)
{
    var result = await _bookRepository.GetPagedBooksAsync(query);
    
    // Add pagination headers
    Response.Headers.Add("X-Pagination-CurrentPage", result.PageNumber.ToString());
    Response.Headers.Add("X-Pagination-PageSize", result.PageSize.ToString());
    Response.Headers.Add("X-Pagination-TotalCount", result.TotalCount.ToString());
    Response.Headers.Add("X-Pagination-TotalPages", result.TotalPages.ToString());
    
    var bookDtos = _mapper.Map<List<BookDto>>(result.Items);
    return Ok(bookDtos);
}
```

## Order of Operations (Critical!)

```csharp
var query = _dbSet.AsQueryable();

// ✅ CORRECT ORDER
// 1. Filter (reduce dataset)
query = query.Where(b => !b.IsDeleted);
query = query.Where(b => b.IsAvailable);

// 2. Count (for pagination metadata) - BEFORE Skip/Take
var totalCount = await query.CountAsync();

// 3. Sort (on filtered data)
query = query.OrderBy(b => b.Title);

// 4. Paginate (on filtered + sorted data)
query = query.Skip(skipNumber).Take(pageSize);

// 5. Execute
var books = await query.ToListAsync();
```

**Why this order?**
1. **Filter first** → Less data to process
2. **Count before pagination** → Get total before limiting
3. **Sort** → Consistent page results
4. **Paginate last** → Get only the page needed

## Performance Considerations

### The N+1 Problem with Pagination

```csharp
// ❌ BAD - Loads all data to count
var allBooks = await _context.Books.ToListAsync();  // 10,000 books in memory
var count = allBooks.Count();
var page = allBooks.Skip(20).Take(20).ToList();

// ✅ GOOD - Counts in database
var count = await _context.Books.CountAsync();  // Just a number
var page = await _context.Books
    .Skip(20)
    .Take(20)
    .ToListAsync();  // Only 20 books in memory
```

### Index Your Sorted Column

For best performance, add database index on sort column:

```sql
CREATE INDEX idx_books_title ON Books(Title);
CREATE INDEX idx_books_author ON Books(Author);
```

### Limit Maximum Page Size

```csharp
public class QueryObject
{
    private int _pageSize = 20;
    
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > 100 ? 100 : value;  // Max 100
    }
}
```

## Common Patterns

### Pattern 1: Default Values

```csharp
public class QueryObject
{
    public int PageNumber { get; set; } = 1;     // Always start at 1
    public int PageSize { get; set; } = 20;      // Reasonable default
}
```

### Pattern 2: Validation

```csharp
// Validate page number
if (query.PageNumber < 1)
{
    query.PageNumber = 1;
}

// Validate page size
if (query.PageSize < 1)
{
    query.PageSize = 20;
}

if (query.PageSize > 100)
{
    query.PageSize = 100;
}
```

### Pattern 3: Cursor-Based Pagination

For very large datasets or real-time data:

```csharp
// Instead of page number, use cursor (last item ID)
public class CursorQueryObject
{
    public int? AfterCursor { get; set; }  // Last ID from previous page
    public int PageSize { get; set; } = 20;
}

// Repository
var query = _context.Books
    .Where(b => !b.IsDeleted);

if (queryObject.AfterCursor.HasValue)
{
    query = query.Where(b => b.Id > queryObject.AfterCursor.Value);
}

var books = await query
    .OrderBy(b => b.Id)
    .Take(queryObject.PageSize)
    .ToListAsync();
```

## Real-World Example

### Complete Flow

```csharp
// Request
GET /api/books?title=Potter&sortBy=Title&isDescending=false&pageNumber=2&pageSize=5

// Repository Processing
public async Task<PaginatedResult<Book>> GetPagedBooksAsync(QueryObject query)
{
    var books = _dbSet.AsQueryable();
    
    // 1. FILTER
    books = books.Where(b => !b.IsDeleted);
    books = books.Where(b => b.Title.Contains("Potter"));
    // Result: 15 books match
    
    // 2. COUNT (before pagination)
    var totalCount = await books.CountAsync();
    // totalCount = 15
    
    // 3. SORT
    books = books.OrderBy(b => b.Title);
    // Result: 15 books sorted A→Z
    
    // 4. PAGINATE
    var skipNumber = (2 - 1) * 5;  // Skip 5
    books = books.Skip(5).Take(5);
    // Result: Books 6-10 of 15
    
    // 5. EXECUTE
    var items = await books.ToListAsync();
    
    return new PaginatedResult<Book>
    {
        Items = items,           // Books 6-10
        PageNumber = 2,
        PageSize = 5,
        TotalCount = 15,         // Total matching books
        TotalPages = 3,          // Math.Ceiling(15/5) = 3
        HasPrevious = true,      // Page 2 > 1
        HasNext = true           // Page 2 < 3
    };
}
```

**SQL Generated:**
```sql
-- Count query
SELECT COUNT(*) FROM Books
WHERE IsDeleted = 0 AND Title LIKE '%Potter%'

-- Data query
SELECT * FROM Books
WHERE IsDeleted = 0 AND Title LIKE '%Potter%'
ORDER BY Title ASC
LIMIT 5 OFFSET 5
```

## Best Practices

### 1. Always Paginate Large Datasets

```csharp
// ✅ GOOD - paginated
var books = await _context.Books
    .Skip(skip)
    .Take(pageSize)
    .ToListAsync();

// ❌ BAD - returns everything
var books = await _context.Books.ToListAsync();
```

### 2. Validate Input

```csharp
// Ensure page number >= 1
if (query.PageNumber < 1) query.PageNumber = 1;

// Enforce maximum page size
if (query.PageSize > 100) query.PageSize = 100;
```

### 3. Consistent Ordering

```csharp
// ✅ GOOD - always has ORDER BY
books = books.OrderBy(b => b.Id);
books = books.Skip(skip).Take(take);

// ❌ BAD - no ORDER BY, results unpredictable
books = books.Skip(skip).Take(take);
```

### 4. Count Before Pagination

```csharp
// ✅ GOOD - count before Skip/Take
var totalCount = await query.CountAsync();
var items = await query.Skip(skip).Take(take).ToListAsync();

// ❌ BAD - count after Skip/Take
var items = await query.Skip(skip).Take(take).ToListAsync();
var totalCount = await query.CountAsync();  // Wrong count!
```

## Common Mistakes

### Mistake 1: Pagination Before Sorting

```csharp
// ❌ BAD - paginate then sort
books = books.Skip(10).Take(5);
books = books.OrderBy(b => b.Title);  // Only sorts 5 items!

// ✅ GOOD - sort then paginate
books = books.OrderBy(b => b.Title);
books = books.Skip(10).Take(5);
```

### Mistake 2: Using ToList() Too Early

```csharp
// ❌ BAD - gets all, then paginates in memory
var allBooks = await _context.Books.ToListAsync();
var page = allBooks.Skip(10).Take(5).ToList();

// ✅ GOOD - database paginates
var page = await _context.Books
    .Skip(10)
    .Take(5)
    .ToListAsync();
```

### Mistake 3: Page Number Zero

```csharp
// ❌ BAD - page numbers start at 0
var skip = query.PageNumber * query.PageSize;

// ✅ GOOD - page numbers start at 1
var skip = (query.PageNumber - 1) * query.PageSize;
```

## Summary

- **Pagination** = Breaking data into pages
- **Skip()** = Skip first N items
- **Take()** = Take next N items
- **Formula**: `skip = (pageNumber - 1) × pageSize`
- **Order matters**: Filter → Count → Sort → Paginate → Execute
- **Performance**: Only transfers needed data
- **Always provide**: Default page number (1) and page size (20)
- **Best practice**: Include total count for UI
- **Database does it**: Much faster than application pagination


