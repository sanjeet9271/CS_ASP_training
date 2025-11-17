# ASP.NET Core Web API - Knowledge Base

Welcome to your comprehensive ASP.NET Core learning guide! This knowledge base documents all the key concepts we've explored in building a Library Management System API.

## 📚 Table of Contents

### Foundation Concepts

1. **[ASP.NET Core Basics](01-ASP-NET-Core-Basics.md)**
   - What is ASP.NET Core?
   - Node.js analogies
   - Project structure
   - Entry point (`Program.cs`)
   - Configuration files

2. **[Models and Entity Framework](02-Models-and-Entity-Framework.md)**
   - What are models?
   - Properties and data types
   - Data annotations and validation
   - Entity Framework Core (ORM)
   - Navigation properties

3. **[DbContext](03-DbContext.md)**
   - What is DbContext?
   - DbSet<T> representing tables
   - Configuration and connection strings
   - OnModelCreating and relationships
   - CRUD operations

4. **[Migrations](04-Migrations.md)**
   - Version control for database schema
   - Creating and applying migrations
   - Migration workflow
   - Common commands
   - Best practices

5. **[Controllers](05-Controllers.md)**
   - HTTP request handlers
   - Route templates
   - HTTP methods (GET, POST, PUT, DELETE)
   - ActionResult and status codes
   - Route parameters vs query parameters

### Architecture Patterns

6. **[DTOs (Data Transfer Objects)](06-DTOs-Data-Transfer-Objects.md)**
   - Why use DTOs?
   - Separation of concerns
   - Security benefits
   - Read, Create, and Update DTOs
   - DTO naming conventions

7. **[AutoMapper](07-AutoMapper.md)**
   - Automatic object-to-object mapping
   - Setup and configuration
   - Mapping profiles
   - Custom property mapping
   - Using with navigation properties

8. **[Repository Pattern](08-Repository-Pattern.md)**
   - Abstracting data access
   - Generic vs specific repositories
   - Benefits: reusability, testability
   - Interface-based design
   - Dependency injection integration

9. **[Dependency Injection](09-Dependency-Injection.md)**
   - What is DI?
   - Service lifetimes (Transient, Scoped, Singleton)
   - Registering services
   - Constructor injection
   - Benefits for testing

### Database Relationships

10. **[Navigation Properties and Relationships](10-Navigation-Properties-and-Relationships.md)**
    - One-to-Many relationships
    - Many-to-Many relationships
    - One-to-One relationships
    - Foreign keys
    - Configuring with Fluent API
    - Delete behaviors

11. **[Include() and Eager Loading](11-Include-and-Eager-Loading.md)**
    - What is eager loading?
    - Include() method
    - ThenInclude() for nested data
    - N+1 query problem
    - Filtered includes
    - Performance considerations

### Query Optimization

12. **[AsQueryable vs ToListAsync](12-AsQueryable-vs-ToListAsync.md)**
    - Building SQL queries
    - IQueryable vs IEnumerable
    - When to execute queries
    - Dynamic query building
    - Performance impact

13. **[Filtering](13-Filtering.md)**
    - Query parameters
    - QueryObject pattern
    - Common filter operations
    - Dynamic filtering
    - Database vs application filtering

14. **[Sorting](14-Sorting.md)**
    - OrderBy and OrderByDescending
    - ThenBy for multiple columns
    - Dynamic sorting
    - Ternary operator
    - Order of operations

15. **[Pagination](15-Pagination.md)**
    - Skip and Take
    - Pagination formula
    - Page number and page size
    - Total count and metadata
    - Performance benefits

### Advanced Topics

16. **[FluentValidation](16-FluentValidation.md)**
    - What is FluentValidation?
    - Advantages over Data Annotations
    - Automatic validation
    - Async validation (database checks)
    - Complex validation rules
    - Dependency injection
    - Custom validators
    - Testing validators

17. **[Global Exception Handling](17-Global-Exception-Handling.md)**
    - What is middleware?
    - Centralized error handling
    - Custom exception types
    - Error response models
    - Logging exceptions
    - Environment-aware responses
    - Production vs development
    - Status codes

### Authentication & Security

18. **[Identity Setup](18-Identity-Setup.md)**
    - What is ASP.NET Core Identity?
    - AppUser model (IdentityUser)
    - IdentityDbContext configuration
    - JWT configuration
    - UserManager and SignInManager
    - Roles vs Claims
    - Password hashing
    - Security best practices

19. **[Register Endpoint](19-Register-Endpoint.md)**
    - User registration flow
    - RegisterDto and validation
    - UserManager.CreateAsync()
    - Automatic password hashing
    - Role assignment
    - Transaction safety (rollback)
    - Error handling with IdentityResult
    - Testing registration

20. **[TokenService - JWT](20-TokenService-JWT.md)**
    - What is JWT?
    - JWT structure (header, payload, signature)
    - Claims (identity cards)
    - Symmetric security key
    - Token generation
    - Token validation
    - Using tokens in requests
    - Security best practices

21. **[Login Endpoint](21-Login-Endpoint.md)**
    - User login flow
    - LoginDto
    - Finding users (UserManager)
    - Password verification (SignInManager)
    - CheckPasswordSignInAsync()
    - Account lockout (optional)
    - Role-based authorization
    - Security considerations

## 🎯 Learning Path

