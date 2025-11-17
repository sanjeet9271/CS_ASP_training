# ASP.NET Core Identity - Complete Setup Guide

## What is ASP.NET Core Identity?

**Identity** is a membership system that adds complete authentication functionality to your ASP.NET Core application. It handles:
- User registration
- Password hashing & validation
- Role-based authorization
- JWT token generation
- Claims management

Think of it as a **pre-built authentication system** so you don't have to write security-critical code from scratch.

---

## Node.js Analogy

```javascript
// In Express.js, you'd need multiple packages:
const passport = require('passport');        // Authentication
const bcrypt = require('bcrypt');            // Password hashing
const jwt = require('jsonwebtoken');         // Tokens
const session = require('express-session');  // Sessions

// Identity = ALL OF THESE combined in one framework!
```

---

## Key Components

### 1. **AppUser Model** (Your Custom User)

```csharp
// Models/AppUser.cs
using Microsoft.AspNetCore.Identity;

namespace api.Models
{
    public class AppUser : IdentityUser
    {
        // IdentityUser gives you built-in properties:
        // - Id (string)
        // - UserName (string)
        // - Email (string)
        // - PasswordHash (string) - automatically hashed!
        // - EmailConfirmed (bool)
        // - PhoneNumber (string)
        // - And more...
        
        // Add your custom properties:
        public int? MemberId { get; set; }     // Link to Member table
        public Member? Member { get; set; }    // Navigation property
    }
}
```

**Why extend `IdentityUser`?**
- Gets 20+ built-in properties for authentication
- Can add custom fields specific to your app
- Automatic password hashing and validation

---

### 2. **AppDbContext** (Database Configuration)

```csharp
// Data/DbContext.cs
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace api.Data
{
    // CHANGE: DbContext → IdentityDbContext<AppUser>
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options)
        {
        }
        
        // Your existing DbSets
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Review> Reviews { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // MUST call base first! This creates Identity tables
            base.OnModelCreating(modelBuilder);
            
            // Your existing relationships...
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Book)
                .WithMany(b => b.Reviews)
                .HasForeignKey(r => r.BookId);
            
            // === SEED ROLES (Structural data) ===
            var roles = new List<IdentityRole>
            {
                new IdentityRole 
                { 
                    Id = "1",
                    Name = "Admin", 
                    NormalizedName = "ADMIN" 
                },
                new IdentityRole 
                { 
                    Id = "2",
                    Name = "Librarian", 
                    NormalizedName = "LIBRARIAN" 
                },
                new IdentityRole 
                { 
                    Id = "3",
                    Name = "Member", 
                    NormalizedName = "MEMBER" 
                }
            };
            
            modelBuilder.Entity<IdentityRole>().HasData(roles);
        }
    }
}
```

**Why seed roles in `OnModelCreating()`?**
- Roles are **structural** (like database schema)
- Need to exist before any users can be created
- Become part of migrations (version controlled)
- Created during `dotnet ef database update`

---

### 3. **JWT Configuration** (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=library.db"
  },
  "JWT": {
    "Issuer": "http://localhost:5175",
    "Audience": "http://localhost:5175",
    "SigningKey": "your-super-secret-key-must-be-at-least-512-bits-long"
  }
}
```

**What are these?**
- **Issuer**: The server that creates the token (your API)
- **Audience**: Who can use the token (your users/frontend)
- **SigningKey**: Secret used to encrypt/verify tokens
  - ⚠️ **NEVER** commit this to Git in production!
  - Use environment variables or Azure Key Vault

---

### 4. **Program.cs Configuration**

```csharp
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// === REGISTER IDENTITY ===
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    // Password requirements
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// === REGISTER JWT AUTHENTICATION ===
builder.Services.AddAuthentication(options =>
{
    // Set JWT as default authentication method
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JWT:Audience"],
        
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JWT:SigningKey"]!)
        ),
        
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero  // No tolerance for expired tokens
    };
});

var app = builder.Build();

// IMPORTANT: Order matters!
app.UseAuthentication();  // Who are you?
app.UseAuthorization();   // What can you do?

