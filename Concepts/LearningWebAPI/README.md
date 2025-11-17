# Learning Web API

A playground for learning and testing ASP.NET Core Web API concepts.

## 🚀 How to Run

```bash
cd Concepts/LearningWebAPI
dotnet run
```

Then navigate to: `https://localhost:5001/swagger`

## 📚 What You Can Learn Here

### **1. Controllers**
- HTTP methods (GET, POST, PUT, DELETE)
- Route templates
- Action results
- Model binding

### **2. Middleware**
- Request pipeline
- Custom middleware
- Exception handling
- Logging

### **3. Dependency Injection**
- Service lifetimes
- Registering services
- Constructor injection
- Interface-based design

### **4. Entity Framework Core**
- DbContext
- Migrations
- CRUD operations
- Relationships

### **5. Authentication & Authorization**
- JWT tokens
- Identity
- [Authorize] attributes
- Claims and roles

## 📁 Project Structure

```
LearningWebAPI/
├── Program.cs              # Entry point
├── Controllers/            # API endpoints
│   └── WeatherForecastController.cs
├── Models/                 # Create this for practice
│   └── Student.cs
├── Data/                   # Create this for EF Core
│   └── AppDbContext.cs
├── Services/               # Create this for business logic
│   └── IStudentService.cs
└── appsettings.json        # Configuration
```

## 💡 Example Usage

### **Creating a Simple Controller:**

```csharp
// Controllers/StudentsController.cs
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    // GET: api/students
    [HttpGet]
    public ActionResult<IEnumerable<string>> GetStudents()
    {
        var students = new[] { "Alice", "Bob", "Charlie" };
        return Ok(students);
    }

    // GET: api/students/5
    [HttpGet("{id}")]
    public ActionResult<string> GetStudent(int id)
    {
        return Ok($"Student {id}");
    }

    // POST: api/students
    [HttpPost]
    public ActionResult CreateStudent(string name)
    {
        return CreatedAtAction(nameof(GetStudent), new { id = 1 }, name);
    }
}
```

### **Testing with Swagger:**

1. Run the app: `dotnet run`
2. Open: `https://localhost:5001/swagger`
3. Try different endpoints
4. See request/response in real-time

## 🎯 Practice Ideas

### **1. Build a Simple API:**
```
Students API:
- GET    /api/students           (Get all)
- GET    /api/students/{id}      (Get by ID)
- POST   /api/students           (Create)
- PUT    /api/students/{id}      (Update)
- DELETE /api/students/{id}      (Delete)
```

### **2. Add Entity Framework:**
```csharp
// Install packages
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design

// Create DbContext
public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }
}

// Create migration
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### **3. Add Validation:**
```csharp
public class Student
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; }
    
    [Range(18, 100)]
    public int Age { get; set; }
}
```

### **4. Add Middleware:**
```csharp
// Custom logging middleware
app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Path}");
    await next();
    Console.WriteLine($"Response: {context.Response.StatusCode}");
});
```

### **5. Add Authentication:**
```csharp
// Add JWT authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { /* ... */ });

// Protect endpoints
[Authorize]
[HttpGet]
public ActionResult GetProtectedData()
{
    return Ok("Secret data!");
}
```

## 🧪 Testing Endpoints

### **Using curl:**
```bash
# GET request
curl https://localhost:5001/api/students

# POST request
curl -X POST https://localhost:5001/api/students \
  -H "Content-Type: application/json" \
  -d '{"name":"John Doe","age":25}'
```

### **Using Postman:**
1. Import API
2. Set base URL: `https://localhost:5001`
3. Test endpoints
4. Save requests in collections

### **Using Swagger UI:**
1. Navigate to `/swagger`
2. Click "Try it out"
3. Enter parameters
4. Click "Execute"
5. See response

## 📦 Useful Packages

```bash
# Entity Framework
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design

# AutoMapper
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection

# FluentValidation
dotnet add package FluentValidation.AspNetCore

# Swagger (already included in template)
dotnet add package Swashbuckle.AspNetCore

# JWT Authentication
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
```

## 🔗 Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [EF Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [Web API Tutorial](https://docs.microsoft.com/en-us/aspnet/core/tutorials/first-web-api)
- [Swagger/OpenAPI](https://swagger.io/)

## 💡 Tips

1. **Always use Swagger** - It's the fastest way to test APIs
2. **Use SQLite for learning** - No installation needed
3. **Practice with Postman** - Industry-standard tool
4. **Read the documentation** - Official docs are excellent
5. **Build small projects** - Practice makes perfect

## 🎓 Learning Path

1. ✅ Create a simple controller
2. ✅ Add GET/POST endpoints
3. ✅ Test with Swagger
4. ✅ Add Entity Framework
5. ✅ Create migrations
6. ✅ Add DTOs
7. ✅ Add validation
8. ✅ Add authentication
9. ✅ Add custom middleware
10. ✅ Deploy to production

---

**Happy Learning!** 🚀

## Common Commands

```bash
# Run the app
dotnet run

# Run with hot reload
dotnet watch run

# Build the project
dotnet build

# Clean build artifacts
dotnet clean

# Add a package
dotnet add package PackageName

# Create migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# List migrations
dotnet ef migrations list
```


