namespace api.Application.Helpers
{
    public class QueryObject
    {
        // === FILTERING ===
        public string? Title { get; set; } = null;
        public string? Author { get; set; } = null;
        public string? ISBN { get; set; } = null;
        public bool? IsAvailable { get; set; } = null;
        
        // === SORTING ===
        public string? SortBy { get; set; } = null;  // "Title", "Author", etc.
        public bool IsDescending { get; set; } = false;  // Default: ascending
        
        // === PAGINATION ===
        public int PageNumber { get; set; } = 1;      // Default: page 1
        public int PageSize { get; set; } = 20;       // Default: 20 items
    }
}
