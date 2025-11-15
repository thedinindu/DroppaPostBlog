namespace DroppaPostBlog.Models
{
    public class BlogPost
    {
        public int BlogPostId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime PublishedDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; }

        // Foreign key
        public int UserId { get; set; }
        public User User { get; set; }
        public ICollection<Comments> Comments { get; set; }
    }
}
