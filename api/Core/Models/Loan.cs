namespace api.Core.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime LoanDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal FineAmount { get; set; } = 0;
        public bool IsFinePaid { get; set; } = false;

        // Navigation properties
        public Book Book { get; set; } = null!;
        public Member Member { get; set; } = null!;
    }
}
