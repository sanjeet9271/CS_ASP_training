namespace LearningWebAPI.DTOs
{
    // Read DTO - What clients see
    public class PostDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public bool IsPublished { get; set; }
        
        // Include author info WITHOUT circular reference
        public string AuthorName { get; set; } = string.Empty;
        public int AuthorId { get; set; }
        
        // NO ViewCount (internal metric)
        // NO User navigation property (would cause circular ref!)
    }
    
    // Create DTO - For creating posts
    public class CreatePostDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsPublished { get; set; } = false;
        // NO Id (auto-generated)
        // NO UserId (comes from authenticated user)
    }
    
    // Update DTO - For editing posts
    public class UpdatePostDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
    }
}

