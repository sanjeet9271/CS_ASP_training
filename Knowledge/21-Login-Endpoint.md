# User Login with Identity & JWT

## What is Login?

**Login** is the process of verifying a user's identity and issuing a JWT token. It involves:
1. User provides username + password
2. Server finds the user in the database
3. Server verifies the password (checks hash)
4. Server generates a JWT token with claims
5. Server returns token to client

---

## Node.js Analogy

```javascript
// Express.js login (manual work!)
app.post('/login', async (req, res) => {
    const { username, password } = req.body;
    
    // 1. Find user
    const user = await User.findOne({ username });
    if (!user) return res.status(401).json({ error: 'Invalid credentials' });
    
    // 2. Verify password manually
    const isValid = await bcrypt.compare(password, user.passwordHash);
    if (!isValid) return res.status(401).json({ error: 'Invalid credentials' });
    
    // 3. Generate JWT manually
    const token = jwt.sign(
        { id: user._id, role: user.role },
        SECRET_KEY,
        { expiresIn: '1h' }
    );
    
    res.json({ token });
});

// ASP.NET Core Identity does ALL of this for you!
```

---

## The Login Flow

```
User → POST /api/auth/login
         │
         ├─ 1. Validate DTO (username, password)
         │
         ├─ 2. Find user by username (UserManager)
         │
         ├─ 3. Check password (SignInManager)
         │      └─ Automatically verifies hash!
         │
         ├─ 4. Get user's roles (UserManager)
         │
         ├─ 5. Generate JWT token (TokenService)
         │
         └─ 6. Return { username, email, token, expiresAt }
```

---

## Step-by-Step Implementation

### **Step 1: Create LoginDto**

```csharp
// DTO/Auth/LoginDto.cs
using System.ComponentModel.DataAnnotations;

namespace api.DTO.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;
    }
}
```

**Why simpler than RegisterDto?**
- Only need credentials, not full profile
- No email validation needed (already registered)
- No name field required

---

### **Step 2: Add Login Method to AuthController**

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
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;

        public AuthController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            // === 1. FIND USER BY USERNAME ===
            var user = await _userManager.FindByNameAsync(loginDto.Username);

            if (user == null)
            {
                // Don't reveal if username exists or not
                throw new UnauthorizedException("Invalid username or password");
            }

            // === 2. CHECK PASSWORD ===
            var result = await _signInManager.CheckPasswordSignInAsync(
                user, 
                loginDto.Password, 
                lockoutOnFailure: false  // Don't lock account on failed attempts
            );

            if (!result.Succeeded)
            {
                // Don't reveal if username or password is wrong
                throw new UnauthorizedException("Invalid username or password");
            }

            // === 3. GET USER ROLES ===
            var roles = await _userManager.GetRolesAsync(user);

            // === 4. GENERATE JWT TOKEN ===
            var token = _tokenService.CreateToken(user, roles.ToList());

            // === 5. RETURN RESPONSE ===
            return Ok(new AuthResponseDto
            {
                Username = user.UserName!,
                Email = user.Email!,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            });
        }
    }
}
```

---

## Key Concepts Explained

### **1. UserManager - Finding Users**

```csharp
// Find by username
var user = await _userManager.FindByNameAsync(username);

// Find by email
var user = await _userManager.FindByEmailAsync(email);

// Find by ID
var user = await _userManager.FindByIdAsync(userId);

// Check if user exists
if (user == null)
{
    // User not found
}
```

**Why use `FindByNameAsync`?**
- Searches `AspNetUsers` table
- Case-insensitive search
- Returns `null` if not found
- Efficient (uses indexes)

---

### **2. SignInManager - Password Verification**

```csharp
var result = await _signInManager.CheckPasswordSignInAsync(
    user,                    // The user object
    loginDto.Password,       // Plain text password from request
    lockoutOnFailure: false  // Don't lock account on failed attempts
);

if (result.Succeeded)
{
    // Password is correct! ✅
}
else
{
    // Password is wrong ❌
}
```

**What happens behind the scenes:**
1. Takes plain text password: `"Password123!"`
2. Retrieves stored hash from `user.PasswordHash`
3. Re-hashes the input with the SAME salt
4. Compares the two hashes
5. If they match → password correct ✅

**Why not manual comparison?**
```csharp
// ❌ DON'T DO THIS (insecure!)
if (loginDto.Password == user.PasswordHash)
{
    // This will never work!
}

// ✅ DO THIS (uses SignInManager)
var result = await _signInManager.CheckPasswordSignInAsync(...);
```

---

### **3. Account Lockout (Optional)**

```csharp
// Enable lockout
var result = await _signInManager.CheckPasswordSignInAsync(
    user, 
    password, 
    lockoutOnFailure: true  // Lock account after 5 failed attempts
);

