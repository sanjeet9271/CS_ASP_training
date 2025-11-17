using System.ComponentModel.DataAnnotations;

namespace api.Core.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters")]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;

        public Book Book { get; set; } = null!;
        public Member Member { get; set; } = null!;
    }
}
