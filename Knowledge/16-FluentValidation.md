# FluentValidation - Advanced Validation

## What is FluentValidation?

FluentValidation is a **powerful library for building strongly-typed validation rules** using a fluent interface. It's more flexible and maintainable than Data Annotations.

## Why FluentValidation?

### Problem with Data Annotations

```csharp
// Data Annotations - LIMITED
public class CreateBookDto
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [RegularExpression(@"^\d{10}(\d{3})?$")]
    public string ISBN { get; set; } = string.Empty;
    
    // ❌ Can't check database for uniqueness
    // ❌ Can't do complex conditional validation
    // ❌ Hard to test
    // ❌ Mixes concerns (DTOs + validation)
}
```

**Limitations:**
- Can't do async validation (database checks)
- Can't inject dependencies
- Hard to test
- Limited to simple rules
- Clutters your DTOs

### Solution with FluentValidation

```csharp
// DTO - CLEAN, no validation
public class CreateBookDto
{
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
}

// Validator - SEPARATE, testable
public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
{
    private readonly IBookRepository _repository;
    
    public CreateBookDtoValidator(IBookRepository repository)
    {
        _repository = repository;
        
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .Length(1, 200);
        
        RuleFor(x => x.ISBN)
            .NotEmpty()
            .Matches(@"^\d{10}(\d{3})?$")
            .MustAsync(async (isbn, cancellation) => 
            {
                return !await _repository.ISBNExistsAsync(isbn);
            }).WithMessage("ISBN already exists");
    }
}
```

**Benefits:**
✅ Async validation (database checks)
✅ Dependency injection support
✅ Testable
✅ Complex conditional logic
✅ Separation of concerns
✅ Reusable rules

## Node.js Analogy

**Joi/Yup (Similar to FluentValidation):**
```javascript
const Joi = require('joi');

const bookSchema = Joi.object({
  title: Joi.string().min(1).max(200).required(),
  isbn: Joi.string().pattern(/^\d{10}(\d{3})?$/).required()
    .external(async (value) => {
      const exists = await Book.findOne({ where: { isbn: value } });
      if (exists) throw new Error('ISBN already exists');
    })
});

// Validate
app.post('/api/books', async (req, res) => {
  await bookSchema.validateAsync(req.body);
  // ...
});
```

## Setup

### Step 1: Install Packages

```bash
dotnet add package FluentValidation
dotnet add package FluentValidation.AspNetCore
```

### Step 2: Register in Program.cs

```csharp
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Register FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Other services...
builder.Services.AddControllers();

var app = builder.Build();
app.Run();
```

**What these lines do:**

1. **`AddFluentValidationAutoValidation()`**
   - Hooks into ASP.NET Core model validation
   - Runs validators automatically before controller actions
   - Returns 400 Bad Request if validation fails

2. **`AddValidatorsFromAssemblyContaining<Program>()`**
   - Scans entire project for validators
   - Finds all classes inheriting `AbstractValidator<T>`
   - Registers them in Dependency Injection container

## How It Works Automatically

### The Pipeline

```
1. Client sends request
   POST /api/books
   { "title": "", "isbn": "123" }

2. ASP.NET Core Model Binding
   Deserializes JSON → CreateBookDto object

3. FluentValidation (AUTOMATIC!)
   Looks up: "Validator for CreateBookDto?"
   Finds: CreateBookDtoValidator
   Runs all rules:
   ✗ Title is empty → FAIL
   ✗ ISBN invalid → FAIL

4. Validation Failed
   Returns 400 Bad Request
   Controller action NEVER executes

5. Response
   {
     "errors": {
       "Title": ["Title is required"],
       "ISBN": ["ISBN must be 10 or 13 digits"]
     }
   }
```

### Visual Flow

```
HTTP Request → Model Binding → FluentValidation → Controller
                                       ↓ (fails)
                                   400 Response
```

### Type Matching

```csharp
// Validator declares what it validates
public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
                                                        ^^^^^^^^^^^^^^

// Controller action parameter
public async Task<ActionResult> CreateBook(CreateBookDto dto)
                                          ^^^^^^^^^^^^^^^^^

// FluentValidation matches them automatically:
// "Parameter is CreateBookDto → Find validator for CreateBookDto"
// Runs CreateBookDtoValidator
```

