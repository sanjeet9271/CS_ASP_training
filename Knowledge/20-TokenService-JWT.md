# JWT Token Service - Complete Guide

## What is a JWT Token?

**JWT (JSON Web Token)** is a secure string that proves a user's identity. Think of it as a **digital passport** that travels with every API request.

```
eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJlbWFpbCI6ImpvaG5AbGlicmFyeS5jb20iLCJ1c2VybmFtZSI6ImpvaG4iLCJyb2xlIjoiTWVtYmVyIn0.signature
```

**Structure: `header.payload.signature`**

---

## Node.js Analogy

```javascript
// Express.js - Manual JWT
const jwt = require('jsonwebtoken');

const token = jwt.sign(
    {
        email: user.email,
        username: user.username,
        role: user.role
    },
    SECRET_KEY,
    { expiresIn: '1h' }
);

// ASP.NET Core - TokenService does the same thing!
var token = _tokenService.CreateToken(user, roles);
```

---

## How JWT Works

```
1. User logs in with credentials
   ↓
2. Server verifies credentials
   ↓
3. Server creates JWT with Claims
   │  Claims = { email, username, role, userId }
   ↓
4. Server signs JWT with Secret Key
   ↓
5. JWT sent to client
   ↓
6. Client stores JWT (localStorage/cookie)
   ↓
7. Client sends JWT in every request
   │  Header: Authorization: Bearer <token>
   ↓
8. Server validates JWT signature
   ↓
9. Server extracts Claims from JWT
   ↓
10. Server authorizes user based on Claims
```

---

## TokenService Implementation

### **Step 1: Create ITokenService Interface**

```csharp
// Interfaces/ITokenService.cs
using api.Models;

namespace api.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user, List<string> roles);
    }
}
```

---

### **Step 2: Implement TokenService**

```csharp
// Services/TokenService.cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using api.Models;
using api.Interfaces;

namespace api.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly SymmetricSecurityKey _key;

        public TokenService(IConfiguration config)
        {
            _config = config;
            
            // Create encryption key from SigningKey in appsettings.json
            _key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["JWT:SigningKey"]!)
            );
        }

        public string CreateToken(AppUser user, List<string> roles)
        {
            // === 1. CREATE CLAIMS (User's identity cards) ===
            var claims = new List<Claim>
            {
                // Standard JWT claims
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.GivenName, user.UserName!),
                
                // Custom claims
                new Claim(ClaimTypes.NameIdentifier, user.Id)
            };

            // Add roles as claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // === 2. CREATE SIGNING CREDENTIALS (Encryption) ===
            var creds = new SigningCredentials(
                _key, 
                SecurityAlgorithms.HmacSha512Signature
            );

            // === 3. CREATE TOKEN DESCRIPTOR (Blueprint) ===
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(1),  // 1-hour expiry
                SigningCredentials = creds,
                Issuer = _config["JWT:Issuer"],
                Audience = _config["JWT:Audience"]
            };

            // === 4. CREATE TOKEN ===
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            // === 5. RETURN AS STRING ===
            return tokenHandler.WriteToken(token);
        }
    }
}
```

---

### **Step 3: Register in Program.cs**

```csharp
// Program.cs
builder.Services.AddScoped<ITokenService, TokenService>();
```

---

## Key Concepts Explained

### **1. Claims - The "Identity Cards"**

Claims are key-value pairs that describe the user:

```csharp
var claims = new List<Claim>
{
    // Standard JWT claims (defined by JWT spec)
    new Claim(JwtRegisteredClaimNames.Email, "john@library.com"),
    new Claim(JwtRegisteredClaimNames.GivenName, "john_member"),
    
    // Custom claims
    new Claim(ClaimTypes.NameIdentifier, "user-id-12345"),
    new Claim(ClaimTypes.Role, "Member")
};
```

**Common Claim Types:**
- `ClaimTypes.Email` - User's email
- `ClaimTypes.NameIdentifier` - User's ID
- `ClaimTypes.GivenName` - Username
- `ClaimTypes.Role` - User's role(s)

**Why use claims?**
- Embedded in JWT (no database hit needed!)
- Available on every request via `HttpContext.User`
- Can store any user attribute

---

### **2. Symmetric Security Key**

```csharp
var _key = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(_config["JWT:SigningKey"]!)
);
```

