using System.ComponentModel.DataAnnotations;

namespace api.DTO
{
    public class UpdateBookDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        public bool IsAvailable { get; set; }
    }
}