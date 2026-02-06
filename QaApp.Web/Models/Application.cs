using Microsoft.AspNetCore.Identity;

namespace QaApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Add custom fields if needed, e.g., public string DisplayName { get; set; }
        public ICollection<Question> Questions { get; set; }
        public ICollection<Answer> Answers { get; set; }
        public ICollection<Comment> Comments { get; set; }
    }
}