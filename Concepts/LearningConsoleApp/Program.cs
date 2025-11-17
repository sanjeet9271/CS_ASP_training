// Learning Console App - Practice C# Concepts
// Uncomment sections to test different concepts

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

Console.WriteLine("🎓 Welcome to C# Learning Console App!\n");
Console.WriteLine("Uncomment different sections in Program.cs to practice concepts.\n");

// ========================================
// 1️⃣ BASIC C# SYNTAX
// ========================================
Console.WriteLine("=== 1. Basic C# Syntax ===");

// Variables
string name = "Alice";
int age = 25;
bool isStudent = true;
double gpa = 3.8;

Console.WriteLine($"Name: {name}, Age: {age}, GPA: {gpa}, Student: {isStudent}\n");

// ========================================
// 2️⃣ COLLECTIONS
// ========================================
Console.WriteLine("=== 2. Collections ===");

// List
var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
Console.WriteLine($"Numbers: {string.Join(", ", numbers)}");

// Dictionary
var students = new Dictionary<int, string>
{
    { 1, "Alice" },
    { 2, "Bob" },
    { 3, "Charlie" }
};
Console.WriteLine($"Students: {string.Join(", ", students.Select(s => $"{s.Key}={s.Value}"))}\n");

// ========================================
// 3️⃣ LINQ PRACTICE (Deferred Execution!)
// ========================================
Console.WriteLine("=== 3. LINQ Practice ===");

// Deferred execution - query is NOT executed yet
var evenNumbersQuery = numbers.Where(n => n % 2 == 0);
Console.WriteLine("Query created (not executed yet)");

// Now it executes when we enumerate
Console.WriteLine($"Even numbers: {string.Join(", ", evenNumbersQuery)}");

// Chain multiple operations (all deferred)
var result = numbers
    .Where(n => n > 3)              // Deferred
    .OrderByDescending(n => n)      // Deferred
    .Take(3)                        // Deferred
    .ToList();                      // EXECUTES HERE!

Console.WriteLine($"Top 3 numbers > 3: {string.Join(", ", result)}");

// Immediate execution methods
var sum = numbers.Sum();                    // Executes immediately
var count = numbers.Count(n => n > 5);      // Executes immediately
var any = numbers.Any(n => n > 100);        // Executes immediately

Console.WriteLine($"Sum: {sum}, Count > 5: {count}, Any > 100: {any}\n");

// ========================================
// 4️⃣ ASYNC/AWAIT
// ========================================
Console.WriteLine("=== 4. Async/Await ===");

await DemonstrateAsync();

async Task DemonstrateAsync()
{
    Console.WriteLine("Starting async operation...");
    
    // Simulate API call
    await Task.Delay(1000);
    Console.WriteLine("Operation completed after 1 second!");
    
    // Parallel operations
    var tasks = new[]
    {
        SimulateApiCall("API 1", 500),
        SimulateApiCall("API 2", 800),
        SimulateApiCall("API 3", 300)
    };
    
    await Task.WhenAll(tasks);
    Console.WriteLine("All parallel operations completed!\n");
}

async Task SimulateApiCall(string name, int delayMs)
{
    await Task.Delay(delayMs);
    Console.WriteLine($"  {name} completed after {delayMs}ms");
}

// ========================================
// 5️⃣ PRACTICE WITH BOOKS (Like Library API)
// ========================================
Console.WriteLine("=== 5. Practice with Books ===");

var books = new List<Book>
{
    new Book { Id = 1, Title = "1984", Author = "George Orwell", Year = 1949 },
    new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", Year = 1960 },
    new Book { Id = 3, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Year = 1925 },
    new Book { Id = 4, Title = "Pride and Prejudice", Author = "Jane Austen", Year = 1813 },
    new Book { Id = 5, Title = "1984", Author = "George Orwell", Year = 1949 }
};

// LINQ queries (practice deferred execution!)
var booksBy20thCentury = books.Where(b => b.Year >= 1900 && b.Year < 2000);
var sortedByYear = booksBy20thCentury.OrderBy(b => b.Year);
var bookTitles = sortedByYear.Select(b => b.Title);

Console.WriteLine("20th Century Books:");
foreach (var title in bookTitles)
{
    Console.WriteLine($"  - {title}");
}

// Group by author
var booksByAuthor = books
    .GroupBy(b => b.Author)
    .Select(g => new { Author = g.Key, Count = g.Count() });

Console.WriteLine("\nBooks by Author:");
foreach (var group in booksByAuthor)
{
    Console.WriteLine($"  {group.Author}: {group.Count} book(s)");
}

// ========================================
// 6️⃣ TRY YOUR OWN CODE HERE!
// ========================================
Console.WriteLine("\n=== 6. Your Practice Area ===");
Console.WriteLine("Add your own code here to practice!");
Console.WriteLine("Try:");
Console.WriteLine("  - Create more complex LINQ queries");
Console.WriteLine("  - Practice async/await patterns");
Console.WriteLine("  - Implement design patterns");
Console.WriteLine("  - Work with different collections");

// Keep console open
Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();

// ========================================
// MODELS (Practice classes)
// ========================================
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int Year { get; set; }
    
    public override string ToString()
    {
        return $"{Title} by {Author} ({Year})";
    }
}

// Add more classes here for practice!