## Basic Validation Rules

### String Validation

```csharp
RuleFor(x => x.Title)
    .NotEmpty()                          // Not null or empty
    .NotNull()                           // Not null
    .Length(1, 200)                      // Between 1 and 200 chars
    .MinimumLength(1)                    // At least 1 char
    .MaximumLength(200)                  // Max 200 chars
    .Matches(@"^[a-zA-Z\s]+$")          // Regex pattern
    .EmailAddress()                      // Valid email
    .WithMessage("Custom error message");
```

### Numeric Validation

```csharp
RuleFor(x => x.Rating)
    .InclusiveBetween(1, 5)              // 1 ≤ rating ≤ 5
    .ExclusiveBetween(0, 6)              // 0 < rating < 6
    .GreaterThan(0)
    .GreaterThanOrEqualTo(1)
    .LessThan(10)
    .LessThanOrEqualTo(5)
    .NotEqual(0);
```

### Common Rules

```csharp
RuleFor(x => x.Email)
    .NotEmpty()
    .EmailAddress()
    .WithMessage("Valid email required");

RuleFor(x => x.ISBN)
    .NotEmpty()
    .Matches(@"^\d{10}(\d{3})?$")
    .WithMessage("ISBN must be 10 or 13 digits");

RuleFor(x => x.Age)
    .GreaterThanOrEqualTo(18)
    .WithMessage("Must be 18 or older");
```

## Advanced Validation

### Async Validation (Database Checks)

```csharp
public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
{
    private readonly IBookRepository _repository;
    
    public CreateBookDtoValidator(IBookRepository repository)
    {
        _repository = repository;
        
        // Check if ISBN exists in database
        RuleFor(x => x.ISBN)
            .MustAsync(async (isbn, cancellation) => 
            {
                return !await _repository.ISBNExistsAsync(isbn);
            })
            .WithMessage("ISBN already exists");
    }
}

// Or extract to method
RuleFor(x => x.ISBN)
    .MustAsync(BeUniqueISBN)
    .WithMessage("ISBN already exists");

private async Task<bool> BeUniqueISBN(string isbn, CancellationToken cancellation)
{
    return !await _repository.ISBNExistsAsync(isbn);
}
```

### Conditional Validation

```csharp
// Only validate if condition is true
RuleFor(x => x.ReturnDate)
    .GreaterThan(x => x.LoanDate)
    .When(x => x.ReturnDate.HasValue)
    .WithMessage("Return date must be after loan date");

// Unless (opposite of When)
RuleFor(x => x.Discount)
    .GreaterThan(0)
    .Unless(x => x.IsPremiumMember);
```

### Cross-Property Validation

```csharp
// Compare two properties
RuleFor(x => x.ConfirmPassword)
    .Equal(x => x.Password)
    .WithMessage("Passwords must match");

// Complex cross-property logic
RuleFor(x => x.EndDate)
    .GreaterThan(x => x.StartDate)
    .When(x => x.EndDate.HasValue && x.StartDate.HasValue)
    .WithMessage("End date must be after start date");
```

### Custom Validation

```csharp
RuleFor(x => x.Email)
    .Must(BeValidDomain)
    .WithMessage("Email must be from company domain");

private bool BeValidDomain(string email)
{
    return email.EndsWith("@company.com");
}

// With parameter
RuleFor(x => x.Age)
    .Must((person, age) => BeOldEnough(person.Country, age))
    .WithMessage("Must meet age requirement for country");

private bool BeOldEnough(string country, int age)
{
    return country == "USA" ? age >= 21 : age >= 18;
}
```

### Collection Validation

```csharp
// Validate each item in collection
RuleForEach(x => x.Tags)
    .NotEmpty()
    .MaximumLength(50)
    .WithMessage("Each tag must be 1-50 characters");

// Validate collection itself
RuleFor(x => x.Tags)
    .NotEmpty().WithMessage("At least one tag required")
    .Must(tags => tags.Count <= 10).WithMessage("Maximum 10 tags");
```

### Nested Object Validation

```csharp
public class OrderValidator : AbstractValidator<Order>
{
    public OrderValidator()
    {
        // Validate nested object
        RuleFor(x => x.ShippingAddress)
            .SetValidator(new AddressValidator());
        
        // Validate collection of nested objects
        RuleForEach(x => x.Items)
            .SetValidator(new OrderItemValidator());
    }
}
```

