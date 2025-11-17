# Include() and Eager Loading

## What is Include()?

`Include()` is an **Entity Framework Core method that loads related data** along with the main entity in a single database query. This is called **Eager Loading**.

## Node.js Analogy

**Sequelize:**
```javascript
// Without include - only loads books
const books = await Book.findAll();
// books[0].reviews is undefined

// With include - loads books AND reviews
const books = await Book.findAll({
  include: [{ model: Review }]
});
// books[0].reviews is loaded ✅
```

**Entity Framework Core:**
```csharp
// Without Include - only loads books
var books = await _context.Books.ToListAsync();
// books[0].Reviews is empty

// With Include - loads books AND reviews
var books = await _context.Books
    .Include(b => b.Reviews)
    .ToListAsync();
// books[0].Reviews is loaded ✅
```

## Types of Loading

### 1. Eager Loading (Include) - RECOMMENDED

Load related data **immediately** with the main query.

```csharp
var books = await _context.Books
    .Include(b => b.Reviews)  // Load reviews immediately
    .ToListAsync();

// Reviews are already loaded
foreach (var book in books)
{
    Console.WriteLine($"{book.Title} has {book.Reviews.Count} reviews");
}
```

**SQL Generated:**
```sql
SELECT b.*, r.*
FROM Books b
LEFT JOIN Reviews r ON b.Id = r.BookId
```

### 2. Lazy Loading (Not Recommended)

Load related data **on-demand** when accessed.

```csharp
// Requires special setup
var book = await _context.Books.FirstOrDefaultAsync();

// Triggers separate query when accessed
var reviewCount = book.Reviews.Count;  // ⚠️ Database query here!
```

**Problems:**
- N+1 query problem
- Performance issues
- Not obvious when queries happen

### 3. Explicit Loading

Manually load related data after loading main entity.

```csharp
var book = await _context.Books.FirstOrDefaultAsync();

// Explicitly load reviews
await _context.Entry(book)
    .Collection(b => b.Reviews)
    .LoadAsync();
```

**Use case:** When you don't always need related data.

## Basic Include Usage

### Single Navigation Property

```csharp
// Load books with reviews
var books = await _context.Books
    .Include(b => b.Reviews)
    .ToListAsync();

// Access reviews
foreach (var book in books)
{
    foreach (var review in book.Reviews)
    {
        Console.WriteLine($"Rating: {review.Rating}");
    }
}
```

### Multiple Navigation Properties

```csharp
// Load books with reviews AND loans
var books = await _context.Books
    .Include(b => b.Reviews)
    .Include(b => b.Loans)
    .ToListAsync();

// Both relationships loaded
Console.WriteLine($"Reviews: {books[0].Reviews.Count}");
Console.WriteLine($"Loans: {books[0].Loans.Count}");
```

## Nested Include with ThenInclude()

### One Level Deep

```csharp
// Load reviews WITH member data
var books = await _context.Books
    .Include(b => b.Reviews)
        .ThenInclude(r => r.Member)  // Load Member for each Review
    .ToListAsync();

// Access nested data
foreach (var book in books)
{
    foreach (var review in book.Reviews)
    {
        Console.WriteLine($"{review.Member.Name} rated {review.Rating}/5");
    }
}
```

**SQL Generated:**
```sql
SELECT b.*, r.*, m.*
FROM Books b
LEFT JOIN Reviews r ON b.Id = r.BookId
LEFT JOIN Members m ON r.MemberId = m.Id
```

### Multiple Levels Deep

```csharp
// Complex nested loading
var books = await _context.Books
    .Include(b => b.Reviews)
        .ThenInclude(r => r.Member)
            .ThenInclude(m => m.Loans)  // Member's loans
    .Include(b => b.Loans)
        .ThenInclude(l => l.Member)     // Loan's member
    .ToListAsync();
```

## Real-World Example: Reviews Controller

```csharp
[HttpGet("books/{bookId}/reviews")]
public async Task<ActionResult<IEnumerable<ReviewDto>>> GetBookReviews(int bookId)
{
    var reviews = await _context.Reviews
        .Include(r => r.Member)  // Load member for each review
        .Where(r => r.BookId == bookId && !r.IsDeleted)
        .ToListAsync();
    
    // Map to DTO - MemberName available because of Include()
    var reviewDtos = reviews.Select(r => new ReviewDto
    {
        Id = r.Id,
        Rating = r.Rating,
        Comment = r.Comment,
        MemberName = r.Member.Name  // ✅ Available!
    }).ToList();
    
    return Ok(reviewDtos);
}
```

**Without Include():**
```csharp
var reviews = await _context.Reviews
    .Where(r => r.BookId == bookId)
    .ToListAsync();

// This will throw NullReferenceException!
var memberName = reviews[0].Member.Name;  // ❌ Member is null!
```

## Filtered Include (EF Core 5.0+)

Load only specific related data:

```csharp
// Only load 5-star reviews
var books = await _context.Books
    .Include(b => b.Reviews.Where(r => r.Rating == 5))
    .ToListAsync();

// Only load recent loans
var books = await _context.Books
    .Include(b => b.Loans.Where(l => l.LoanDate > DateTime.Now.AddDays(-30)))
    .ToListAsync();

// Order related data
var books = await _context.Books
    .Include(b => b.Reviews.OrderByDescending(r => r.CreatedDate).Take(3))
    .ToListAsync();
```

