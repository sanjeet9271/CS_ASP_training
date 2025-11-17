# User Registration with Identity

## What is Registration?

**Registration** is the process of creating a new user account in your system. In ASP.NET Core Identity, this involves:
1. Accepting user details (username, email, password)
2. Validating the data
3. **Hashing the password** (automatically!)
4. Storing the user in the database
5. Assigning a default role
6. Generating a JWT token

---

## Node.js Analogy

```javascript
// Express.js registration (manual work!)
app.post('/register', async (req, res) => {
    const { username, email, password } = req.body;
    
    // 1. Check if user exists
    const existing = await User.findOne({ email });
    if (existing) return res.status(400).json({ error: 'Email exists' });
    
    // 2. Hash password manually
    const salt = await bcrypt.genSalt(10);
    const hashedPassword = await bcrypt.hash(password, salt);
    
    // 3. Create user
    const user = new User({ username, email, password: hashedPassword });
    await user.save();
    
    // 4. Generate JWT manually
    const token = jwt.sign({ id: user._id }, SECRET_KEY);
    
    res.json({ token });
});

// ASP.NET Core Identity does ALL of this for you!
```

---

## The Registration Flow

```
User → POST /api/auth/register
         │
         ├─ 1. Validate DTO (FluentValidation/Data Annotations)
         │
         ├─ 2. Check if username/email exists
         │
         ├─ 3. Create Member record (for library system)
         │
         ├─ 4. Create AppUser (UserManager.CreateAsync)
         │      └─ Password is automatically hashed!
         │
         ├─ 5. Assign role (UserManager.AddToRoleAsync)
         │
         ├─ 6. Generate JWT token (TokenService)
         │
         └─ 7. Return { username, email, token, expiresAt }
```

---

## Step-by-Step Implementation

### **Step 1: Create RegisterDto**

```csharp
// DTO/Auth/RegisterDto.cs
using System.ComponentModel.DataAnnotations;

namespace api.DTO.Auth
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 8, 
            ErrorMessage = "Password must be between 8 and 100 characters")]
        public string Password { get; set; } = string.Empty;
        
        // Custom field for library system
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;
    }
}
```

**Why use DTOs?**
- Separate API contract from database model
- Add validation attributes
- Control what data is exposed
- Easy to change without affecting the database

---

### **Step 2: Create AuthResponseDto**

```csharp
// DTO/Auth/AuthResponseDto.cs
namespace api.DTO.Auth
{
    public class AuthResponseDto
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}
```

**Why return this?**
- Client knows when token expires
- Can display username/email without another API call
- Consistent response structure

---

### **Step 3: Create AuthController with Register Endpoint**

```csharp
// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using api.Models;
using api.DTO.Auth;
using api.Interfaces;
using api.Exceptions;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IMemberRepository _memberRepository;

        public AuthController(
            UserManager<AppUser> userManager,
            ITokenService tokenService,
            IMemberRepository memberRepository)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _memberRepository = memberRepository;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto registerDto)
        {
            try
            {
                // === 1. CHECK IF USERNAME EXISTS ===
                var existingUser = await _userManager.FindByNameAsync(registerDto.Username);
                if (existingUser != null)
                {
                    throw new BadRequestException("Username already exists");
                }

                // === 2. CHECK IF EMAIL EXISTS ===
                var existingEmail = await _userManager.FindByEmailAsync(registerDto.Email);
                if (existingEmail != null)
                {
                    throw new BadRequestException("Email already exists");
                }

                // === 3. CREATE MEMBER RECORD (Library-specific) ===
                var member = new Member
                {
                    Name = registerDto.Name,
                    Email = registerDto.Email,
                    MembershipDate = DateTime.Now,
                    IsDeleted = false
                };

                var createdMember = await _memberRepository.AddAsync(member);

                // === 4. CREATE APP USER ===
                var appUser = new AppUser
                {
                    UserName = registerDto.Username,
                    Email = registerDto.Email,
                    MemberId = createdMember.Id  // Link to Member table
                };

                // CreateAsync automatically hashes the password!
                var result = await _userManager.CreateAsync(appUser, registerDto.Password);

                if (!result.Succeeded)
                {
                    // Rollback: Delete member if user creation fails
                    await _memberRepository.DeleteAsync(createdMember.Id);
                    
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new BadRequestException($"User creation failed: {errors}");
                }

                // === 5. ASSIGN ROLE ===
                var roleResult = await _userManager.AddToRoleAsync(appUser, "Member");

                if (!roleResult.Succeeded)
                {
                    throw new BadRequestException("Failed to assign role");
                }

                // === 6. GET USER ROLES FOR TOKEN ===
                var roles = await _userManager.GetRolesAsync(appUser);

                // === 7. GENERATE JWT TOKEN ===
                var token = _tokenService.CreateToken(appUser, roles.ToList());

                // === 8. RETURN RESPONSE ===
                return Ok(new AuthResponseDto
                {
                    Username = appUser.UserName!,
                    Email = appUser.Email!,
                    Token = token,
                    ExpiresAt = DateTime.UtcNow.AddHours(1)
                });
            }
            catch (BadRequestException)
            {
                throw;  // Let global exception handler handle it
            }
            catch (Exception ex)
            {
                throw new BadRequestException($"Registration failed: {ex.Message}");
            }
        }
    }
}
```

