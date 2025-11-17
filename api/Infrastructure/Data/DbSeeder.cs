using api.Core.Models;

namespace api.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static void SeedData(AppDbContext context)
        {
            // Check if we already have books
            if (context.Books.Any())
            {
                return; // Database has been seeded already
            }

            // Create sample books
            var books = new List<Book>
            {
                new Book
                {
                    Title = "1984",
                    ISBN = "978-0451524935",
                    Author = "George Orwell",
                    TotalCopies = 3,
                    AvailableCopies = 2
                },
                new Book
                {
                    Title = "To Kill a Mockingbird",
                    ISBN = "978-0060935467",
                    Author = "Harper Lee",
                    TotalCopies = 2,
                    AvailableCopies = 1
                },
                new Book
                {
                    Title = "The Great Gatsby",
                    ISBN = "978-0743273565",
                    Author = "F. Scott Fitzgerald",
                    TotalCopies = 4,
                    AvailableCopies = 4
                },
                new Book
                {
                    Title = "Pride and Prejudice",
                    ISBN = "978-0141439518",
                    Author = "Jane Austen",
                    TotalCopies = 2,
                    AvailableCopies = 0
                },
                new Book
                {
                    Title = "The Catcher in the Rye",
                    ISBN = "978-0316769488",
                    Author = "J.D. Salinger",
                    TotalCopies = 5,
                    AvailableCopies = 5
                }
            };

            context.Books.AddRange(books);
            context.SaveChanges();

            // Create sample members
            var members = new List<Member>
            {
                new Member
                {
                    Name = "John Doe",
                    Email = "john.doe@example.com",
                    MembershipDate = DateTime.Now.AddMonths(-6)
                },
                new Member
                {
                    Name = "Jane Smith",
                    Email = "jane.smith@example.com",
                    MembershipDate = DateTime.Now.AddMonths(-3)
                },
                new Member
                {
                    Name = "Bob Johnson",
                    Email = "bob.johnson@example.com",
                    MembershipDate = DateTime.Now.AddMonths(-1)
                }
            };

            context.Members.AddRange(members);
            context.SaveChanges();

            // Create sample loans (so members can review books they've borrowed)
            var loans = new List<Loan>
            {
                new Loan
                {
                    BookId = 1, // 1984
                    MemberId = 1, // John Doe
                    LoanDate = DateTime.Now.AddDays(-30),
                    DueDate = DateTime.Now.AddDays(-16),
                    ReturnDate = DateTime.Now.AddDays(-10)
                },
                new Loan
                {
                    BookId = 2, // To Kill a Mockingbird
                    MemberId = 1, // John Doe
                    LoanDate = DateTime.Now.AddDays(-20),
                    DueDate = DateTime.Now.AddDays(-6),
                    ReturnDate = null // Still borrowed
                },
                new Loan
                {
                    BookId = 3, // The Great Gatsby
                    MemberId = 2, // Jane Smith
                    LoanDate = DateTime.Now.AddDays(-25),
                    DueDate = DateTime.Now.AddDays(-11),
                    ReturnDate = DateTime.Now.AddDays(-5)
                }
            };

            context.Loans.AddRange(loans);
            context.SaveChanges();
        }
    }
}
