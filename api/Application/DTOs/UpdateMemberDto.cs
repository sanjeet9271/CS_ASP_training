using System.ComponentModel.DataAnnotations;

namespace api.Application.DTOs
{
    public class UpdateMemberDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}

