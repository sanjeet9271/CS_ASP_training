# Clean Architecture Pattern

## Overview

Our application follows the **Clean Architecture** pattern (also known as **Onion Architecture** or **Hexagonal Architecture**). This architectural pattern promotes separation of concerns, testability, and maintainability by organizing code into distinct layers with clear dependencies.

## Core Principles

1. **Dependency Rule**: Dependencies flow inward. Outer layers depend on inner layers, never the reverse.
2. **Independence**: Business logic is independent of frameworks, UI, databases, and external agencies.
3. **Testability**: Business logic can be tested without UI, database, or external elements.
4. **Framework Independence**: The architecture doesn't depend on specific frameworks.

## Our Layer Structure

```
api/
├── API/                          (Presentation Layer)
│   ├── Controllers/             # API endpoints
│   └── Middleware/              # HTTP pipeline middleware
│
├── Application/                  (Application Layer)
│   ├── DTOs/                    # Data Transfer Objects
│   │   └── Auth/               # Authentication DTOs
│   ├── Interfaces/              # Contracts/Abstractions
│   ├── Services/                # Application services (TokenService)
│   ├── Validators/              # FluentValidation validators
│   ├── Mappings/                # AutoMapper profiles
│   └── Helpers/                 # Query objects, utilities
│
├── Core/                         (Domain Layer)
│   ├── Models/                  # Domain entities
│   │   ├── Book.cs
│   │   ├── Member.cs
│   │   ├── Loan.cs
│   │   ├── Category.cs
│   │   ├── BookCategories.cs
│   │   ├── Review.cs
│   │   └── AppUser.cs
│   └── Exceptions/              # Custom domain exceptions
│       ├── NotFoundException.cs
│       ├── BadRequestException.cs
│       └── UnauthorizedException.cs
│
└── Infrastructure/               (Infrastructure Layer)
    ├── Data/                    # Database context & migrations
    │   ├── AppDbContext.cs
    │   ├── DbSeeder.cs
    │   ├── IdentitySeeder.cs
    │   └── Migrations/
    └── Repositories/            # Data access implementations
        ├── Repository.cs
        ├── BookRepository.cs
        └── MemberRepository.cs
```

## Layer Responsibilities

### 1. **API Layer** (Presentation)
**Namespace**: `api.API.*`

**Purpose**: Entry point for HTTP requests, handles presentation concerns

**Responsibilities**:
- Define HTTP endpoints (Controllers)
- Handle HTTP pipeline (Middleware)
- Request/Response formatting
- Route configuration
- Authentication & Authorization attributes

**Components**:
- `Controllers/` - REST API endpoints (BooksController, MembersController, LoansController, etc.)
- `Middleware/` - Exception handling, logging, etc.
- `Program.cs` - Application configuration and startup

**Dependencies**: Can depend on Application, Core, and Infrastructure layers

---

### 2. **Application Layer** (Application/Business Rules)
**Namespace**: `api.Application.*`

**Purpose**: Orchestrates business use cases and application-specific business rules

**Responsibilities**:
- Define application interfaces/contracts
- Implement application services
- Define DTOs for data transfer
- Validate input data
- Map between domain models and DTOs

**Components**:
- `DTOs/` - Data Transfer Objects for API communication
  - Separates internal models from external contracts
  - Example: `BookDto`, `CreateBookDto`, `UpdateBookDto`
- `Interfaces/` - Contracts for repositories and services
  - `IRepository<T>`, `IBookRepository`, `ITokenService`
- `Services/` - Application services (e.g., `TokenService` for JWT generation)
- `Validators/` - FluentValidation rules for DTOs
- `Mappings/` - AutoMapper profiles for model mapping
- `Helpers/` - Query objects, pagination, filtering logic

**Dependencies**: Can depend only on Core layer

---

### 3. **Core Layer** (Domain/Enterprise Business Rules)
**Namespace**: `api.Core.*`

**Purpose**: Contains enterprise business logic and domain entities

**Responsibilities**:
- Define domain entities/models
- Define domain business rules
- Define custom domain exceptions
- No external dependencies

**Components**:
- `Models/` - Domain entities
  - `Book` - Book aggregate with properties and relationships
  - `Member` - Member entity
  - `Loan` - Loan entity with business rules (due dates, fines)
  - `Category` - Category entity
  - `BookCategories` - Many-to-many join entity
  - `Review` - Review entity
  - `AppUser` - Identity user entity
- `Exceptions/` - Domain-specific exceptions
  - `NotFoundException`
  - `BadRequestException`
  - `UnauthorizedException`

**Dependencies**: Should have NO dependencies on other layers (only framework dependencies)

---

### 4. **Infrastructure Layer** (External Concerns)
**Namespace**: `api.Infrastructure.*`

**Purpose**: Implements interfaces defined in Application layer, handles external concerns

**Responsibilities**:
- Database access
- External API calls
- File system operations
- Email services
- Third-party integrations

**Components**:
- `Data/` - Entity Framework Core DbContext and database concerns
  - `AppDbContext.cs` - EF Core context, relationship configuration
  - `DbSeeder.cs` - Seed sample data
  - `IdentitySeeder.cs` - Seed roles and users
  - `Migrations/` - EF Core migrations
- `Repositories/` - Concrete implementations of repository interfaces
  - `Repository<T>` - Generic repository implementation
  - `BookRepository` - Book-specific queries
  - `MemberRepository` - Member-specific queries

