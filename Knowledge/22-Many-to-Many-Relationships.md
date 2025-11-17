# Many-to-Many Relationships

## What is a Many-to-Many Relationship?

A **Many-to-Many** relationship allows **infinite combinations** between two entities. It's perfect for:
- User favorites/likes
- Stock portfolios
- Student enrollments
- Product tags
- Social connections (followers/following)

## Real-World Example: Stock Portfolio

**Scenario:** Users can add multiple stocks to their portfolio, and each stock can belong to multiple users' portfolios.

```
User 1 → Stock A, Stock B, Stock C
User 2 → Stock A, Stock D
User 3 → Stock B, Stock C, Stock D
```

---

## Why Not One-to-Many?

### ❌ One-to-Many Limitation

```csharp
public class Stock
{
    public int Id { get; set; }
    public int UserId { get; set; }  // ❌ Only ONE user can own this stock!
    public User User { get; set; }
}
```

**Problem:** Each stock can only belong to ONE user. No sharing!

---

## Solution: Join Table Pattern

### The Join Table Concept

```
┌──────────┐         ┌──────────────┐         ┌──────────┐
│  Users   │         │  Portfolio   │         │  Stocks  │
├──────────┤         ├──────────────┤         ├──────────┤
│ Id       │────────▶│ AppUserId    │◀────────│ Id       │
│ Username │         │ StockId      │         │ Symbol   │
│ Email    │         └──────────────┘         │ Name     │
└──────────┘                                   └──────────┘
```

The **Portfolio** table acts as a **bridge** connecting Users and Stocks with infinite combinations.

---

## Implementation Steps

### Step 1: Create the Join Table Model

```csharp
[Table("Portfolios")]
public class Portfolio
{
    // Foreign Keys
    public string AppUserId { get; set; }
    public int StockId { get; set; }
    
    // Navigation Properties (for developer convenience)
    public AppUser AppUser { get; set; } = null!;
    public Stock Stock { get; set; } = null!;
}
```

**Key Points:**
- Contains **two Foreign Keys** (AppUserId, StockId)
- Contains **two Navigation Properties** (AppUser, Stock)
- No `Id` property needed (composite key)

---

### Step 2: Add Collections to Related Models

**AppUser.cs:**
```csharp
public class AppUser : IdentityUser
{
    // One User can have Many Portfolio entries
    public List<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
}
```

**Stock.cs:**
```csharp
[Table("Stocks")]
public class Stock
{
    public int Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    
    // One Stock can be in Many Portfolio entries
    public List<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
}
```

---

### Step 3: Configure in DbContext

**AppDbContext.cs:**
```csharp
public class AppDbContext : IdentityDbContext<AppUser>
{
    public DbSet<Stock> Stocks { get; set; }
    public DbSet<Portfolio> Portfolios { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure composite primary key
        modelBuilder.Entity<Portfolio>()
            .HasKey(p => new { p.AppUserId, p.StockId });
        
        // Configure User → Portfolio relationship
        modelBuilder.Entity<Portfolio>()
            .HasOne(p => p.AppUser)
            .WithMany(u => u.Portfolios)
            .HasForeignKey(p => p.AppUserId);
        
        // Configure Stock → Portfolio relationship
        modelBuilder.Entity<Portfolio>()
            .HasOne(p => p.Stock)
            .WithMany(s => s.Portfolios)
            .HasForeignKey(p => p.StockId);
    }
}
```

---

## CRUD Operations

### 1. Create (Add Stock to Portfolio)

**Controller:**
```csharp
[HttpPost]
[Authorize]
public async Task<IActionResult> AddPortfolio(string symbol)
{
    // Step 1: Get user from claims
    var username = User.GetUsername();
    var appUser = await _userManager.FindByNameAsync(username);
    
    // Step 2: Get stock by symbol
    var stock = await _stockRepo.GetBySymbolAsync(symbol);
    if (stock == null) return NotFound("Stock not found");
    
    // Step 3: Check for duplicates
    var userPortfolio = await _portfolioRepo.GetUserPortfolio(appUser);
    if (userPortfolio.Any(s => s.Symbol.ToLower() == symbol.ToLower()))
        return BadRequest("Cannot add same stock to portfolio");
    
    // Step 4: Create Portfolio object
    var portfolioModel = new Portfolio
    {
        StockId = stock.Id,
        AppUserId = appUser.Id
    };
    
    // Step 5: Save to database
    await _portfolioRepo.CreateAsync(portfolioModel);
    
    return Created();
}
```

---

### 2. Read (Get User's Portfolio)

**Repository Method:**
```csharp
public async Task<List<Stock>> GetUserPortfolio(AppUser user)
{
    return await _context.Portfolios
        .Where(p => p.AppUserId == user.Id)
        .Select(p => new Stock
        {
            Id = p.Stock.Id,
            Symbol = p.Stock.Symbol,
            CompanyName = p.Stock.CompanyName,
            Purchase = p.Stock.Purchase,
            LastDiv = p.Stock.LastDiv,
            Industry = p.Stock.Industry,
            MarketCap = p.Stock.MarketCap
        })
        .ToListAsync();
}
```

**Key Insight:** We transform join table data into Stock objects for easier consumption.

