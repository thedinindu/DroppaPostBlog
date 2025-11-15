using System.ComponentModel.DataAnnotations;

namespace DroppaPostBlog.Models
{
    public class Comments
    {
        [Key]
        public int CommentId { get; set; }
        public string Content { get; set; }
        public string CommentedBy { get; set; }
        public DateTime CommentedDate { get; set; } = DateTime.UtcNow;

        // Foreign key
        public int PostId { get; set; }
        public BlogPost Post { get; set; }
    }
}
