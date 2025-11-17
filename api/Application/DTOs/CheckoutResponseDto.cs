namespace api.Application.DTOs
{
    public class CheckoutResponseDto
    {
        public int LoanId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}

