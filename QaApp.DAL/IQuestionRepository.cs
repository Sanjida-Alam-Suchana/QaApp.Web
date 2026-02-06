using QaApp.Models;

namespace QaApp.DAL
{
    public interface IQuestionRepository : IRepository<Question>
    {
        // Add custom methods if needed, e.g., Task<Question> GetWithAnswersAsync(int id);
        Task<Question> GetWithAnswersAsync(int id);
    }
}