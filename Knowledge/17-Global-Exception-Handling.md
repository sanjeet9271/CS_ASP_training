# Global Exception Handling - Centralized Error Management

## What is Global Exception Handling?

Global Exception Handling is a **centralized way to catch and handle all errors** in your application using middleware. Instead of try-catch in every controller action, you handle all exceptions in one place.

## The Problem Without It

### Repeated Try-Catch Everywhere

```csharp
[HttpGet("{id}")]
public async Task<ActionResult<BookDto>> GetBook(int id)
{
    try
    {
        var book = await _repository.GetByIdAsync(id);
        if (book == null) return NotFound();
        return Ok(_mapper.Map<BookDto>(book));
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error getting book");
        return StatusCode(500, "Internal server error");
    }
}

[HttpPost]
public async Task<ActionResult<BookDto>> CreateBook(CreateBookDto dto)
{
    try
    {
        var book = _mapper.Map<Book>(dto);
        var created = await _repository.AddAsync(book);
        return CreatedAtAction(nameof(GetBook), new { id = created.Id }, created);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error creating book");
        return StatusCode(500, "Internal server error");
    }
}

// Every action needs try-catch! ❌
```

**Problems:**
- Code duplication
- Inconsistent error responses
- Controllers are bloated
- Easy to forget try-catch
- Hard to maintain

## The Solution: Middleware

### Clean Controllers

```csharp
[HttpGet("{id}")]
public async Task<ActionResult<BookDto>> GetBook(int id)
{
    var book = await _repository.GetByIdAsync(id);
    
    if (book == null)
    {
        throw new NotFoundException($"Book with ID {id} not found");
    }
    
    return Ok(_mapper.Map<BookDto>(book));
}

[HttpPost]
public async Task<ActionResult<BookDto>> CreateBook(CreateBookDto dto)
{
    var book = _mapper.Map<Book>(dto);
    var created = await _repository.AddAsync(book);
    return CreatedAtAction(nameof(GetBook), new { id = created.Id }, created);
}

// No try-catch needed! Middleware catches everything ✅
```

## Node.js Analogy

**Express.js Error Middleware:**
```javascript
// Error handler middleware
app.use((err, req, res, next) => {
  console.error(err.stack);
  
  if (err.name === 'NotFoundError') {
    return res.status(404).json({ message: err.message });
  }
  
  if (err.name === 'ValidationError') {
    return res.status(400).json({ message: err.message });
  }
  
  res.status(500).json({ message: 'Internal server error' });
});

// In routes
app.get('/books/:id', async (req, res, next) => {
  try {
    const book = await Book.findByPk(req.params.id);
    if (!book) throw new NotFoundError('Book not found');
    res.json(book);
  } catch (err) {
    next(err); // Pass to error middleware
  }
});
```

## Implementation

### Step 1: Create Custom Exception Classes

```csharp
// Exceptions/NotFoundException.cs
namespace api.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message)
        {
        }
        
        public NotFoundException(string message, Exception innerException) 
            : base(message, innerException)
        {
        }
    }
}

// Exceptions/BadRequestException.cs
namespace api.Exceptions
{
    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message)
        {
        }
    }
}

// Exceptions/ValidationException.cs
namespace api.Exceptions
{
    public class ValidationException : Exception
    {
        public IDictionary<string, string[]> Errors { get; }
        
        public ValidationException(IDictionary<string, string[]> errors)
            : base("One or more validation errors occurred")
        {
            Errors = errors;
        }
    }
}

// Exceptions/UnauthorizedException.cs
namespace api.Exceptions
{
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message) : base(message)
        {
        }
    }
}
```

### Step 2: Create Error Response Model

```csharp
// Models/ErrorResponse.cs
namespace api.Models
{
    public class ErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public IDictionary<string, string[]>? Errors { get; set; }
        public string? StackTrace { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? Path { get; set; }
    }
}
```

### Step 3: Create Middleware

