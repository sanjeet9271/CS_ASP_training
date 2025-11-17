using Microsoft.AspNetCore.Identity;

namespace api.Models
{
    public class AppUser : IdentityUser
    {
        public int? MemberId { get; set; }
        public Member? Member { get; set; } //Navigation Property
    }
}