## With AutoMapper

### Mapping Configuration

```csharp
// MappingProfile.cs
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Review, ReviewDto>()
            .ForMember(
                dest => dest.MemberName,
                opt => opt.MapFrom(src => src.Member.Name)  // Map from navigation property
            );
    }
}
```

### Controller Usage

```csharp
[HttpGet("books/{bookId}/reviews")]
public async Task<ActionResult<IEnumerable<ReviewDto>>> GetBookReviews(int bookId)
{
    var reviews = await _context.Reviews
        .Include(r => r.Member)  // MUST Include for AutoMapper to work
        .Where(r => r.BookId == bookId)
        .ToListAsync();
    
    // AutoMapper uses Member.Name because of Include()
    var reviewDtos = _mapper.Map<List<ReviewDto>>(reviews);
    
    return Ok(reviewDtos);
}
```

## Performance Considerations

### N+1 Query Problem

**Problem: Without Include()**
```csharp
// 1 query for books
var books = await _context.Books.ToListAsync();

// N queries (one per book) for reviews
foreach (var book in books)
{
    var reviews = await _context.Reviews
        .Where(r => r.BookId == book.Id)
        .ToListAsync();
}
// Total: 1 + N queries (BAD!)
```

**Solution: With Include()**
```csharp
// 1 query for everything
var books = await _context.Books
    .Include(b => b.Reviews)
    .ToListAsync();

foreach (var book in books)
{
    // Reviews already loaded - no query!
    var reviews = book.Reviews;
}
// Total: 1 query (GOOD!)
```

### Cartesian Explosion

**Problem:** Including multiple collections can cause data duplication.

```csharp
// Book with 10 reviews and 5 loans
var books = await _context.Books
    .Include(b => b.Reviews)  // 10 reviews
    .Include(b => b.Loans)    // 5 loans
    .ToListAsync();
// Returns 50 rows! (10 × 5 = Cartesian product)
```

**Solution:** Split into separate queries or use `AsSplitQuery()`.

```csharp
// Option 1: Separate queries
var books = await _context.Books.ToListAsync();
var bookIds = books.Select(b => b.Id).ToList();
var reviews = await _context.Reviews.Where(r => bookIds.Contains(r.BookId)).ToListAsync();
var loans = await _context.Loans.Where(l => bookIds.Contains(l.BookId)).ToListAsync();

// Option 2: Split query
var books = await _context.Books
    .Include(b => b.Reviews)
    .Include(b => b.Loans)
    .AsSplitQuery()  // Executes separate queries
    .ToListAsync();
```

## When to Use Include()

### ✅ Use Include() When:

1. **You always need related data**
```csharp
// Reviews page always shows member names
var reviews = await _context.Reviews
    .Include(r => r.Member)
    .ToListAsync();
```

2. **Avoiding N+1 queries**
```csharp
// Loading multiple books with their reviews
var books = await _context.Books
    .Include(b => b.Reviews)
    .ToListAsync();
```

3. **DTOs require related data**
```csharp
// ReviewDto has MemberName from Member
var reviews = await _context.Reviews
    .Include(r => r.Member)
    .ToListAsync();
var dtos = _mapper.Map<List<ReviewDto>>(reviews);
```

### ❌ Don't Use Include() When:

1. **You don't need related data**
```csharp
// Just listing book titles - no need for reviews
var books = await _context.Books.ToListAsync();
```

2. **Large amounts of related data**
```csharp
// Book might have 1000+ reviews - don't load all!
var book = await _context.Books.FirstAsync();
// Load reviews separately with pagination
```

3. **Projection (Select) is better**
```csharp
// Only need review count, not all reviews
var books = await _context.Books
    .Select(b => new
    {
        b.Title,
        ReviewCount = b.Reviews.Count()  // No Include needed
    })
    .ToListAsync();
```

## Common Patterns

### Pattern 1: Detail View

```csharp
// Book detail page with all related data
var book = await _context.Books
    .Include(b => b.Reviews)
        .ThenInclude(r => r.Member)
    .Include(b => b.Loans)
    .FirstOrDefaultAsync(b => b.Id == id);
```

### Pattern 2: List with Counts

```csharp
// Book list with review counts (no Include needed)
var books = await _context.Books
    .Select(b => new BookListDto
    {
        Id = b.Id,
        Title = b.Title,
        ReviewCount = b.Reviews.Count(),
        AverageRating = b.Reviews.Average(r => (double?)r.Rating) ?? 0
    })
    .ToListAsync();
```

### Pattern 3: Conditional Include

```csharp
// Include based on parameter
IQueryable<Book> query = _context.Books;

if (includeReviews)
{
    query = query.Include(b => b.Reviews);
}

if (includeLoans)
{
    query = query.Include(b => b.Loans);
}

var books = await query.ToListAsync();
```

## Summary

- **Include()** = Eager loading of related data
- **Prevents N+1 queries** = Loads everything in one query
- **ThenInclude()** = Load nested relationships
- **Filtered Include** = Load subset of related data
- **Must use Include()** = For AutoMapper to access navigation properties
- **Performance** = Better than lazy loading, but watch for Cartesian explosion
- **Use when** = You always need related data
- **Don't use when** = Large amounts of data or don't need it