```csharp
// Middleware/ExceptionHandlingMiddleware.cs
using System.Net;
using System.Text.Json;
using api.Exceptions;
using api.Models;

namespace api.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IHostEnvironment _env;
        
        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }
        
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // Call next middleware
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }
        
        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            
            var response = new ErrorResponse
            {
                Timestamp = DateTime.UtcNow,
                Path = context.Request.Path
            };
            
            switch (exception)
            {
                case NotFoundException notFoundEx:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    response.Message = notFoundEx.Message;
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    break;
                
                case BadRequestException badRequestEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response.Message = badRequestEx.Message;
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    break;
                
                case ValidationException validationEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response.Message = validationEx.Message;
                    response.Errors = validationEx.Errors;
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    break;
                
                case UnauthorizedException unauthorizedEx:
                    response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response.Message = unauthorizedEx.Message;
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    break;
                
                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response.Message = "An internal server error occurred";
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    
                    // Only show details in development
                    if (_env.IsDevelopment())
                    {
                        response.Message = exception.Message;
                        response.StackTrace = exception.StackTrace;
                    }
                    break;
            }
            
            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = _env.IsDevelopment()
            });
            
            await context.Response.WriteAsync(json);
        }
    }
}
```

### Step 4: Register in Program.cs

```csharp
using api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Register services...
builder.Services.AddControllers();

var app = builder.Build();

// Add exception handling middleware FIRST (before other middleware)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Other middleware...
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

**Important: Middleware order matters!** Exception handler should be first.

## Using in Controllers

### Throwing Custom Exceptions

```csharp
[HttpGet("{id}")]
public async Task<ActionResult<BookDto>> GetBook(int id)
{
    var book = await _repository.GetByIdAsync(id);
    
    if (book == null)
    {
        throw new NotFoundException($"Book with ID {id} not found");
    }
    
    var bookDto = _mapper.Map<BookDto>(book);
    return Ok(bookDto);
}

[HttpPost]
public async Task<ActionResult<BookDto>> CreateBook(CreateBookDto dto)
{
    if (await _repository.ISBNExistsAsync(dto.ISBN))
    {
        throw new BadRequestException("ISBN already exists");
    }
    
    var book = _mapper.Map<Book>(dto);
    var created = await _repository.AddAsync(book);
    var bookDto = _mapper.Map<BookDto>(created);
    
    return CreatedAtAction(nameof(GetBook), new { id = created.Id }, bookDto);
}

[HttpDelete("{id}")]
public async Task<IActionResult> DeleteBook(int id)
{
    var book = await _repository.GetByIdAsync(id);
    
    if (book == null)
    {
        throw new NotFoundException($"Book with ID {id} not found");
    }
    
    if (book.Loans.Any(l => l.ReturnDate == null))
    {
        throw new BadRequestException("Cannot delete book that is currently loaned");
    }
    
    await _repository.DeleteAsync(id);
    return NoContent();
}
```

## Error Response Examples

### 404 Not Found

**Request:**
```
GET /api/books/999
```

**Response:**
```json
{
  "statusCode": 404,
  "message": "Book with ID 999 not found",
  "timestamp": "2025-11-16T14:30:00Z",
  "path": "/api/books/999"
}
```

### 400 Bad Request

**Request:**
```
POST /api/books
{ "isbn": "1234567890" } // ISBN already exists
```

**Response:**
```json
{
  "statusCode": 400,
  "message": "ISBN already exists",
  "timestamp": "2025-11-16T14:30:00Z",
  "path": "/api/books"
}
```

### 400 Validation Error

**Request:**
```
POST /api/books
{ "title": "", "isbn": "123" }
```

**Response:**
```json
{
  "statusCode": 400,
  "message": "One or more validation errors occurred",
  "errors": {
    "Title": ["Title is required"],
    "ISBN": ["ISBN must be 10 or 13 digits"]
  },
  "timestamp": "2025-11-16T14:30:00Z",
  "path": "/api/books"
}
```

### 500 Internal Server Error (Development)

**Response:**
```json
{
  "statusCode": 500,
  "message": "Object reference not set to an instance of an object",
  "stackTrace": "at api.Controllers.BooksController.GetBook(Int32 id) in C:\\api\\Controllers\\BooksController.cs:line 42\r\n   at ...",
  "timestamp": "2025-11-16T14:30:00Z",
  "path": "/api/books/5"
}
```

### 500 Internal Server Error (Production)

**Response:**
```json
{
  "statusCode": 500,
  "message": "An internal server error occurred",
  "timestamp": "2025-11-16T14:30:00Z",
  "path": "/api/books/5"
}
```

## How Middleware Works

### Request Pipeline

```
┌─────────────────────────────────────────────────────────────┐
│                     HTTP REQUEST                            │
└─────────────────────┬───────────────────────────────────────┘
                      │
                      ▼
