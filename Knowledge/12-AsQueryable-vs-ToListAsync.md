# AsQueryable() vs ToListAsync() - Building SQL Queries

## The Core Concept

The difference between `AsQueryable()` and `ToListAsync()` determines **WHEN** your SQL query is sent to the database.

## Visual Explanation

### Without AsQueryable (Inefficient)

```
Step 1: ToListAsync() → SQL: "SELECT * FROM Books"
   ↓ (Database returns 10,000 books)
Step 2: Application memory gets ALL 10,000 books
Step 3: .Where(b => b.Title.Contains("Harry"))
   ↓ (Application filters in memory)
Step 4: Result: 5 books

Problem: Transferred 10,000 books, application did the work
```

### With AsQueryable (Efficient)

```
Step 1: AsQueryable() → No SQL fired yet
Step 2: .Where(b => b.Title.Contains("Harry")) → Still building...
Step 3: ToListAsync() → SQL: "SELECT * FROM Books WHERE Title LIKE '%Harry%'"
   ↓ (Database filters and returns 5 books)
Step 4: Application memory gets 5 books

Benefit: Transferred only 5 books, database did the work
```

## Basic Comparison

### ToListAsync() - Executes Immediately

```csharp
// SQL fires immediately - gets ALL books
var books = await _context.Books.ToListAsync();

// Filtering happens in memory (slow for large data)
var availableBooks = books.Where(b => b.IsAvailable).ToList();
```

**SQL Generated:**
```sql
SELECT * FROM Books
-- Returns everything, then C# filters
```

### AsQueryable() - Delays Execution

```csharp
// No SQL yet - just building the query
var query = _context.Books.AsQueryable();

// Still building...
query = query.Where(b => b.IsAvailable);

// NOW fire SQL with filter
var books = await query.ToListAsync();
```

**SQL Generated:**
```sql
SELECT * FROM Books WHERE IsAvailable = 1
-- Database does the filtering
```

## Node.js Analogy

**Sequelize (Similar concept):**
```javascript
// Build query (lazy)
let query = Book.findAll();

// Add conditions
if (titleFilter) {
  query = query.where({ title: { [Op.like]: `%${titleFilter}%` } });
}

// Execute query
const books = await query;  // SQL fires here
```

**Entity Framework Core:**
```csharp
// Build query
var query = _context.Books.AsQueryable();

// Add conditions
if (!string.IsNullOrEmpty(titleFilter))
{
    query = query.Where(b => b.Title.Contains(titleFilter));
}

// Execute query
var books = await query.ToListAsync();  // SQL fires here
```

## Real-World Example: Filtering

### Without AsQueryable (Bad)

```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks(
    string? title, 
    string? author)
{
    // Gets ALL books from database
    var books = await _context.Books.ToListAsync();
    
    // Filter in memory (slow!)
    if (!string.IsNullOrEmpty(title))
    {
        books = books.Where(b => b.Title.Contains(title)).ToList();
    }
    
    if (!string.IsNullOrEmpty(author))
    {
        books = books.Where(b => b.Author.Contains(author)).ToList();
    }
    
    return Ok(books);
}
```

**Problem:** Always loads entire table into memory.

### With AsQueryable (Good)

```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks(
    string? title, 
    string? author)
{
    // Start building query - NO SQL YET
    var query = _context.Books.AsQueryable();
    
    // Add conditions to query
    if (!string.IsNullOrEmpty(title))
    {
        query = query.Where(b => b.Title.Contains(title));
    }
    
    if (!string.IsNullOrEmpty(author))
    {
        query = query.Where(b => b.Author.Contains(author));
    }
    
    // Execute with all conditions
    var books = await query.ToListAsync();
    
    return Ok(books);
}
```

**Benefit:** Database filters data before sending.

**SQL Generated (when both filters applied):**
```sql
SELECT * FROM Books 
WHERE Title LIKE '%Harry%' 
  AND Author LIKE '%Rowling%'
```

## Building Complex Queries

### Example: Repository with Filtering

```csharp
public async Task<IEnumerable<Book>> GetAllAsync(QueryObject query)
{
    // Start query - no SQL
    var books = _dbSet.AsQueryable();
    
    // Add soft delete filter
    books = books.Where(b => !b.IsDeleted);
    
    // Add title filter if provided
    if (!string.IsNullOrWhiteSpace(query.Title))
    {
        books = books.Where(b => b.Title.Contains(query.Title));
    }
    
    // Add author filter if provided
    if (!string.IsNullOrWhiteSpace(query.Author))
    {
        books = books.Where(b => b.Author.Contains(query.Author));
    }
    
    // Add availability filter if provided
    if (query.IsAvailable.HasValue)
    {
        books = books.Where(b => b.IsAvailable == query.IsAvailable.Value);
    }
    
    // Add sorting if provided
    if (!string.IsNullOrWhiteSpace(query.SortBy))
    {
        if (query.SortBy.Equals("Title", StringComparison.OrdinalIgnoreCase))
        {
            books = query.IsDescending 
                ? books.OrderByDescending(b => b.Title)
                : books.OrderBy(b => b.Title);
        }
    }
    
    // Add pagination
    var skipNumber = (query.PageNumber - 1) * query.PageSize;
    books = books.Skip(skipNumber).Take(query.PageSize);
    
    // NOW execute everything in ONE query
    return await books.ToListAsync();
}
```

**SQL Generated (all filters applied):**
```sql
SELECT * FROM Books
WHERE IsDeleted = 0
  AND Title LIKE '%Harry%'
  AND Author LIKE '%Rowling%'
  AND IsAvailable = 1
ORDER BY Title ASC
LIMIT 20 OFFSET 0
```

**One query does everything!** 🎯

## When to Use Each

