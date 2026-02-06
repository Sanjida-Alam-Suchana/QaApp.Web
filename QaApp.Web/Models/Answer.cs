using System.ComponentModel.DataAnnotations;

namespace QaApp.Models
{
    public class Answer
    {
        public int Id { get; set; }
        [Required] public string Body { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsAccepted { get; set; } = false;
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int QuestionId { get; set; }
        public Question Question { get; set; }
        public ICollection<Comment> Comments { get; set; }
    }
}