┌─────────────────────────────────────────────────────────────┐
│          ExceptionHandlingMiddleware (try)                  │
│                                                             │
│  ┌───────────────────────────────────────────────────────┐ │
│  │              Authentication Middleware                 │ │
│  │                                                        │ │
│  │  ┌──────────────────────────────────────────────────┐ │ │
│  │  │          Authorization Middleware              │ │ │
│  │  │                                                │ │ │
│  │  │  ┌──────────────────────────────────────────┐ │ │ │
│  │  │  │         Routing Middleware             │ │ │ │
│  │  │  │                                        │ │ │ │
│  │  │  │  ┌──────────────────────────────────┐ │ │ │ │
│  │  │  │  │      Controller Action        │ │ │ │ │
│  │  │  │  │                                │ │ │ │ │
│  │  │  │  │  throw new NotFoundException  │ │ │ │ │
│  │  │  │  │            ↓                   │ │ │ │ │
│  │  │  │  └────────────┼───────────────────┘ │ │ │ │
│  │  │  │               ↓                     │ │ │ │
│  │  │  └───────────────┼─────────────────────┘ │ │ │
│  │  │                  ↓                       │ │ │
│  │  └──────────────────┼───────────────────────┘ │ │
│  │                     ↓                         │ │
│  └─────────────────────┼───────────────────────────┘ │
│                        ↓                             │
│          ExceptionHandlingMiddleware (catch)         │
│          - Log exception                             │
│          - Determine status code                     │
│          - Build error response                      │
└─────────────────────┬───────────────────────────────────────┘
                      │
                      ▼
┌─────────────────────────────────────────────────────────────┐
│                  HTTP RESPONSE (400/404/500)                │
│                  { error details }                          │
└─────────────────────────────────────────────────────────────┘
```

### Code Flow

```csharp
public async Task InvokeAsync(HttpContext context)
{
    try
    {
        await _next(context); // Call next middleware/controller
        // ↑ Exception thrown in controller bubbles up here
    }
    catch (Exception ex)
    {
        // Catch ALL unhandled exceptions
        await HandleExceptionAsync(context, ex);
    }
}
```

## Advanced Scenarios

### Logging Different Levels

```csharp
private async Task HandleExceptionAsync(HttpContext context, Exception exception)
{
    switch (exception)
    {
        case NotFoundException:
            _logger.LogWarning(exception, "Resource not found");
            // Don't log full stack trace for expected exceptions
            break;
        
        case BadRequestException:
            _logger.LogWarning(exception, "Bad request");
            break;
        
        default:
            _logger.LogError(exception, "Unhandled exception");
            // Log full details for unexpected errors
            break;
    }
    
    // Build response...
}
```

### Adding Request Details

```csharp
private async Task HandleExceptionAsync(HttpContext context, Exception exception)
{
    var response = new ErrorResponse
    {
        StatusCode = (int)HttpStatusCode.InternalServerError,
        Message = "An error occurred",
        Timestamp = DateTime.UtcNow,
        Path = context.Request.Path,
        Method = context.Request.Method,
        QueryString = context.Request.QueryString.ToString(),
        TraceId = context.TraceIdentifier
    };
    
    // ... handle exception
}
```

### Correlation IDs

```csharp
public class ErrorResponse
{
    public string CorrelationId { get; set; } = Guid.NewGuid().ToString();
    // ...
}