app.MapControllers();
app.Run();
```

**Why this order?**
1. `UseAuthentication()` - Reads JWT token, identifies user
2. `UseAuthorization()` - Checks if user has permission
3. If reversed, authorization fails (no user identified yet!)

---

## What Tables Does Identity Create?

After running `dotnet ef migrations add AddIdentity` and `dotnet ef database update`:

| Table | Purpose |
|-------|---------|
| `AspNetUsers` | Stores user accounts |
| `AspNetRoles` | Stores roles (Admin, Librarian, Member) |
| `AspNetUserRoles` | Links users to roles (many-to-many) |
| `AspNetUserClaims` | Stores custom claims for users |
| `AspNetRoleClaims` | Stores custom claims for roles |
| `AspNetUserLogins` | External login providers (Google, Facebook) |
| `AspNetUserTokens` | Refresh tokens, password reset tokens |

---

## Key Services Provided by Identity

### **UserManager<AppUser>**
```csharp
// Create user
await userManager.CreateAsync(user, password);

// Find user
var user = await userManager.FindByNameAsync(username);
var user = await userManager.FindByEmailAsync(email);

// Password verification
await userManager.CheckPasswordAsync(user, password);

// Manage roles
await userManager.AddToRoleAsync(user, "Admin");
await userManager.RemoveFromRoleAsync(user, "Admin");
var roles = await userManager.GetRolesAsync(user);

// Check if user is in role
var isAdmin = await userManager.IsInRoleAsync(user, "Admin");
```

### **SignInManager<AppUser>**
```csharp
// Check password during login
var result = await signInManager.CheckPasswordSignInAsync(
    user, 
    password, 
    lockoutOnFailure: false
);

if (result.Succeeded)
{
    // Password correct!
}
```

---

## Roles vs Claims - Quick Summary

### **Roles** (Simple permissions)
```csharp
[Authorize(Roles = "Admin")]
public async Task<IActionResult> DeleteUser(int id)
{
    // Only Admins can access
}
```

### **Claims** (Detailed attributes)
```csharp
// Claims are stored IN the JWT token
var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
var email = User.FindFirst(ClaimTypes.Email)?.Value;
var role = User.FindFirst(ClaimTypes.Role)?.Value;
```

**Best Practice:** Use **roles** AS **claims** in JWT tokens for maximum flexibility!

---

## Migration Commands

```bash
# Create Identity migration
dotnet ef migrations add AddIdentity

# Apply to database
dotnet ef database update

# View migration status
dotnet ef migrations list
```

---

## Common Errors & Solutions

### **Error 1: "Unable to resolve service for type 'UserManager<AppUser>'"**
**Solution:** Make sure you called `.AddIdentity<AppUser, IdentityRole>()` in `Program.cs`

### **Error 2: "The entity type 'IdentityRole' requires a primary key"**
**Solution:** Call `base.OnModelCreating(modelBuilder)` FIRST in your DbContext

### **Error 3: "Role 'Member' does not exist"**
**Solution:** Seed roles in `OnModelCreating()` and run `dotnet ef database update`

### **Error 4: "JWT token validation failed"**
**Solution:** Check that `SigningKey` matches in token creation and validation

---

## Security Best Practices

1. **Never** store passwords in plain text (Identity hashes automatically)
2. **Always** use HTTPS in production
3. **Store** `SigningKey` in environment variables, not `appsettings.json`
4. **Set** appropriate password requirements
5. **Enable** email confirmation in production
6. **Use** refresh tokens for long-lived sessions
7. **Implement** rate limiting on login endpoints

---

## Next Steps

Now that Identity is set up, you can:
1. ✅ Create a **Register** endpoint (see `19-Register.md`)
2. ✅ Create a **Login** endpoint (see `21-Login.md`)
3. ✅ Generate **JWT tokens** (see `20-TokenService.md`)
4. ✅ Protect endpoints with `[Authorize]` attributes

---

## Summary

| Concept | What It Is | Example |
|---------|------------|---------|
| **Identity** | Complete authentication framework | UserManager, SignInManager |
| **AppUser** | Your custom user model | Extends IdentityUser |
| **IdentityDbContext** | DbContext with Identity tables | Creates AspNetUsers, AspNetRoles |
| **Roles** | Permission levels | Admin, Librarian, Member |
| **Claims** | User attributes in JWT | Email, UserId, Role |
| **JWT** | Secure token for API auth | Bearer token in headers |

**You're ready to implement user registration and login!** 🚀


