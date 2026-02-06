using System.ComponentModel.DataAnnotations;

namespace QaApp.Models
{
    public class Comment
    {
        public int Id { get; set; }
        [Required] public string Body { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int? QuestionId { get; set; } // Can be on Question or Answer
        public Question Question { get; set; }
        public int? AnswerId { get; set; }
        public Answer Answer { get; set; }
    }
}