// In middleware
var response = new ErrorResponse
{
    CorrelationId = context.TraceIdentifier,
    // ...
};

_logger.LogError(exception, 
    "Error occurred. CorrelationId: {CorrelationId}", 
    response.CorrelationId);
```

### Problem Details (RFC 7807)

```csharp
using Microsoft.AspNetCore.Mvc;

private async Task HandleExceptionAsync(HttpContext context, Exception exception)
{
    var problemDetails = new ProblemDetails
    {
        Status = (int)HttpStatusCode.InternalServerError,
        Title = "An error occurred",
        Detail = exception.Message,
        Instance = context.Request.Path
    };
    
    switch (exception)
    {
        case NotFoundException:
            problemDetails.Status = (int)HttpStatusCode.NotFound;
            problemDetails.Title = "Resource not found";
            break;
        // ...
    }
    
    context.Response.StatusCode = problemDetails.Status.Value;
    context.Response.ContentType = "application/problem+json";
    
    await context.Response.WriteAsJsonAsync(problemDetails);
}
```

## Best Practices

### 1. Specific Exception Types

```csharp
// ✅ GOOD - specific exceptions
throw new NotFoundException($"Book {id} not found");
throw new BadRequestException("ISBN already exists");

// ❌ BAD - generic exceptions
throw new Exception("Error occurred");
```

### 2. Meaningful Messages

```csharp
// ✅ GOOD - descriptive
throw new NotFoundException($"Book with ID {id} not found");

// ❌ BAD - vague
throw new NotFoundException("Not found");
```

### 3. Don't Expose Sensitive Info in Production

```csharp
if (_env.IsDevelopment())
{
    response.Message = exception.Message;
    response.StackTrace = exception.StackTrace;
}
else
{
    response.Message = "An internal server error occurred";
    // No stack trace in production
}
```

### 4. Log Appropriately

```csharp
// ✅ GOOD - log with context
_logger.LogError(exception, 
    "Error creating book. ISBN: {ISBN}, User: {User}", 
    dto.ISBN, 
    context.User.Identity?.Name);

// ❌ BAD - no context
_logger.LogError(exception, "Error");
```

### 5. Use Correct Status Codes

| Exception | Status Code | When to Use |
|-----------|-------------|-------------|
| `NotFoundException` | 404 | Resource doesn't exist |
| `BadRequestException` | 400 | Invalid input |
| `ValidationException` | 400 | Validation failed |
| `UnauthorizedException` | 401 | Not authenticated |
| `ForbiddenException` | 403 | Not authorized |
| `ConflictException` | 409 | Resource conflict |
| Generic `Exception` | 500 | Unexpected errors |

## Testing Exception Handling

```csharp
[Fact]
public async Task GetBook_ThrowsNotFoundException_Returns404()
{
    // Arrange
    var mockRepo = new Mock<IBookRepository>();
    mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
        .ReturnsAsync((Book?)null);
    
    var controller = new BooksController(mockRepo.Object, _mapper);
    
    // Act & Assert
    var exception = await Assert.ThrowsAsync<NotFoundException>(
        () => controller.GetBook(999)
    );
    
    Assert.Equal("Book with ID 999 not found", exception.Message);
}
```

## Summary

- **Global Exception Handling** = Centralized error management
- **Middleware** = Catches all unhandled exceptions
- **Custom Exceptions** = Specific exception types for different scenarios
- **Clean Controllers** = No try-catch needed
- **Consistent Responses** = All errors formatted the same way
- **Environment-Aware** = Show details in dev, hide in production
- **Logging** = All errors logged with context
- **Benefits**: DRY, maintainable, consistent, secure
- **Register First** = Middleware should be first in pipeline
- **HTTP Status Codes** = Use appropriate codes for each exception type


