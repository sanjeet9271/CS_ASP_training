namespace LearningWebAPI.Models
{
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsPublished { get; set; } = false;
        public int ViewCount { get; set; } = 0;  // Internal metric
        
        // Foreign key & Navigation
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}

