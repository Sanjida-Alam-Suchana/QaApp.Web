using QaApp.Models;

namespace QaApp.BLL
{
    public interface IQuestionService
    {
        Task<IEnumerable<Question>> GetAllAsync();
        Task<Question> GetByIdAsync(int id);
        Task CreateAsync(Question question, string userId);
        Task UpdateAsync(Question question, string userId);
        Task DeleteAsync(int id, string userId);
        Task AcceptAnswerAsync(int questionId, int answerId, string userId);
        // Add more for comments if needed
    }

    public class Question
    {
    }
}