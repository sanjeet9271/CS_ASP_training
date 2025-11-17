namespace LearningWebAPI.DTOs
{
    // Read DTO - What clients see
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        // NO PasswordHash!
        // NO IsDeleted!
        // NO internal fields!
    }
    
    // Create DTO - For registration
    public class CreateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;  // Plain text, will be hashed
        // NO Id (auto-generated)
    }
    
    // Update DTO - For updating profile
    public class UpdateUserDto
    {
        public string Email { get; set; } = string.Empty;
        // Can update email only
        // NO password changes here (separate endpoint)
        // NO username changes (usually fixed)
    }
}