---

## Key Concepts Explained

### **1. UserManager<AppUser>**

The `UserManager` is your interface to Identity's user management:

```csharp
// Find users
await _userManager.FindByNameAsync(username);
await _userManager.FindByEmailAsync(email);
await _userManager.FindByIdAsync(userId);

// Create user (password is automatically hashed!)
var result = await _userManager.CreateAsync(user, password);

// Check if succeeded
if (result.Succeeded)
{
    // User created successfully!
}
else
{
    // result.Errors contains validation errors
    foreach (var error in result.Errors)
    {
        Console.WriteLine($"{error.Code}: {error.Description}");
    }
}

// Manage roles
await _userManager.AddToRoleAsync(user, "Admin");
await _userManager.GetRolesAsync(user);
```

---

### **2. Password Hashing (Automatic!)**

```csharp
// YOU PASS: "Password123!"
await _userManager.CreateAsync(user, "Password123!");

// IDENTITY STORES: (example hash)
// "$2a$11$xB3Dq5f7hK9pL2mN4oP6qR8sT1uV3wX5yZ7aB9cD1eF3gH5iJ7kL9mN"
```

**What happens behind the scenes:**
1. Identity generates a random **salt**
2. Combines password + salt
3. Hashes using **PBKDF2** (Password-Based Key Derivation Function 2)
4. Stores the hash (NOT the password!)

**Why this matters:**
- Even if your database is compromised, passwords are safe
- Each user's hash is unique (due to salt)
- Impossible to reverse-engineer the original password

---

### **3. Transaction Safety (Rollback on Error)**

```csharp
// Create Member first
var createdMember = await _memberRepository.AddAsync(member);

// Try to create User
var result = await _userManager.CreateAsync(appUser, registerDto.Password);

if (!result.Succeeded)
{
    // ROLLBACK: Delete the member we just created
    await _memberRepository.DeleteAsync(createdMember.Id);
    
    throw new BadRequestException("User creation failed");
}
```

**Why this pattern?**
- Prevents orphaned Member records
- Maintains data consistency
- If user creation fails, member is automatically deleted

---

### **4. Error Handling with IdentityResult**

```csharp
var result = await _userManager.CreateAsync(appUser, password);

if (!result.Succeeded)
{
    // result.Errors is an IEnumerable<IdentityError>
    foreach (var error in result.Errors)
    {
        Console.WriteLine($"{error.Code}: {error.Description}");
    }
    
    // Example errors:
    // - PasswordTooShort: Password must be at least 8 characters.
    // - PasswordRequiresDigit: Passwords must have at least one digit.
    // - DuplicateUserName: Username 'john' is already taken.
}
```

**Common IdentityError Codes:**
- `PasswordTooShort`
- `PasswordRequiresNonAlphanumeric`
- `PasswordRequiresDigit`
- `PasswordRequiresLower`
- `PasswordRequiresUpper`
- `InvalidEmail`
- `DuplicateUserName`
- `DuplicateEmail`

---

## Testing the Register Endpoint

### **Request:**
```http
POST /api/auth/register HTTP/1.1
Content-Type: application/json

{
  "username": "john_member",
  "email": "john@library.com",
  "password": "Password123!",
  "name": "John Doe"
}
```