// Check if locked out
if (result.IsLockedOut)
{
    return Unauthorized("Account locked. Try again in 5 minutes.");
}
```

**Lockout settings (Program.cs):**
```csharp
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
});
```

---

### **4. Security: Don't Reveal User Existence**

```csharp
// ❌ BAD - Reveals if username exists
if (user == null)
{
    return Unauthorized("Username not found");
}

if (!result.Succeeded)
{
    return Unauthorized("Password is incorrect");
}

// ✅ GOOD - Same message for both
if (user == null || !result.Succeeded)
{
    return Unauthorized("Invalid username or password");
}
```

**Why?**
- Prevents username enumeration attacks
- Attacker can't tell if username exists
- Makes brute-force attacks harder

---

## Testing the Login Endpoint

### **Request:**
```http
POST /api/auth/login HTTP/1.1
Content-Type: application/json

{
  "username": "john_member",
  "password": "Password123!"
}
```

### **Success Response (200 OK):**
```json
{
  "username": "john_member",
  "email": "john@library.com",
  "token": "eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJlbWFpbCI6ImpvaG5AbGlicmFyeS5jb20iLCJnaXZlbl9uYW1lIjoiam9obl9tZW1iZXIiLCJuYW1laWQiOiJhMWIyYzNkNCIsInJvbGUiOiJNZW1iZXIiLCJleHAiOjE3MDAwNzQ4MDAsImlzcyI6Imh0dHA6Ly9sb2NhbGhvc3Q6NTE3NSIsImF1ZCI6Imh0dHA6Ly9sb2NhbGhvc3Q6NTE3NSJ9.signature",
  "expiresAt": "2025-11-17T08:30:00Z"
}
```

### **Error Response (401 Unauthorized):**
```json
{
  "statusCode": 401,
  "message": "Invalid username or password",
  "timestamp": "2025-11-17T07:30:00Z",
  "path": "/api/auth/login"
}
```

---

## Using the Token After Login

### **Client-Side (JavaScript):**

```javascript
// 1. Login
const loginResponse = await fetch('/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username: 'john_member', password: 'Password123!' })
});

const { token } = await loginResponse.json();

// 2. Store token
localStorage.setItem('authToken', token);

// 3. Use token in subsequent requests
const booksResponse = await fetch('/api/books', {
    headers: {
        'Authorization': `Bearer ${localStorage.getItem('authToken')}`
    }
});

// 4. Logout (just remove token)
localStorage.removeItem('authToken');
```

---

### **Server-Side (Protected Endpoints):**

```csharp
// Controllers/BooksController.cs
[Authorize]  // Requires valid JWT token
[HttpPost]
public async Task<IActionResult> CreateBook(CreateBookDto createDto)
{
    // Token is automatically validated by middleware
    
    // Extract user info from token claims
    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    var username = User.FindFirst(ClaimTypes.GivenName)?.Value;
    var role = User.FindFirst(ClaimTypes.Role)?.Value;
    
    // Use the claims for authorization logic
    if (role != "Librarian" && role != "Admin")
    {
        return Forbid();  // 403 Forbidden
    }
    
    // ... create book logic ...
}
```

---

## Login vs Register - Comparison

| Feature | Register | Login |
|---------|----------|-------|
| **Purpose** | Create new account | Verify existing account |
| **Input** | Username, Email, Password, Name | Username, Password |
| **Validation** | Check duplicates, password strength | Check credentials |
| **Database** | Creates user in `AspNetUsers` | Finds existing user |
| **Password** | Hash and store | Verify hash |
| **Role** | Assign default role ("Member") | Retrieve existing roles |
| **Response** | User created + token | Token only |

---

## Common Errors & Solutions

### **Error 1: "Invalid username or password"**
**Cause:** Wrong credentials  
**Solution:** User must enter correct username/password

### **Error 2: "Email is not confirmed"**
**Cause:** User hasn't confirmed email (if required)  
**Solution:** 
```csharp
if (!user.EmailConfirmed)
{
    return Unauthorized("Please confirm your email");
}
```

### **Error 3: "Account is locked out"**
**Cause:** Too many failed login attempts  
**Solution:** Wait for lockout period or reset

### **Error 4: "Token generation failed"**
**Cause:** `SigningKey` is invalid or missing  
**Solution:** Check `appsettings.json` for valid JWT configuration

---

## Security Best Practices

1. **Use HTTPS** - Never send credentials over HTTP
2. **Rate limiting** - Prevent brute-force attacks
3. **Same error message** - Don't reveal if username exists
4. **Account lockout** - Lock after 5 failed attempts
5. **Strong passwords** - Enforce complexity requirements
6. **Short token expiry** - 15 min - 1 hour for access tokens
7. **Refresh tokens** - For long-lived sessions
8. **Log failed attempts** - Monitor for suspicious activity
9. **Multi-factor auth** - Add SMS/email verification (advanced)
10. **Secure token storage** - Use httpOnly cookies or secure storage

---

## Password Hash Verification Deep Dive

### **How Identity Verifies Passwords:**

```
1. User enters: "Password123!"
   ↓