### Use ToListAsync() When:

1. **You need the data NOW**
```csharp
var allBooks = await _context.Books.ToListAsync();
```

2. **Query is complete**
```csharp
var books = await _context.Books
    .Where(b => b.IsAvailable)
    .OrderBy(b => b.Title)
    .ToListAsync();  // Done building, execute now
```

3. **Working with in-memory data**
```csharp
var books = await _context.Books.ToListAsync();
// Now do complex C# operations that can't translate to SQL
var grouped = books.GroupBy(b => b.Author[0]).ToList();
```

### Use AsQueryable() When:

1. **Building dynamic queries**
```csharp
var query = _context.Books.AsQueryable();

if (titleFilter != null)
    query = query.Where(b => b.Title.Contains(titleFilter));

if (authorFilter != null)
    query = query.Where(b => b.Author.Contains(authorFilter));

var books = await query.ToListAsync();
```

2. **Conditional filtering/sorting**
```csharp
IQueryable<Book> query = _context.Books;

if (sortByTitle)
    query = query.OrderBy(b => b.Title);
else
    query = query.OrderBy(b => b.Author);

var books = await query.ToListAsync();
```

3. **Pagination**
```csharp
var query = _context.Books.AsQueryable();
query = query.Skip(skip).Take(take);
var books = await query.ToListAsync();
```

## IQueryable vs IEnumerable

### IQueryable<T>
- **Database-side execution**
- Use with Entity Framework queries
- SQL is built and executed when enumerated

```csharp
IQueryable<Book> query = _context.Books;  // No SQL yet
query = query.Where(b => b.IsAvailable);   // Still no SQL
var books = query.ToList();                 // SQL fires now
```

### IEnumerable<T>
- **Client-side execution**
- Use with in-memory collections
- Operations happen in C#

```csharp
IEnumerable<Book> books = await _context.Books.ToListAsync();  // SQL fired
books = books.Where(b => b.IsAvailable);   // Filters in memory
var result = books.ToList();                // Already in memory
```

## Performance Impact

### Example: 10,000 Books in Database

**Scenario 1: Without AsQueryable**
```csharp
var books = await _context.Books.ToListAsync();  // Gets 10,000 books
var available = books.Where(b => b.IsAvailable).ToList();  // Filters 10,000 in memory
```
- **Network transfer**: 10,000 books
- **Memory usage**: 10,000 books
- **Time**: Slow

**Scenario 2: With AsQueryable**
```csharp
var query = _context.Books.AsQueryable();
query = query.Where(b => b.IsAvailable);
var available = await query.ToListAsync();  // Gets only available books
```
- **Network transfer**: ~5,000 books (only available)
- **Memory usage**: ~5,000 books
- **Time**: Fast

**Performance difference: 2x faster!**

## Common Patterns

### Pattern 1: Optional Filters

```csharp
public async Task<List<Book>> SearchBooks(string? title, bool? isAvailable)
{
    var query = _context.Books.AsQueryable();
    
    if (title != null)
        query = query.Where(b => b.Title.Contains(title));
    
    if (isAvailable.HasValue)
        query = query.Where(b => b.IsAvailable == isAvailable.Value);
    
    return await query.ToListAsync();
}
```

### Pattern 2: Reusable Base Query

```csharp
private IQueryable<Book> GetBaseQuery()
{
    return _context.Books
        .Where(b => !b.IsDeleted)
        .AsQueryable();
}

public async Task<List<Book>> GetAvailableBooks()
{
    return await GetBaseQuery()
        .Where(b => b.IsAvailable)
        .ToListAsync();
}

public async Task<List<Book>> GetBooksByAuthor(string author)
{
    return await GetBaseQuery()
        .Where(b => b.Author == author)
        .ToListAsync();
}
```

### Pattern 3: Pagination Helper

```csharp
public async Task<List<Book>> GetPagedBooks(int pageNumber, int pageSize)
{
    var query = _context.Books.AsQueryable();
    
    query = query
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize);
    
    return await query.ToListAsync();
}
```

## Common Mistakes

### Mistake 1: ToList() Too Early

```csharp
// ❌ BAD
var books = _context.Books.ToList();  // Gets everything
var filtered = books.Where(b => b.IsAvailable);  // Filters in memory

// ✅ GOOD
var books = _context.Books
    .Where(b => b.IsAvailable)
    .ToList();  // Database filters
```

### Mistake 2: Multiple ToList() Calls

```csharp
// ❌ BAD
var books = _context.Books.ToList();
var available = books.Where(b => b.IsAvailable).ToList();  // Two conversions

// ✅ GOOD
var available = _context.Books
    .Where(b => b.IsAvailable)
    .ToList();  // One conversion
```

### Mistake 3: Not Using AsQueryable for Dynamic Queries

```csharp
// ❌ BAD
public async Task<List<Book>> Search(string? title)
{
    var books = await _context.Books.ToListAsync();
    
    if (title != null)
        books = books.Where(b => b.Title.Contains(title)).ToList();
    
    return books;
}

// ✅ GOOD
public async Task<List<Book>> Search(string? title)
{
    var query = _context.Books.AsQueryable();
    
    if (title != null)
        query = query.Where(b => b.Title.Contains(title));
    
    return await query.ToListAsync();
}
```

## Summary

- **AsQueryable()** = Builds SQL query without executing
- **ToListAsync()** = Executes SQL and returns data
- **IQueryable** = Database-side operations (fast)
- **IEnumerable** = Client-side operations (slow for large data)
- **Use AsQueryable()** = For dynamic queries, filtering, sorting, pagination
- **Use ToListAsync()** = When query is complete and ready to execute
- **Performance** = AsQueryable lets database do the work (much faster)
- **One query** = Build entire query, then execute once