**What is this?**
- A secret key used to **sign** and **verify** JWT tokens
- Must be the SAME on token creation and validation
- Like a password that encrypts the token

**Security:**
```csharp
// BAD - Key too short
"SigningKey": "secret123"

// GOOD - Key 512+ bits
"SigningKey": "your-super-secret-key-must-be-at-least-512-bits-long-for-security"
```

**⚠️ Production:**
- Store in environment variables
- Use Azure Key Vault or AWS Secrets Manager
- Rotate keys periodically

---

### **3. Signing Credentials (Encryption Algorithm)**

```csharp
var creds = new SigningCredentials(
    _key, 
    SecurityAlgorithms.HmacSha512Signature
);
```

**What does this do?**
- Uses **HMAC-SHA512** algorithm to sign the token
- Creates a signature that proves token hasn't been tampered with

**How it works:**
```
1. Take payload (claims)
2. Hash with HMAC-SHA512 using secret key
3. Append signature to token
4. When validating, re-calculate hash
5. If signatures match → token is valid ✅
6. If signatures don't match → token tampered ❌
```

---

### **4. Security Token Descriptor**

```csharp
var tokenDescriptor = new SecurityTokenDescriptor
{
    Subject = new ClaimsIdentity(claims),  // Who is the user?
    Expires = DateTime.UtcNow.AddHours(1), // When does token expire?
    SigningCredentials = creds,            // How to sign?
    Issuer = "http://localhost:5175",      // Who created token?
    Audience = "http://localhost:5175"     // Who can use token?
};
```

**Why set expiry?**
- Limits damage if token is stolen
- Forces re-authentication periodically
- Common expiry times:
  - **Access tokens:** 15 min - 1 hour
  - **Refresh tokens:** 7-30 days

---

### **5. JWT Structure (Decoded)**

When you decode the JWT, you see 3 parts:

#### **Header:**
```json
{
  "alg": "HS512",
  "typ": "JWT"
}
```

#### **Payload (Claims):**
```json
{
  "email": "john@library.com",
  "given_name": "john_member",
  "nameid": "a1b2c3d4-e5f6-7890-1234-567890abcdef",
  "role": "Member",
  "exp": 1700074800,
  "iss": "http://localhost:5175",
  "aud": "http://localhost:5175"
}
```

#### **Signature:**
```
HMACSHA512(
  base64UrlEncode(header) + "." + base64UrlEncode(payload),
  secret_key
)
```

**⚠️ Important:** The payload is **base64-encoded, NOT encrypted!**  
Anyone can decode and read the payload. **Never put sensitive data like passwords in claims!**

---

## Using the Token in Requests

### **Client-Side (JavaScript/React/Angular):**

```javascript
// Store token after login
localStorage.setItem('token', response.token);

// Send token with every request
fetch('https://api.library.com/api/books', {
    headers: {
        'Authorization': `Bearer ${localStorage.getItem('token')}`
    }
});
```

---

### **Server-Side (ASP.NET Core validates automatically):**

```csharp
// In any controller
[Authorize]  // Requires valid JWT
[HttpGet]
public async Task<IActionResult> GetProtectedData()
{
    // Token is already validated by middleware!
    
    // Extract claims from token
    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    var email = User.FindFirst(ClaimTypes.Email)?.Value;
    var role = User.FindFirst(ClaimTypes.Role)?.Value;
    
    return Ok(new { userId, email, role });
}
```

**How it works:**
1. Client sends: `Authorization: Bearer <token>`
2. ASP.NET Core JWT middleware intercepts request
3. Validates signature using `SigningKey`
4. Extracts claims and populates `HttpContext.User`
5. Controller can access claims via `User` property

---

## Token Validation (Automatic in Program.cs)

```csharp
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // Validate the server that created the token
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        
        // Validate the recipient of the token
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JWT:Audience"],
        
        // Validate the signing key (most important!)
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JWT:SigningKey"]!)
        ),
        
        // Validate token expiry
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero  // No tolerance for expired tokens
    };
});
```

**What gets validated:**
1. **Signature** - Has token been tampered with?
2. **Issuer** - Was it created by our server?
3. **Audience** - Is it for our app?
4. **Lifetime** - Has it expired?

---

## Testing JWT Tokens

### **Decode Token Online:**
Visit: https://jwt.io/