## Real-World Example

### Complete Validator

```csharp
// Validators/CreateBookDtoValidator.cs
using FluentValidation;
using api.DTO;
using api.Interfaces;

namespace api.Validators
{
    public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
    {
        private readonly IBookRepository _bookRepository;
        
        public CreateBookDtoValidator(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
            
            // Title validation
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .Length(1, 200).WithMessage("Title must be between 1 and 200 characters")
                .Must(NotContainSpecialChars).WithMessage("Title cannot contain special characters");
            
            // Author validation
            RuleFor(x => x.Author)
                .NotEmpty().WithMessage("Author is required")
                .Length(1, 100).WithMessage("Author must be between 1 and 100 characters");
            
            // ISBN validation
            RuleFor(x => x.ISBN)
                .NotEmpty().WithMessage("ISBN is required")
                .Matches(@"^\d{10}(\d{3})?$").WithMessage("ISBN must be 10 or 13 digits")
                .MustAsync(BeUniqueISBN).WithMessage("ISBN already exists");
        }
        
        private bool NotContainSpecialChars(string title)
        {
            return !title.Any(c => "!@#$%^&*()".Contains(c));
        }
        
        private async Task<bool> BeUniqueISBN(string isbn, CancellationToken cancellation)
        {
            return !await _bookRepository.ISBNExistsAsync(isbn);
        }
    }
}
```

### Update Validator (Allow Same ISBN)

```csharp
public class UpdateBookDtoValidator : AbstractValidator<UpdateBookDto>
{
    private readonly IBookRepository _bookRepository;
    
    public UpdateBookDtoValidator(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
        
        RuleFor(x => x.Title)
            .NotEmpty()
            .Length(1, 200);
        
        RuleFor(x => x.Author)
            .NotEmpty()
            .Length(1, 100);
    }
}
```

### Review Validator (Complex Logic)

```csharp
public class CreateReviewDtoValidator : AbstractValidator<CreateReviewDto>
{
    private readonly ILoanRepository _loanRepository;
    private readonly IReviewRepository _reviewRepository;
    
    public CreateReviewDtoValidator(
        ILoanRepository loanRepository,
        IReviewRepository reviewRepository)
    {
        _loanRepository = loanRepository;
        _reviewRepository = reviewRepository;
        
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5)
            .WithMessage("Rating must be between 1 and 5");
        
        RuleFor(x => x.Comment)
            .MaximumLength(1000)
            .WithMessage("Comment cannot exceed 1000 characters");
        
        // Member must have borrowed the book
        RuleFor(x => x)
            .MustAsync(async (dto, cancellation) => 
            {
                return await _loanRepository.HasBorrowedBookAsync(dto.MemberId, dto.BookId);
            })
            .WithMessage("You can only review books you have borrowed");
        
        // Member hasn't already reviewed this book
        RuleFor(x => x)
            .MustAsync(async (dto, cancellation) => 
            {
                return !await _reviewRepository.HasReviewedAsync(dto.MemberId, dto.BookId);
            })
            .WithMessage("You have already reviewed this book");
    }
}
```

## Controller Usage

### Automatic Validation

```csharp
[HttpPost]
public async Task<ActionResult<BookDto>> CreateBook(CreateBookDto createDto)
{
    // FluentValidation runs AUTOMATICALLY
    // If validation fails, this code NEVER executes
    // 400 Bad Request is returned automatically
    
    var book = _mapper.Map<Book>(createDto);
    var createdBook = await _bookRepository.AddAsync(book);
    var bookDto = _mapper.Map<BookDto>(createdBook);
    
    return CreatedAtAction(nameof(GetBook), new { id = createdBook.Id }, bookDto);
}
```

### Manual Validation (Optional)

```csharp
[HttpPost]
public async Task<ActionResult<BookDto>> CreateBook(
    CreateBookDto createDto,
    [FromServices] IValidator<CreateBookDto> validator)
{
    // Manual validation if needed
    var validationResult = await validator.ValidateAsync(createDto);
    
    if (!validationResult.IsValid)
    {
        return BadRequest(validationResult.Errors);
    }
    
    // Continue...
}
```