**Controller:**
```csharp
[HttpGet]
[Authorize]
public async Task<IActionResult> GetUserPortfolio()
{
    var username = User.GetUsername();
    var appUser = await _userManager.FindByNameAsync(username);
    
    var userPortfolio = await _portfolioRepo.GetUserPortfolio(appUser);
    
    return Ok(userPortfolio);
}
```

---

### 3. Delete (Remove Stock from Portfolio)

**Repository Method:**
```csharp
public async Task<Portfolio?> DeletePortfolio(AppUser user, string symbol)
{
    var portfolioModel = await _context.Portfolios
        .FirstOrDefaultAsync(p => 
            p.AppUserId == user.Id && 
            p.Stock.Symbol.ToLower() == symbol.ToLower());
    
    if (portfolioModel == null) return null;
    
    _context.Portfolios.Remove(portfolioModel);
    await _context.SaveChangesAsync();
    
    return portfolioModel;
}
```

**Controller:**
```csharp
[HttpDelete]
[Authorize]
public async Task<IActionResult> DeletePortfolio(string symbol)
{
    var username = User.GetUsername();
    var appUser = await _userManager.FindByNameAsync(username);
    
    var userPortfolio = await _portfolioRepo.GetUserPortfolio(appUser);
    var filteredStock = userPortfolio
        .Where(s => s.Symbol.ToLower() == symbol.ToLower())
        .ToList();
    
    if (filteredStock.Count == 0)
        return BadRequest("Stock not in your portfolio");
    
    await _portfolioRepo.DeletePortfolio(appUser, symbol);
    
    return Ok();
}
```

---

## Common Patterns

### Composite Primary Key

```csharp
modelBuilder.Entity<Portfolio>()
    .HasKey(p => new { p.AppUserId, p.StockId });
```

**Why?** Ensures no duplicate combinations (User1 can't add StockA twice).

### Table Naming

```csharp
[Table("Portfolios")]
public class Portfolio { }
```

**Best Practice:** Explicitly name tables to avoid EF Core's automatic naming issues in many-to-many.

---

## Migration Commands

```bash
# Create migration
dotnet ef migrations add ManyToMany

# Apply to database
dotnet ef database update
```

---

## Database Structure

**Portfolios Table:**
```
┌─────────────┬─────────┐
│ AppUserId   │ StockId │ ← Composite Primary Key
├─────────────┼─────────┤
│ "user1-guid"│   1     │
│ "user1-guid"│   3     │
│ "user2-guid"│   1     │
│ "user2-guid"│   2     │
└─────────────┴─────────┘
```

---

## Node.js Analogy

**Mongoose (MongoDB):**
```javascript
const userSchema = new mongoose.Schema({
  username: String,
  stocks: [{ type: mongoose.Schema.Types.ObjectId, ref: 'Stock' }]
});

const stockSchema = new mongoose.Schema({
  symbol: String,
  users: [{ type: mongoose.Schema.Types.ObjectId, ref: 'User' }]
});
```

**Sequelize (SQL):**
```javascript
User.belongsToMany(Stock, { through: 'Portfolio' });
Stock.belongsToMany(User, { through: 'Portfolio' });
```

---

## Summary

| Concept | Purpose |
|---------|---------|
| **Join Table** | Bridge table connecting two entities |
| **Foreign Keys** | AppUserId + StockId (composite key) |
| **Navigation Properties** | For developer convenience, not database columns |
| **Composite Key** | Prevents duplicate combinations |
| **Select Transform** | Convert join table data to meaningful objects |

---

## Key Takeaways

✅ **Use Many-to-Many for:** Favorites, tags, portfolios, enrollments, social connections  
✅ **Join Table Pattern:** Always create a dedicated model for the relationship  
✅ **Composite Key:** Use both foreign keys as primary key  
✅ **Transform Data:** Select into target objects, not join table objects  
✅ **Check Duplicates:** Before adding, verify the combination doesn't exist  

---

## Common Pitfalls

❌ **Returning Join Table Directly:**
```csharp
// Bad - returns Portfolio objects
return await _context.Portfolios.Where(p => p.AppUserId == userId).ToListAsync();
```

✅ **Transform to Target Entity:**
```csharp
// Good - returns Stock objects
return await _context.Portfolios
    .Where(p => p.AppUserId == userId)
    .Select(p => p.Stock)
    .ToListAsync();
```

❌ **Forgetting to Check Duplicates:**
```csharp
// Bad - allows duplicates
await _context.Portfolios.AddAsync(new Portfolio { ... });
```

✅ **Validate Before Adding:**
```csharp
// Good - checks first
if (await _context.Portfolios.AnyAsync(p => p.AppUserId == userId && p.StockId == stockId))
    return BadRequest("Already exists");
```

---

## Advanced: Custom Join Table with Additional Properties

```csharp
public class Portfolio
{
    public string AppUserId { get; set; }
    public int StockId { get; set; }
    
    // Additional metadata
    public DateTime AddedDate { get; set; } = DateTime.Now;
    public decimal PurchasePrice { get; set; }
    public int Quantity { get; set; }
    
    public AppUser AppUser { get; set; } = null!;
    public Stock Stock { get; set; } = null!;
}
```

**When to use:** When the relationship itself has meaningful data (purchase date, quantity, etc.).

