# Learning Console App

A playground for learning and testing C# concepts.

## 🚀 How to Run

```bash
cd Concepts/LearningConsoleApp
dotnet run
```

## 📚 What You Can Learn Here

### **1. Basic C# Syntax**
- Variables and data types
- Control flow (if, switch, loops)
- Methods and functions
- Classes and objects

### **2. Collections**
- Arrays
- Lists
- Dictionaries
- LINQ queries

### **3. Async/Await**
- Task-based programming
- Async methods
- Parallel operations

### **4. LINQ Practice**
- Where, Select, OrderBy
- GroupBy, Join
- Aggregate functions
- Deferred execution

### **5. Design Patterns**
- Repository pattern
- Dependency injection (manual)
- Factory pattern
- Singleton pattern

## 📁 Project Structure

```
LearningConsoleApp/
├── Program.cs           # Main entry point
├── Examples/            # Create this folder for examples
│   ├── LinqExamples.cs
│   ├── AsyncExamples.cs
│   └── PatternExamples.cs
└── Models/              # Create this folder for practice models
    ├── Book.cs
    └── Student.cs
```

## 💡 Example Usage

```csharp
// Program.cs
using System;
using System.Collections.Generic;
using System.Linq;

// Practice LINQ
var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// Deferred execution
var evenNumbers = numbers.Where(n => n % 2 == 0);
Console.WriteLine("Even numbers: " + string.Join(", ", evenNumbers));

// Immediate execution
var sum = numbers.Sum();
Console.WriteLine($"Sum: {sum}");

// Practice async
await SomeAsyncMethod();

async Task SomeAsyncMethod()
{
    await Task.Delay(1000);
    Console.WriteLine("Async method completed!");
}
```

## 🎯 Practice Ideas

1. **Collections Practice:**
   - Create a list of books
   - Filter by author
   - Sort by title
   - Group by genre

2. **LINQ Practice:**
   - Practice deferred execution
   - Chain multiple operations
   - Use projection (Select)

3. **Async Practice:**
   - Simulate API calls with Task.Delay
   - Practice parallel operations with Task.WhenAll
   - Handle exceptions in async code

4. **Object-Oriented Practice:**
   - Create classes with inheritance
   - Implement interfaces
   - Practice encapsulation

## 🔗 Resources

- [C# Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)
- [LINQ Tutorial](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/linq/)
- [Async/Await Guide](https://docs.microsoft.com/en-us/dotnet/csharp/async)

---

**Happy Learning!** 🎓


