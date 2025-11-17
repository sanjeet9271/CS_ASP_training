# 📚 ASP.NET Core Learning Journey

A comprehensive collection of learning resources, working projects, and hands-on examples for mastering ASP.NET Core Web API development.

---

## 🚀 What's Inside?

This repository contains everything you need to learn ASP.NET Core from scratch, with practical examples, detailed documentation, and working projects.

### **🎯 Main Project: Library Management System API**
A fully-featured REST API demonstrating enterprise-level patterns and practices.

**Location:** [`api/`](./api/)

**Features:**
- ✅ Complete CRUD operations (Books, Members, Reviews)
- ✅ Entity Framework Core with SQLite
- ✅ Repository Pattern for clean architecture
- ✅ DTOs and AutoMapper for data transfer
- ✅ JWT Authentication & Authorization
- ✅ Role-based access control (Admin, Librarian, Member)
- ✅ FluentValidation for complex validation
- ✅ Global exception handling middleware
- ✅ Query features (Filtering, Sorting, Pagination)
- ✅ Swagger/OpenAPI documentation
- ✅ Soft delete and data relationships

---

## 📖 Knowledge Base

Comprehensive guides covering every concept from basics to advanced topics.

**Location:** [`Knowledge/`](./Knowledge/)

### **Foundation (1-5):**
1. **ASP.NET Core Basics** - Framework overview, project structure
2. **Models & Entity Framework** - Database entities, ORM concepts
3. **DbContext** - Database configuration, CRUD operations
4. **Migrations** - Version control for database schema
5. **Controllers** - HTTP request handling, routing

### **Architecture (6-9):**
6. **DTOs** - Data transfer objects, separation of concerns
7. **AutoMapper** - Object-to-object mapping
8. **Repository Pattern** - Abstracting data access
9. **Dependency Injection** - Service lifetimes, DI container

### **Database (10-11):**
10. **Navigation Properties** - One-to-Many, Many-to-Many relationships
11. **Include() & Eager Loading** - Loading related data efficiently

### **Query Optimization (12-15):**
12. **AsQueryable vs ToListAsync** - Deferred execution
13. **Filtering** - Dynamic search functionality
14. **Sorting** - OrderBy, ThenBy operations
15. **Pagination** - Skip, Take, page metadata

### **Advanced (16-17):**
16. **FluentValidation** - Complex validation rules
17. **Global Exception Handling** - Centralized error management

### **Authentication & Security (18-21):**
18. **Identity Setup** - ASP.NET Core Identity configuration
19. **Register Endpoint** - User registration, password hashing
20. **TokenService - JWT** - Token generation, claims
21. **Login Endpoint** - Authentication flow, role assignment

**🔗 [View Full Knowledge Base](./Knowledge/README.md)**

---

## 🧪 Practice Projects

Two sandbox projects for hands-on learning and experimentation.

**Location:** [`Concepts/`](./Concepts/)

### **1. LearningConsoleApp** 
Console application for practicing C# fundamentals.

**Best for:**
- C# syntax and basics
- Collections and LINQ
- Async/Await patterns
- Deferred execution
- Design patterns

**Quick Start:**
```bash
cd Concepts/LearningConsoleApp
dotnet run
```

### **2. LearningWebAPI**
ASP.NET Core Web API for practicing API development.

**Best for:**
- Controllers and routing
- Entity Framework Core
- Middleware pipeline
- Authentication & Authorization
- Swagger testing

**Quick Start:**
```bash
cd Concepts/LearningWebAPI
dotnet run
# Open https://localhost:5001/swagger
```

**🔗 [View Practice Projects Guide](./Concepts/README.md)**

---

## 🎓 Learning Path

### **Phase 1: Fundamentals (Week 1-2)**
1. Start with `Knowledge/01-ASP-NET-Core-Basics.md`
2. Work through guides 1-5 (Foundation)
3. Practice in `Concepts/LearningConsoleApp`
4. Build simple CRUD operations

### **Phase 2: Architecture (Week 3-4)**
1. Study guides 6-9 (Architecture patterns)
2. Implement Repository Pattern
3. Add DTOs and AutoMapper
4. Practice Dependency Injection

### **Phase 3: Database & Queries (Week 5-6)**
1. Learn guides 10-15 (Database & Queries)
2. Implement relationships
3. Add filtering, sorting, pagination
4. Optimize queries with AsQueryable

### **Phase 4: Advanced Topics (Week 7-8)**
1. Study guides 16-17 (Validation & Errors)
2. Implement FluentValidation
3. Add global exception handling
4. Test error scenarios

### **Phase 5: Authentication (Week 9-10)**
1. Study guides 18-21 (Identity & JWT)
2. Implement user registration
3. Add JWT authentication
4. Configure role-based authorization

