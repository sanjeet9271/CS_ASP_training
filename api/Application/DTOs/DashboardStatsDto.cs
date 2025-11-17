namespace api.Application.DTOs
{
    public class DashboardStatsDto
    {
        public List<MostBorrowedBookDto> MostBorrowedBooks { get; set; } = new List<MostBorrowedBookDto>();
        public int TotalActiveLoans { get; set; }
        public decimal TotalFinesCollected { get; set; }
        public int TotalMembers { get; set; }
        public int TotalBooks { get; set; }
    }

    public class MostBorrowedBookDto
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int BorrowCount { get; set; }
    }
}

