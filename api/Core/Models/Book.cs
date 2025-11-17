namespace api.Core.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int TotalCopies { get; set; } = 1;
        public int AvailableCopies { get; set; } = 1;
        public bool IsDeleted { get; set; } = false;

        public List<Review> Reviews { get; set; } = new List<Review>();
        public List<BookCategories> BookCategories { get; set; } = new List<BookCategories>();
        public List<Loan> Loans { get; set; } = new List<Loan>();
    }
}
