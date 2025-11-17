# One-to-One Relationships

## What is a One-to-One Relationship?

A **One-to-One** relationship links **exactly one instance** of an entity to **exactly one instance** of another entity. It's perfect for:
- User profiles (User ↔ Profile)
- User-generated content metadata (Comment ↔ User)
- Passport/Driver's License (Person ↔ Passport)
- Submodels within models

## Real-World Example: Comments with User Attribution

**Scenario:** When a user creates a comment, we want to know **who created it** so we can display their username.

```
Comment → User (Author)
"Great stock!" → investor123
"I disagree." → trader456
```

---

## One-to-Many vs One-to-One

### One-to-Many (Array/Collection)

```csharp
public class Book
{
    public int Id { get; set; }
    public List<Review> Reviews { get; set; }  // ✅ Array = Multiple reviews
}
```

### One-to-One (Single Object)

```csharp
public class Comment
{
    public int Id { get; set; }
    public AppUser AppUser { get; set; }  // ✅ Object = ONE user
}
```

**Key Difference:** 
- **One-to-Many** uses `List<T>` or `ICollection<T>`
- **One-to-One** uses a **single object** (no collection)

---

## Implementation

### Step 1: Add Foreign Key and Navigation Property

**Comment.cs:**
```csharp
public class Comment
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; } = DateTime.Now;
    
    // Foreign Key for Stock (Many-to-One)
    public int? StockId { get; set; }
    public Stock? Stock { get; set; }
    
    // Foreign Key for User (One-to-One)
    public string AppUserId { get; set; } = string.Empty;  // ✅ Foreign Key
    public AppUser AppUser { get; set; } = null!;          // ✅ Navigation Property
}
```

