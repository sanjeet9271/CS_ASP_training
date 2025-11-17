# ASP.NET Core Basics

## What is ASP.NET Core?

ASP.NET Core is a **cross-platform, high-performance framework** for building modern, cloud-based web applications and APIs.

## Node.js Analogy

```javascript
// Node.js with Express
const express = require('express');
const app = express();
app.listen(3000);
```

```csharp
// ASP.NET Core
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.Run();
```

## Key Concepts

### 1. Program.cs - The Entry Point

**Node.js equivalent:** `index.js` or `server.js`

```csharp
var builder = WebApplication.CreateBuilder(args);

// Register services (like app.use() in Express)
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>();

var app = builder.Build();

// Configure middleware pipeline
app.UseHttpsRedirection();
app.MapControllers();

app.Run(); // Start the server
```

### 2. Strongly Typed vs Weakly Typed

**C#** is strongly typed - you must declare types:
```csharp
int age = 25;              // Must be int
string name = "John";      // Must be string
bool isActive = true;      // Must be bool
```

**JavaScript** is weakly typed:
```javascript
let age = 25;              // Can be anything
age = "twenty-five";       // Allowed!
```

### 3. Compilation

- **C#**: Compiled language (faster execution, catches errors at compile time)
- **JavaScript/Node.js**: Interpreted language (runtime errors)

### 4. Project Structure

```
api/
├── Controllers/        # Route handlers (like Express routes)
├── Models/            # Database entities (like Mongoose schemas)
├── Data/              # DbContext (like Sequelize config)
├── DTO/               # Data Transfer Objects
├── Repositories/      # Data access layer
├── Interfaces/        # Contracts (like TypeScript interfaces)
├── Program.cs         # Entry point (like server.js)
└── appsettings.json   # Config (like .env file)
```

## Key Files

### appsettings.json
Configuration file (like `.env` in Node.js):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=library.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

### .csproj File
Project configuration (like `package.json`):

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
  </PropertyGroup>
  
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.0" />
  </ItemGroup>
</Project>
```

## Common Commands

| Task | Node.js/npm | .NET |
|------|-------------|------|
| Run app | `npm start` | `dotnet run` |
| Install package | `npm install package` | `dotnet add package Package` |
| Build | `npm run build` | `dotnet build` |
| Create project | `npx create-...` | `dotnet new webapi` |

## Summary

- ASP.NET Core = Express.js for .NET
- Strongly typed and compiled
- `Program.cs` = Entry point
- `appsettings.json` = Configuration
- `.csproj` = Package manager file