**Dependencies**: Can depend on Application and Core layers

---

## Dependency Flow

```
API Layer
   ↓
Application Layer
   ↓
Core Layer (No dependencies)
   ↑
Infrastructure Layer
```

- **API** depends on Application, Core, and Infrastructure
- **Application** depends on Core only
- **Core** depends on nothing (framework only)
- **Infrastructure** depends on Application and Core

---

## Benefits of This Architecture

### 1. **Testability**
- Business logic in Core can be tested without database or external dependencies
- Application services can be tested with mocked repositories
- Controllers can be tested with mocked services

### 2. **Maintainability**
- Clear separation of concerns
- Easy to locate and modify code
- Changes in one layer don't affect others (if done correctly)

### 3. **Flexibility**
- Easy to swap implementations (e.g., change database from SQLite to PostgreSQL)
- Can replace entire frameworks without touching business logic
- Can add new presentation layers (e.g., gRPC, GraphQL) without changing business logic

### 4. **Scalability**
- Each layer can be scaled independently
- Can split into microservices by separating layers
- Clear boundaries make it easier to distribute work among teams

### 5. **Framework Independence**
- Business logic doesn't depend on specific frameworks
- Can upgrade or replace frameworks with minimal impact

---

## Example: Adding a New Feature

Let's say we want to add a "Book Rating" feature:

### Step 1: Core Layer (Domain)
```csharp
// Core/Models/BookRating.cs
namespace api.Core.Models
{
    public class BookRating
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public int Rating { get; set; } // 1-5
        public DateTime RatedAt { get; set; }
        
        // Navigation properties
        public Book Book { get; set; } = null!;
        public Member Member { get; set; } = null!;
    }
}
```

### Step 2: Application Layer
```csharp
// Application/DTOs/BookRatingDto.cs
namespace api.Application.DTOs
{
    public class CreateBookRatingDto
    {
        public int BookId { get; set; }
        public int Rating { get; set; }
    }
}

// Application/Interfaces/IBookRatingRepository.cs
namespace api.Application.Interfaces
{
    public interface IBookRatingRepository : IRepository<BookRating>
    {
        Task<double> GetAverageRatingAsync(int bookId);
    }
}
```

### Step 3: Infrastructure Layer
```csharp
// Infrastructure/Repositories/BookRatingRepository.cs
namespace api.Infrastructure.Repositories
{
    public class BookRatingRepository : Repository<BookRating>, IBookRatingRepository
    {
        public BookRatingRepository(AppDbContext context) : base(context) { }
        
        public async Task<double> GetAverageRatingAsync(int bookId)
        {
            return await _dbSet
                .Where(r => r.BookId == bookId)
                .AverageAsync(r => r.Rating);
        }
    }
}
```

### Step 4: API Layer
```csharp
// API/Controllers/BookRatingsController.cs
namespace api.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookRatingsController : ControllerBase
    {
        private readonly IBookRatingRepository _repository;
        
        [HttpPost]
        public async Task<ActionResult> RateBook(CreateBookRatingDto dto)
        {
            // Implementation
        }
    }
}
```

---

## Common Patterns Used

### 1. **Repository Pattern**
- Abstracts data access logic
- Defined in Application layer (`IRepository<T>`)
- Implemented in Infrastructure layer (`Repository<T>`)

### 2. **DTO Pattern**
- Separates internal models from external contracts
- DTOs in Application layer
- Mapped using AutoMapper

### 3. **Dependency Injection**
- All dependencies injected through constructors
- Configured in `Program.cs`
- Promotes loose coupling and testability

### 4. **Unit of Work Pattern** (Implicit)
- DbContext acts as Unit of Work
- Manages transactions and change tracking

---

## Best Practices

1. **Never skip layers**: Always follow the dependency flow
2. **Keep Core pure**: No framework dependencies in Core (except basic .NET types)
3. **Use interfaces**: Define contracts in Application, implement in Infrastructure
4. **DTOs for boundaries**: Never expose domain entities directly through API
5. **Validation**: Validate in Application layer using FluentValidation
6. **Exception handling**: Domain exceptions in Core, handled in API middleware
7. **Configuration**: Keep in API layer (Program.cs, appsettings.json)

---

## Comparison with Other Architectures

### vs. N-Tier Architecture
- **N-Tier**: Layers depend on layers directly below (tight coupling)
- **Clean**: Dependencies point inward toward Core (loose coupling)

### vs. MVC
- **MVC**: Primarily presentation pattern
- **Clean**: Full application architecture covering all layers

### vs. Microservices
- **Microservices**: Service-oriented, distributed
- **Clean**: Can be used within each microservice

---

## Migration Path

If you're moving from traditional layered architecture:

1. **Start with Core**: Move domain models to Core layer
2. **Define interfaces**: Create Application layer interfaces
3. **Move repositories**: Implement interfaces in Infrastructure
4. **Refactor controllers**: Update to use Application layer
5. **Add DTOs**: Create DTOs and mapping profiles
6. **Clean dependencies**: Ensure dependency flow is correct

---

## Conclusion

Clean Architecture provides a solid foundation for building maintainable, testable, and scalable applications. By following the dependency rule and keeping business logic independent of external concerns, we create systems that are:

- Easy to test
- Easy to modify
- Easy to understand
- Resistant to technical debt
- Ready for future changes

This architecture requires more upfront structure but pays dividends as the application grows in complexity.

