# Database Migrations

## What are Migrations?

Migrations are **version control for your database schema**. They track changes to your models and apply them to the database.

## Node.js Analogy

**Sequelize:**
```bash
# Create migration
npx sequelize migration:generate --name add-books-table

# Run migrations
npx sequelize db:migrate

# Rollback
npx sequelize db:migrate:undo
```

**Entity Framework Core:**
```bash
# Create migration
dotnet ef migrations add AddBooksTable

# Apply migrations
dotnet ef database update

# Rollback
dotnet ef database update PreviousMigrationName
```

## Why Migrations?

1. **Track schema changes** - Like Git for your database
2. **Team collaboration** - Share database changes
3. **Rollback capability** - Undo changes if needed
4. **Environment consistency** - Same schema across dev/staging/production

## Migration Workflow

### Step 1: Create a Model

```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
}
```

### Step 2: Create Migration

```bash
dotnet ef migrations add InitialCreate
```

**What happens:**
- Creates `Migrations/` folder
- Generates migration file with `Up()` and `Down()` methods
- Tracks changes to models

**Generated migration file:**
```csharp
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Books",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Title = table.Column<string>(nullable: false),
                ISBN = table.Column<string>(nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Books", x => x.Id);
            });
    }
    
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Books");
    }
}
```

### Step 3: Apply Migration

```bash
dotnet ef database update
```

**What happens:**
- Runs the `Up()` method
- Creates/modifies database tables
- Updates `__EFMigrationsHistory` table

## Common Scenarios

### Adding a New Column

**1. Update Model:**
```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } = false; // NEW
}
```

**2. Create Migration:**
```bash
dotnet ef migrations add AddIsDeletedToBook
```

**3. Apply Migration:**
```bash
dotnet ef database update
```

**Generated SQL:**
```sql
ALTER TABLE Books ADD IsDeleted INTEGER NOT NULL DEFAULT 0;
```

### Adding a New Table

**1. Create Model:**
```csharp
public class Review
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int Rating { get; set; }
}
```

**2. Add to DbContext:**
```csharp
public DbSet<Review> Reviews { get; set; }
```

**3. Create & Apply Migration:**
```bash
dotnet ef migrations add AddReviewModel
dotnet ef database update
```

### Relationships/Foreign Keys

**Migration automatically creates:**
```sql
CREATE TABLE Reviews (
    Id INTEGER PRIMARY KEY,
    BookId INTEGER NOT NULL,
    FOREIGN KEY (BookId) REFERENCES Books(Id)
);
```

## Common Commands

| Command | Purpose |
|---------|---------|
| `dotnet ef migrations add Name` | Create new migration |
| `dotnet ef database update` | Apply all pending migrations |
| `dotnet ef database update MigrationName` | Apply up to specific migration |
| `dotnet ef migrations remove` | Remove last migration (if not applied) |
| `dotnet ef migrations list` | List all migrations |
| `dotnet ef database drop` | Drop database |

## Migration Files

After creating migrations, you'll see:

```
Migrations/
├── 20251116090805_InitialCreate.cs
├── 20251116104018_AddIsDeletedToBook.cs
├── 20251116132737_AddReviewModel.cs
└── AppDbContextModelSnapshot.cs
```

- **Timestamp** ensures order
- **Name** describes the change
- **ModelSnapshot** represents current state

## Installing EF Core Tools

**One-time setup:**
```bash
dotnet tool install --global dotnet-ef --version 9.0.0
```

**Verify installation:**
```bash
dotnet ef --version
```

## Troubleshooting

### "Build Failed"
```bash
# Build first
dotnet build

# Then create migration
dotnet ef migrations add MigrationName
```

### "No DbContext found"
Make sure:
1. DbContext is in the project
2. Project has EF Core packages installed
3. You're in the correct directory

### "Migration already applied"
```bash
# To rollback
dotnet ef database update PreviousMigrationName

# To remove
dotnet ef migrations remove
```

## Best Practices

1. **Descriptive names** - `AddReviewModel` not `Update1`
2. **Small migrations** - One change per migration
3. **Test before applying** - Review generated SQL
4. **Never modify applied migrations** - Create new ones instead
5. **Commit migrations to Git** - Share with team

## Summary

- **Migrations** = Version control for database schema
- `dotnet ef migrations add` = Create migration
- `dotnet ef database update` = Apply migrations
- **Up()** = Apply changes
- **Down()** = Rollback changes
- Track all schema changes over time