---

## 🚀 Quick Start

### **Run the Main API:**
```bash
cd api
dotnet run
# Open https://localhost:5175/swagger
```

**Test with pre-seeded users:**
- **Admin:** `admin` / `Admin@123456`
- **Librarian:** `librarian` / `Librarian@123`

### **Practice in Console:**
```bash
cd Concepts/LearningConsoleApp
dotnet run
```

### **Experiment with Web API:**
```bash
cd Concepts/LearningWebAPI
dotnet run
# Open https://localhost:5001/swagger
```

---

## 📁 Repository Structure

```
DotnetAPI/
│
├── api/                          # Main Library Management System API
│   ├── Controllers/              # API endpoints
│   ├── Models/                   # Database entities
│   ├── DTO/                      # Data Transfer Objects
│   ├── Data/                     # DbContext, seeders
│   ├── Repositories/             # Repository implementations
│   ├── Interfaces/               # Service contracts
│   ├── Services/                 # Business logic (TokenService)
│   ├── Middleware/               # Custom middleware
│   ├── Validator/                # FluentValidation validators
│   ├── Exceptions/               # Custom exception types
│   ├── Helpers/                  # Helper classes (QueryObject)
│   └── Program.cs                # Application entry point
│
├── Knowledge/                    # Detailed learning guides (21 docs)
│   ├── README.md                 # Knowledge base overview
│   ├── 01-ASP-NET-Core-Basics.md
│   ├── ...
│   └── 21-Login-Endpoint.md
│
├── Concepts/                     # Practice projects
│   ├── LearningConsoleApp/       # Console app for C# practice
│   ├── LearningWebAPI/           # Web API for API practice
│   └── README.md                 # Practice guide
│
├── transcripts/                  # Learning transcripts
│   ├── One-to-One.md
│   ├── Many-to-Many.md
│   └── Identity.md
│
└── README.md                     # This file
```

---

## 🛠️ Technologies Used

### **Backend:**
- .NET 9.0
- ASP.NET Core Web API
- Entity Framework Core 9.0
- SQLite (for development)

### **Authentication:**
- ASP.NET Core Identity
- JWT Bearer Tokens
- Role-based Authorization

### **Libraries:**
- AutoMapper (object mapping)
- FluentValidation (validation)
- Swashbuckle (Swagger/OpenAPI)

### **Patterns & Practices:**
- Repository Pattern
- Dependency Injection
- DTOs (Data Transfer Objects)
- Global Exception Handling
- Soft Delete

---

## 🔧 Common Commands

### **Development:**
```bash
# Run application
dotnet run

# Run with hot reload
dotnet watch run

# Build project
dotnet build

# Clean artifacts
dotnet clean
```

### **Database:**
```bash
# Create migration
dotnet ef migrations add MigrationName

# Apply migrations
dotnet ef database update

# Remove last migration
dotnet ef migrations remove

# List migrations
dotnet ef migrations list
```

### **Packages:**
```bash
# Add package
dotnet add package PackageName

# Remove package
dotnet remove package PackageName

# Restore packages
dotnet restore
```

---

## 📚 API Endpoints

### **Authentication:**
- `POST /api/auth/register` - Create new user account
- `POST /api/auth/login` - Login and get JWT token

### **Books:**
- `GET /api/books` - Get all books (with filtering, sorting, pagination)
- `GET /api/books/{id}` - Get book by ID
- `GET /api/books/available` - Get available books
- `POST /api/books` - Create new book (Librarian/Admin only)
- `PUT /api/books/{id}` - Update book (Librarian/Admin only)
- `DELETE /api/books/{id}` - Delete book (Librarian/Admin only)

### **Members:**
- `GET /api/members` - Get all members
- `GET /api/members/{id}` - Get member by ID
- `GET /api/members/email/{email}` - Get member by email
- `POST /api/members` - Create member
- `PUT /api/members/{id}` - Update member
- `DELETE /api/members/{id}` - Delete member (Admin only)

### **Reviews:**
- `GET /api/books/{bookId}/reviews` - Get book reviews
- `POST /api/books/{bookId}/reviews` - Create review (Member+ only)
- `PUT /api/reviews/{id}` - Update review (own review only)
- `DELETE /api/reviews/{id}` - Delete review (own review only)

---

## 🎯 Key Features Demonstrated

### **1. Clean Architecture**
- Repository Pattern for data access
- DTOs for API contracts
- Dependency Injection throughout
- Separation of concerns

### **2. Security**
- JWT token-based authentication
- Password hashing (automatic with Identity)
- Role-based authorization
- Claims-based access control

### **3. Data Management**
- Entity Framework Core ORM
- Code-first migrations
- Soft delete pattern
- Complex relationships (One-to-Many)

