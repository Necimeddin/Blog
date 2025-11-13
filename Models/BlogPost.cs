using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Blog.Models
{
    public enum BlogStatus
    {
        Public, 
        Private,
        Hidden
    }
    public class BlogPost
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int UserId { get; set; }
        public User User { get; set; }

        public BlogStatus Status { get; set; } = BlogStatus.Private;
        [NotMapped]
        public bool IsPublic
        {
            get => Status == BlogStatus.Public;
            set => Status = value ? BlogStatus.Public : BlogStatus.Private;
        }
    }
}