namespace api.Application.DTOs
{
    public class ReturnResponseDto
    {
        public int LoanId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public DateTime ReturnDate { get; set; }
        public decimal FineAmount { get; set; }
        public int DaysOverdue { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}