### For Beginners (Start Here)

1. Start with **ASP.NET Core Basics** to understand the framework
2. Learn about **Models and Entity Framework** for database entities
3. Understand **DbContext** for database operations
4. Practice **Migrations** to manage schema changes
5. Build **Controllers** to handle HTTP requests

### Intermediate (Architecture)

6. Implement **DTOs** for API data transfer
7. Use **AutoMapper** to reduce boilerplate
8. Apply **Repository Pattern** for clean architecture
9. Master **Dependency Injection** for loose coupling
10. Configure **Navigation Properties and Relationships**

### Advanced (Performance & Production)

11. Master **Include()** for loading related data
12. Understand **AsQueryable vs ToListAsync** for efficient queries
13. Implement **Filtering** for search functionality
14. Add **Sorting** for ordered results
15. Apply **Pagination** for large datasets
16. Use **FluentValidation** for complex validation
17. Implement **Global Exception Handling** for robust error management

### Authentication & Security

18. Set up **Identity** for user management
19. Create **Register Endpoint** for new users
20. Build **TokenService** for JWT generation
21. Implement **Login Endpoint** for authentication

## 🚀 Quick Reference

### Common Patterns

**Creating an Entity:**
```csharp
var book = new Book { Title = "1984", Author = "Orwell" };
_context.Books.Add(book);
await _context.SaveChangesAsync();
```

**Querying with Filters:**
```csharp
var query = _context.Books.AsQueryable();
query = query.Where(b => !b.IsDeleted);
if (!string.IsNullOrEmpty(title))
    query = query.Where(b => b.Title.Contains(title));
var books = await query.ToListAsync();
```

**Complete Query (Filter + Sort + Paginate):**
```csharp
var books = await _context.Books
    .Where(b => !b.IsDeleted && b.IsAvailable)  // Filter
    .OrderBy(b => b.Title)                       // Sort
    .Skip((pageNumber - 1) * pageSize)          // Paginate
    .Take(pageSize)
    .ToListAsync();                              // Execute
```

**Loading Related Data:**
```csharp
var reviews = await _context.Reviews
    .Include(r => r.Member)        // Eager load Member
    .Include(r => r.Book)          // Eager load Book
    .Where(r => r.BookId == bookId)
    .ToListAsync();
```

## 📖 Our Library Management System

Throughout these guides, we built a complete Library Management System with:

**Models:**
- `Book` - Books in the library
- `Member` - Library members
- `Loan` - Book loans
- `Review` - Book reviews by members

**Features:**
- ✅ CRUD operations for Books and Members
- ✅ Book reviews with ratings and comments
- ✅ Soft delete (IsDeleted flag)
- ✅ Filtering (search by title, author, ISBN)
- ✅ Sorting (by title, author, rating)
- ✅ Pagination (page number and size)
- ✅ Validation (ISBN format, email uniqueness)
- ✅ Relationships (Books ↔ Reviews ↔ Members)
- ✅ Authorization (members can only edit own reviews)
- ✅ User authentication (Register/Login with JWT)
- ✅ Role-based authorization (Admin, Librarian, Member)
- ✅ Password hashing and security
- ✅ Token-based API authentication

## 🔗 Node.js Analogies

Each guide includes Node.js/Sequelize analogies to help you understand concepts:

| ASP.NET Core | Node.js Equivalent |
|--------------|-------------------|
| `Program.cs` | `server.js`, `index.js` |
| `appsettings.json` | `.env` file |
| `.csproj` | `package.json` |
| Entity Framework | Sequelize, TypeORM, Prisma |
| DbContext | Sequelize instance |
| Controllers | Express routes |
| Dependency Injection | Awilix, InversifyJS |
| `AsQueryable()` | Query builders |
| `Include()` | `include` in Sequelize |

## 💡 Key Takeaways

1. **C# is strongly typed** - Declare types explicitly
2. **EF Core generates SQL** - From LINQ queries
3. **Always use AsQueryable()** - For dynamic queries
4. **Let the database work** - Filter, sort, paginate in SQL
5. **Use DTOs** - Don't expose models directly
6. **Repository Pattern** - Abstract data access
7. **Dependency Injection** - Inject dependencies
8. **Include() for relationships** - Avoid N+1 queries
9. **Order matters** - Filter → Sort → Paginate → Execute

## 🛠️ Common Commands

```bash
# Run application
dotnet run

# Build project
dotnet build

# Install package
dotnet add package PackageName

# Create migration
dotnet ef migrations add MigrationName

# Apply migrations
dotnet ef database update

# Remove last migration
dotnet ef migrations remove

# List migrations
dotnet ef migrations list
```

## 📚 Next Steps

1. **Practice** - Build your own API with these patterns
2. **Authentication** - Add JWT authentication
3. **Testing** - Write unit and integration tests
4. **Deployment** - Deploy to Azure, AWS, or Docker
5. **Advanced Topics** - Caching, logging, monitoring

## 🎓 Resources

- [Official ASP.NET Core Docs](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core Docs](https://docs.microsoft.com/en-us/ef/core/)
- [AutoMapper Docs](https://docs.automapper.org/)
- [Swagger/OpenAPI](https://swagger.io/)

---

**Happy Coding!** 🚀

Remember: Every expert was once a beginner. Take it one concept at a time, practice regularly, and you'll master ASP.NET Core Web APIs!

