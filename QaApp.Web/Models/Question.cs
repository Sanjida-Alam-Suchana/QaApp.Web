using System.ComponentModel.DataAnnotations;

namespace QaApp.Models
{
    public class Question
    {
        public int Id { get; set; }
        [Required] public string Title { get; set; }
        [Required] public string Body { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string UserId { get; set; } // From Identity
        public ApplicationUser User { get; set; } // Navigation
        public ICollection<Answer> Answers { get; set; }
        public ICollection<Comment> Comments { get; set; }
    }
}