Paste your token to see the decoded payload.

### **Example Token:**
```
eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJlbWFpbCI6ImpvaG5AbGlicmFyeS5jb20iLCJnaXZlbl9uYW1lIjoiam9obl9tZW1iZXIiLCJuYW1laWQiOiJhMWIyYzNkNCIsInJvbGUiOiJNZW1iZXIiLCJleHAiOjE3MDAwNzQ4MDAsImlzcyI6Imh0dHA6Ly9sb2NhbGhvc3Q6NTE3NSIsImF1ZCI6Imh0dHA6Ly9sb2NhbGhvc3Q6NTE3NSJ9.signature
```

**Decoded Payload:**
```json
{
  "email": "john@library.com",
  "given_name": "john_member",
  "nameid": "a1b2c3d4",
  "role": "Member",
  "exp": 1700074800,
  "iss": "http://localhost:5175",
  "aud": "http://localhost:5175"
}
```

---

## Common Errors & Solutions

### **Error 1: "The signature is invalid"**
**Cause:** `SigningKey` in `appsettings.json` doesn't match between creation and validation  
**Solution:** Ensure SAME key is used in `TokenService` and `Program.cs`

### **Error 2: "The token is expired"**
**Cause:** Token's `exp` claim has passed  
**Solution:** User needs to login again or use refresh token

### **Error 3: "IDX10503: Signature validation failed"**
**Cause:** `SigningKey` is too short  
**Solution:** Use at least 512 bits (64 characters)

### **Error 4: "The issuer is invalid"**
**Cause:** Token's `iss` doesn't match `ValidIssuer` in validation  
**Solution:** Ensure `JWT:Issuer` matches in `appsettings.json`

---

## Security Best Practices

1. **Use HTTPS** - Tokens sent over HTTP can be intercepted
2. **Short expiry times** - 15 min - 1 hour for access tokens
3. **Secure storage** - Use `httpOnly` cookies or secure storage
4. **Rotate keys** - Change `SigningKey` periodically
5. **Never log tokens** - Don't print tokens in console/logs
6. **Use refresh tokens** - For long-lived sessions
7. **Validate everything** - Signature, expiry, issuer, audience
8. **Strong signing key** - At least 512 bits, random characters

---

## Refresh Tokens (Advanced)

Access tokens expire quickly. Refresh tokens allow users to get new access tokens without re-entering credentials:

```
User logs in
  ↓
Server returns:
  - Access Token (expires in 15 min)
  - Refresh Token (expires in 7 days)
  ↓
Client uses Access Token for API calls
  ↓
Access Token expires
  ↓
Client sends Refresh Token to /api/auth/refresh
  ↓
Server validates Refresh Token
  ↓
Server returns new Access Token
```

**Implementation (not included in this guide):**
- Store refresh tokens in database
- Rotate refresh tokens on each use
- Allow revocation (logout)

---

## JWT vs Session Cookies

| Feature | JWT | Session Cookies |
|---------|-----|-----------------|
| **Storage** | Client (localStorage) | Server (memory/database) |
| **Scalability** | Stateless (scales easily) | Stateful (harder to scale) |
| **Size** | Larger (contains data) | Smaller (just session ID) |
| **Expiry** | Self-contained | Server controls |
| **Revocation** | Hard (token is valid until expires) | Easy (delete session) |
| **CORS** | Easy (just send header) | Complex (need credentials) |

**Best for APIs:** JWT ✅  
**Best for traditional web apps:** Session Cookies

---

## Summary

| Step | What Happens | Code |
|------|--------------|------|
| 1 | Create claims | `new Claim(ClaimTypes.Email, user.Email)` |
| 2 | Create signing key | `new SymmetricSecurityKey(bytes)` |
| 3 | Create credentials | `new SigningCredentials(key, algo)` |
| 4 | Create descriptor | `new SecurityTokenDescriptor {...}` |
| 5 | Generate token | `tokenHandler.CreateToken(descriptor)` |
| 6 | Convert to string | `tokenHandler.WriteToken(token)` |

**Token Structure:**
```
header.payload.signature
│      │       └─ HMAC-SHA512 signature
│      └─ Claims (user data)
└─ Algorithm & type
```

**Next:** Learn how to implement Login endpoint in `21-Login.md` 🚀


