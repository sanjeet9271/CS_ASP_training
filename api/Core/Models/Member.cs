namespace api.Core.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime MembershipDate { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;

        public List<Review> Reviews { get; set; } = new List<Review>();
        public List<Loan> Loans { get; set; } = new List<Loan>();
    }
}