## Error Response Format

### Single Error

**Request:**
```json
POST /api/books
{
  "title": "",
  "author": "Orwell",
  "isbn": "1234567890"
}
```

**Response (400 Bad Request):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": ["Title is required"]
  }
}
```

### Multiple Errors

**Request:**
```json
POST /api/books
{
  "title": "",
  "author": "",
  "isbn": "123"
}
```

**Response:**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": ["Title is required"],
    "Author": ["Author is required"],
    "ISBN": ["ISBN must be 10 or 13 digits"]
  }
}
```

## Testing Validators

```csharp
using FluentValidation.TestHelper;
using Xunit;

public class CreateBookDtoValidatorTests
{
    private readonly CreateBookDtoValidator _validator;
    
    public CreateBookDtoValidatorTests()
    {
        var mockRepository = new Mock<IBookRepository>();
        _validator = new CreateBookDtoValidator(mockRepository.Object);
    }
    
    [Fact]
    public void Should_Have_Error_When_Title_Is_Empty()
    {
        var dto = new CreateBookDto { Title = "" };
        
        var result = _validator.TestValidate(dto);
        
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }
    
    [Fact]
    public void Should_Not_Have_Error_When_Title_Is_Valid()
    {
        var dto = new CreateBookDto { Title = "Valid Title" };
        
        var result = _validator.TestValidate(dto);
        
        result.ShouldNotHaveValidationErrorFor(x => x.Title);
    }
}
```

## Best Practices

### 1. One Validator Per DTO

```csharp
// ✅ GOOD
CreateBookDtoValidator → validates CreateBookDto
UpdateBookDtoValidator → validates UpdateBookDto

// ❌ BAD
BookValidator → validates all book DTOs (too generic)
```

### 2. Separate Validation Logic

```csharp
// ✅ GOOD - clean DTO
public class CreateBookDto
{
    public string Title { get; set; } = string.Empty;
}

// ❌ BAD - mixed concerns
public class CreateBookDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
}
```

### 3. Use Dependency Injection

```csharp
// ✅ GOOD - inject repository
public CreateBookDtoValidator(IBookRepository repository)
{
    _repository = repository;
}

// ❌ BAD - create repository manually
public CreateBookDtoValidator()
{
    _repository = new BookRepository(); // Don't do this!
}
```

### 4. Extract Complex Rules

```csharp
// ✅ GOOD - readable
RuleFor(x => x.ISBN)
    .MustAsync(BeUniqueISBN)
    .WithMessage("ISBN already exists");

private async Task<bool> BeUniqueISBN(string isbn, CancellationToken ct)
{
    return !await _repository.ISBNExistsAsync(isbn);
}

// ❌ BAD - hard to read
RuleFor(x => x.ISBN)
    .MustAsync(async (isbn, ct) => !await _repository.ISBNExistsAsync(isbn))
    .WithMessage("ISBN already exists");
```

## Common Patterns

### Pattern 1: Reusable Validators

```csharp
// Base validator with common rules
public abstract class BaseBookValidator<T> : AbstractValidator<T>
{
    protected void SetupCommonRules()
    {
        RuleFor(x => (x as IBookDto).Title)
            .NotEmpty()
            .Length(1, 200);
    }
}

// Specific validators extend base
public class CreateBookDtoValidator : BaseBookValidator<CreateBookDto>
{
    public CreateBookDtoValidator()
    {
        SetupCommonRules();
        // Add create-specific rules
    }
}
```

### Pattern 2: Conditional Complexity

```csharp
RuleFor(x => x.Discount)
    .Must((dto, discount) => ValidateDiscount(dto, discount))
    .When(x => x.ApplyDiscount)
    .WithMessage("Invalid discount for customer type");
```

## Summary

- **FluentValidation** = Powerful validation library
- **Automatic** = Runs before controller actions
- **Async** = Can check database
- **Testable** = Easy to unit test
- **Separation** = Validation separate from DTOs
- **Setup**: Install package, register in Program.cs
- **Validators** = Inherit `AbstractValidator<T>`
- **Rules** = NotEmpty, Length, Matches, MustAsync, etc.
- **DI** = Can inject repositories for database checks
- **Clean** = Controllers don't need validation code