2. Identity retrieves stored hash from database:
   "$2a$11$xB3Dq5f7hK9pL2mN4oP6qR8sT1uV3wX5yZ7aB9cD1eF3gH5iJ7kL9mN"
   ↓
3. Identity extracts salt from hash
   ↓
4. Identity hashes input "Password123!" with same salt
   ↓
5. Identity compares:
   - New hash: "$2a$11$xB3Dq5f7hK9pL2mN4oP6qR8sT1uV3wX5yZ7aB9cD1eF3gH5iJ7kL9mN"
   - Stored hash: "$2a$11$xB3Dq5f7hK9pL2mN4oP6qR8sT1uV3wX5yZ7aB9cD1eF3gH5iJ7kL9mN"
   ↓
6. If match → Password correct ✅
   If no match → Password wrong ❌
```

**Why this is secure:**
- Original password is NEVER stored
- Each user has a unique salt
- Even if two users have same password, hashes are different
- Impossible to reverse-engineer password from hash

---

## Role-Based Authorization After Login

Once logged in, users can access role-protected endpoints:

### **Admin Only:**
```csharp
[Authorize(Roles = "Admin")]
[HttpDelete("members/{id}")]
public async Task<IActionResult> DeleteMember(int id)
{
    // Only users with "Admin" role in JWT can access
}
```

### **Librarian or Admin:**
```csharp
[Authorize(Roles = "Librarian,Admin")]
[HttpPost("books")]
public async Task<IActionResult> CreateBook(CreateBookDto createDto)
{
    // Users with "Librarian" OR "Admin" role can access
}
```

### **Any Authenticated User:**
```csharp
[Authorize]  // Any valid JWT token
[HttpGet("profile")]
public async Task<IActionResult> GetProfile()
{
    // Any logged-in user can access
}
```

### **No Authorization:**
```csharp
// No [Authorize] attribute
[HttpGet("books")]
public async Task<IActionResult> GetBooks()
{
    // Anyone can access (no login required)
}
```

---

## Login Flow Diagram

```
┌─────────────┐
│   Client    │
│ (Frontend)  │
└──────┬──────┘
       │
       │ 1. POST /api/auth/login
       │    { username, password }
       ↓
┌──────────────────┐
│ AuthController   │
│  Login()         │
└──────┬───────────┘
       │
       │ 2. FindByNameAsync(username)
       ↓
┌──────────────────┐
│  UserManager     │
│  (Identity)      │
└──────┬───────────┘
       │
       │ 3. Return AppUser
       ↓
┌──────────────────┐
│ SignInManager    │
│ CheckPassword    │
└──────┬───────────┘
       │
       │ 4. Verify hash ✅
       ↓
┌──────────────────┐
│  TokenService    │
│  CreateToken()   │
└──────┬───────────┘
       │
       │ 5. Generate JWT
       ↓
┌──────────────────┐
│   Client         │
│ Stores token     │
└──────────────────┘
```

---

## Testing Different User Roles

### **Login as Admin:**
```json
POST /api/auth/login
{
  "username": "admin",
  "password": "Admin@123456"
}

Response:
{
  "token": "eyJ...role:Admin...",
  "expiresAt": "2025-11-17T08:30:00Z"
}
```

### **Login as Librarian:**
```json
POST /api/auth/login
{
  "username": "librarian",
  "password": "Librarian@123"
}

Response:
{
  "token": "eyJ...role:Librarian...",
  "expiresAt": "2025-11-17T08:30:00Z"
}
```

### **Login as Member:**
```json
POST /api/auth/login
{
  "username": "john_member",
  "password": "Password123!"
}

Response:
{
  "token": "eyJ...role:Member...",
  "expiresAt": "2025-11-17T08:30:00Z"
}
```

---

## Summary

| Step | What Happens | Method Used |
|------|--------------|-------------|
| 1 | Find user by username | `FindByNameAsync()` |
| 2 | Check if user exists | `if (user == null)` |
| 3 | Verify password | `CheckPasswordSignInAsync()` |
| 4 | Check if succeeded | `if (result.Succeeded)` |
| 5 | Get user roles | `GetRolesAsync()` |
| 6 | Generate JWT | `_tokenService.CreateToken()` |
| 7 | Return response | `AuthResponseDto` |

**Key Security Points:**
- ✅ Passwords are never stored in plain text
- ✅ Hashes are verified automatically
- ✅ Same error message for security
- ✅ JWT token expires after 1 hour
- ✅ Roles are embedded in token as claims

**You now have a complete authentication system!** 🎉🔐