### **Success Response (200 OK):**
```json
{
  "username": "john_member",
  "email": "john@library.com",
  "token": "eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2025-11-17T08:30:00Z"
}
```

### **Error Response (400 Bad Request):**
```json
{
  "statusCode": 400,
  "message": "Email already exists",
  "timestamp": "2025-11-17T07:30:00Z",
  "path": "/api/auth/register"
}
```

---

## Password Validation

Identity checks these by default (configured in `Program.cs`):

```csharp
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;           // Must have number
    options.Password.RequireLowercase = true;       // Must have lowercase
    options.Password.RequireUppercase = true;       // Must have uppercase
    options.Password.RequireNonAlphanumeric = false; // Special char optional
    options.Password.RequiredLength = 8;            // Minimum 8 characters
});
```

**Example valid passwords:**
- ✅ `Password123`
- ✅ `MyLib2025`
- ✅ `Admin1234`

**Example invalid passwords:**
- ❌ `pass` (too short)
- ❌ `password` (no uppercase, no digit)
- ❌ `PASSWORD123` (no lowercase)

---

## Common Errors & Solutions

### **Error 1: "Username already exists"**
**Cause:** User tried to register with taken username  
**Solution:** Check `FindByNameAsync()` before creating user

### **Error 2: "Email already exists"**
**Cause:** User tried to register with taken email  
**Solution:** Check `FindByEmailAsync()` before creating user

### **Error 3: "Password does not meet requirements"**
**Cause:** Password too weak  
**Solution:** Show clear password requirements in UI

### **Error 4: "Role 'Member' does not exist"**
**Cause:** Roles not seeded in database  
**Solution:** Run `dotnet ef database update` to seed roles

---

## Security Best Practices

1. **Always validate input** - Use DTOs with data annotations
2. **Hash passwords** - Identity does this automatically
3. **Check for duplicates** - Username and email must be unique
4. **Assign default role** - New users get "Member" role
5. **Return JWT immediately** - User is logged in after registration
6. **Use HTTPS** - Never send passwords over HTTP
7. **Implement rate limiting** - Prevent spam registrations

---

## What Gets Created in the Database?

After successful registration:

### **AspNetUsers Table:**
```
Id: "a1b2c3d4-e5f6-7890-1234-567890abcdef"
UserName: "john_member"
NormalizedUserName: "JOHN_MEMBER"
Email: "john@library.com"
NormalizedEmail: "JOHN@LIBRARY.COM"
EmailConfirmed: false
PasswordHash: "$2a$11$xB3Dq5f7hK9pL2mN4oP6qR..."
MemberId: 1
```

### **AspNetUserRoles Table:**
```
UserId: "a1b2c3d4-e5f6-7890-1234-567890abcdef"
RoleId: "3"  (Member role)
```

### **Members Table:**
```
Id: 1
Name: "John Doe"
Email: "john@library.com"
MembershipDate: "2025-11-17"
IsDeleted: false
```

---

## Node.js vs ASP.NET Core Identity

| Task | Node.js (Manual) | ASP.NET Core Identity |
|------|------------------|----------------------|
| Hash password | `bcrypt.hash(password, salt)` | Automatic in `CreateAsync()` |
| Check duplicate | `User.findOne({ email })` | `FindByEmailAsync(email)` |
| Create user | `new User(...).save()` | `CreateAsync(user, password)` |
| Assign role | Manual array push | `AddToRoleAsync(user, role)` |
| Validation | Custom code | Built-in + IdentityError |
| Generate token | `jwt.sign(...)` | `TokenService.CreateToken()` |

**Identity saves you 100+ lines of security-critical code!** ✅

---

## Summary

| Step | What Happens | Method Used |
|------|--------------|-------------|
| 1 | Check username exists | `FindByNameAsync()` |
| 2 | Check email exists | `FindByEmailAsync()` |
| 3 | Create Member record | `_memberRepository.AddAsync()` |
| 4 | Create user + hash password | `CreateAsync(user, password)` |
| 5 | Assign role | `AddToRoleAsync(user, "Member")` |
| 6 | Get roles | `GetRolesAsync(user)` |
| 7 | Generate JWT | `_tokenService.CreateToken()` |
| 8 | Return response | `AuthResponseDto` |

**Next:** Learn how to generate JWT tokens in `20-TokenService.md` 🚀