**Key Points:**
1. ✅ Add `AppUserId` (Foreign Key)
2. ✅ Add `AppUser` navigation property (single object, **NOT** a list)
3. ❌ **No collection on the other side!** (That's what makes it One-to-One)

---

### Step 2: Migration

```bash
# Create migration
dotnet ef migrations add CommentOneToOne

# Apply to database
dotnet ef database update
```

**Database Result:**

```
Comments Table:
┌────┬─────────────┬─────────┬─────────────┐
│ Id │   Title     │ StockId │ AppUserId   │
├────┼─────────────┼─────────┼─────────────┤
│ 1  │ "Great!"    │   1     │ "user1-guid"│
│ 2  │ "I disagree"│   1     │ "user2-guid"│
└────┴─────────────┴─────────┴─────────────┘
```

**Notice:** `AppUserId` is just a column, **not an array or table**.

---

## CRUD Operations

### 1. Create Comment with User

**Controller:**
```csharp
[HttpPost("{stockId:int}")]
[Authorize]
public async Task<IActionResult> Create([FromRoute] int stockId, CreateCommentDto commentDto)
{
    // Verify stock exists
    if (!await _stockRepo.StockExists(stockId))
        return BadRequest("Stock does not exist");
    
    // Step 1: Get user from claims
    var username = User.GetUsername();  // From Claims Extension
    var appUser = await _userManager.FindByNameAsync(username);
    
    // Step 2: Map DTO to Model
    var commentModel = _mapper.Map<Comment>(commentDto);
    commentModel.StockId = stockId;
    
    // Step 3: Assign user BEFORE saving (the "trick"!)
    commentModel.AppUserId = appUser.Id;
    
    // Step 4: Save to database
    await _commentRepo.CreateAsync(commentModel);
    
    return Ok(_mapper.Map<CommentDto>(commentModel));
}
```

**The "Sneaky" Part:** Before saving the comment, we grab the user from claims and assign `AppUserId`. When the comment is saved, it includes the user reference automatically! 🎩✨

---

### 2. Read Comments with User

**Problem:** Without `.Include()`, the `AppUser` navigation property will be `null`.

**Repository Method:**
```csharp
public async Task<List<Comment>> GetAllAsync()
{
    return await _context.Comments
        .Include(c => c.AppUser)  // ✅ Eager load user
        .ToListAsync();
}

public async Task<Comment?> GetByIdAsync(int id)
{
    return await _context.Comments
        .Include(c => c.AppUser)  // ✅ Eager load user
        .FirstOrDefaultAsync(c => c.Id == id);
}
```

**Key Point:** Always use `.Include(c => c.AppUser)` when you need user data!

---

### 3. Nested Includes (Double Nesting)

**Scenario:** Get stocks with comments, and each comment should include the user.

**Repository Method:**
```csharp
public async Task<List<Stock>> GetAllAsync()
{
    return await _context.Stocks
        .Include(s => s.Comments)           // Load comments
            .ThenInclude(c => c.AppUser)    // Then load users in comments
        .ToListAsync();
}
```

**Visual Representation:**
```
Stock
  └── Comments[]
        └── AppUser (nested inside each comment)
```

---

### 4. Return User Data in DTOs

**CommentDto.cs:**
```csharp
public class CommentDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public string CreatedBy { get; set; } = string.Empty;  // ✅ Username
}
```

**Mapper Configuration:**
```csharp
CreateMap<Comment, CommentDto>()
    .ForMember(dest => dest.CreatedBy, 
        opt => opt.MapFrom(src => src.AppUser.Username));
```

**Or Manual Mapping:**
```csharp
public static CommentDto ToCommentDto(this Comment commentModel)
{
    return new CommentDto
    {
        Id = commentModel.Id,
        Title = commentModel.Title,
        Content = commentModel.Content,
        CreatedOn = commentModel.CreatedOn,
        CreatedBy = commentModel.AppUser.Username  // ✅ Access navigation property
    };
}
```

---

## Complete Flow Example

### 1. User Creates Comment

```
Request: POST /api/comment/1
Authorization: Bearer <JWT>
Body: { "title": "Great stock!", "content": "..." }
```

### 2. Backend Process

```csharp
// Extract username from JWT claims
var username = User.GetUsername();  // "investor123"

// Find user in database
var appUser = await _userManager.FindByNameAsync(username);

// Create comment and link to user
var comment = new Comment
{
    Title = "Great stock!",
    Content = "...",
    StockId = 1,
    AppUserId = appUser.Id  // ← Link to user!
};

await _context.Comments.AddAsync(comment);
await _context.SaveChangesAsync();
```

### 3. Response

```json
{
  "id": 42,
  "title": "Great stock!",
  "content": "...",
  "createdOn": "2024-11-17T10:30:00Z",
  "createdBy": "investor123"  ← User's name shown!
}
```

---

## Node.js Analogy

**Mongoose (MongoDB):**
```javascript
const commentSchema = new mongoose.Schema({
  title: String,
  content: String,
  userId: { type: mongoose.Schema.Types.ObjectId, ref: 'User' }  // One-to-One
});

// Populate user
const comments = await Comment.find().populate('userId');
```

**Sequelize (SQL):**
```javascript
Comment.belongsTo(User, { foreignKey: 'userId' });

// Include user
const comments = await Comment.findAll({
  include: User
});
```

---

## Key Differences Summary

| Feature | One-to-Many | One-to-One |
|---------|-------------|------------|
| **Property Type** | `List<T>` or `ICollection<T>` | Single object (no collection) |
| **Example** | `List<Comment> Comments` | `AppUser AppUser` |
| **Database** | Multiple rows with FK | Single FK column |
| **Use Case** | One Stock → Many Comments | One Comment → One Author |

---

## Common Patterns

### 1. User-Generated Content

```csharp
public class Comment
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    
    // One-to-One: Who created this?
    public string AppUserId { get; set; }
    public AppUser AppUser { get; set; } = null!;
}
```

### 2. User Profiles

```csharp
public class User
{
    public string Id { get; set; }
    public string Email { get; set; }
    
    // One-to-One: Extended profile data
    public UserProfile Profile { get; set; }
}

public class UserProfile
{
    public int Id { get; set; }
    public string Bio { get; set; }
    public string AvatarUrl { get; set; }
    
    public string UserId { get; set; }
    public User User { get; set; }
}
```

---

## Summary

| Concept | Purpose |
|---------|---------|
| **Foreign Key** | Links comment to user (e.g., `AppUserId`) |
| **Navigation Property** | Single object, not a collection |
| **`.Include()`** | Eager load related user data |
| **`.ThenInclude()`** | Load nested relationships |
| **Claims Extension** | Extract user from JWT token |
| **Before Save** | Assign user to entity before saving |

---

## Key Takeaways

✅ **One-to-One uses a single object**, not a collection  
✅ **Add FK + Navigation Property** on the "child" entity  
✅ **Always `.Include()`** the navigation property when querying  
✅ **Use `.ThenInclude()`** for nested relationships  
✅ **Assign user from claims** before saving  
✅ **Return username in DTOs** for better UX  

---

## Common Pitfalls

❌ **Forgetting `.Include()`:**
```csharp
// Bad - AppUser will be null!
var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
var username = comment.AppUser.Username;  // 💥 NullReferenceException!
```

✅ **Always Include:**
```csharp
// Good
var comment = await _context.Comments
    .Include(c => c.AppUser)
    .FirstOrDefaultAsync(c => c.Id == id);
var username = comment.AppUser.Username;  // ✅ Works!
```

❌ **Using a List (makes it One-to-Many):**
```csharp
// Wrong - This is One-to-Many!
public List<AppUser> AppUsers { get; set; }
```

✅ **Use Single Object:**
```csharp
// Correct - This is One-to-One
public AppUser AppUser { get; set; }
```

---

## Advanced: Bidirectional One-to-One

```csharp
public class User
{
    public string Id { get; set; }
    public UserProfile Profile { get; set; }  // ← One-to-One from User side
}

public class UserProfile
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public User User { get; set; }  // ← One-to-One from Profile side
}

// Configure in DbContext
modelBuilder.Entity<User>()
    .HasOne(u => u.Profile)
    .WithOne(p => p.User)
    .HasForeignKey<UserProfile>(p => p.UserId);
```

**When to use:** When both entities need to reference each other directly.