### **4. API Best Practices**
- RESTful design
- Proper HTTP status codes
- Request validation
- Error handling
- Swagger documentation

### **5. Performance**
- Deferred execution with IQueryable
- Eager loading with Include()
- Pagination for large datasets
- Query optimization

### **6. Developer Experience**
- Comprehensive documentation
- Swagger UI for testing
- Detailed error messages
- Learning guides with examples

---

## 🌟 Highlights

### **What Makes This Repository Special:**

✅ **Complete Learning Path** - From basics to advanced topics  
✅ **Working Examples** - Real, production-ready code  
✅ **Detailed Documentation** - 21 in-depth guides  
✅ **Practice Projects** - Hands-on experimentation  
✅ **Node.js Analogies** - Easy transition for JS developers  
✅ **Best Practices** - Industry-standard patterns  
✅ **Security First** - JWT, Identity, role-based auth  
✅ **Performance Optimized** - Deferred execution, pagination  

---

## 🎓 Who Is This For?

### **Beginners:**
- New to C# and .NET
- Coming from Node.js/JavaScript
- Want to learn API development
- Need structured learning path

### **Intermediate Developers:**
- Know basic C# but new to ASP.NET Core
- Want to learn enterprise patterns
- Need authentication/authorization examples
- Want to understand EF Core

### **Reference Material:**
- Quick lookup for syntax
- Pattern implementations
- Best practices examples
- Authentication setup guide

---

## 📖 Related Resources

### **Official Documentation:**
- [ASP.NET Core Docs](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core Docs](https://docs.microsoft.com/en-us/ef/core/)
- [C# Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)

### **Tools:**
- [Visual Studio Code](https://code.visualstudio.com/)
- [Postman](https://www.postman.com/) - API testing
- [DB Browser for SQLite](https://sqlitebrowser.org/) - View database

### **Learning:**
- [Knowledge Base](./Knowledge/README.md) - In-depth guides
- [Practice Projects](./Concepts/README.md) - Hands-on learning
- [Transcripts](./transcripts/) - Detailed explanations

---

## 🤝 Contributing

This is a personal learning repository, but suggestions and improvements are welcome!

### **Ways to Contribute:**
- Report issues or typos
- Suggest new topics
- Share feedback on explanations
- Add example projects

---

## 📝 License

This project is for educational purposes. Feel free to use it for learning and reference.

---

## 🎉 Getting Started

Choose your learning path:

### **New to .NET?**
```bash
1. Read: Knowledge/01-ASP-NET-Core-Basics.md
2. Practice: cd Concepts/LearningConsoleApp && dotnet run
3. Build: Follow Knowledge guides 1-5
```

### **Know C# but new to APIs?**
```bash
1. Read: Knowledge/05-Controllers.md
2. Explore: cd api && dotnet run
3. Test: https://localhost:5175/swagger
```

### **Want to learn Authentication?**
```bash
1. Read: Knowledge/18-Identity-Setup.md through 21-Login-Endpoint.md
2. Test: Login with admin/Admin@123456 in Swagger
3. Build: Implement in your own project
```

---

## 🌟 Key Concepts Covered

- **ASP.NET Core** fundamentals and architecture
- **Entity Framework Core** ORM and migrations
- **Repository Pattern** for clean code
- **DTOs** and data mapping with AutoMapper
- **Dependency Injection** and service lifetimes
- **LINQ** queries and deferred execution
- **Async/Await** patterns
- **JWT Authentication** and authorization
- **Identity** for user management
- **FluentValidation** for complex rules
- **Global Exception Handling**
- **API Design** best practices
- **Database Relationships** (One-to-Many, Many-to-Many)
- **Query Optimization** (filtering, sorting, pagination)

---

## 💡 Tips for Success

1. **Start with the basics** - Don't skip foundation topics
2. **Practice regularly** - Use the Concepts projects
3. **Read the Knowledge guides** - They explain "why" not just "how"
4. **Experiment** - Break things and fix them
5. **Build projects** - Apply what you learn
6. **Use Swagger** - Test APIs interactively
7. **Read error messages** - .NET has helpful errors
8. **Debug code** - Use breakpoints and step through

---

## 📞 Questions?

Check the Knowledge base for detailed explanations, or review the transcripts folder for in-depth discussions of complex topics.

---

**Happy Learning!** 🚀

Built with ❤️ for learning ASP.NET Core

---

*Last Updated: November 2025*

**Total Learning Resources:**
- 📚 21 Knowledge Base Documents
- 🎯 3 Working Projects (Main API + 2 Practice)
- 📖 3 Detailed Transcripts
- 🔐 Complete Authentication System
- ✅ Production-Ready Patterns


