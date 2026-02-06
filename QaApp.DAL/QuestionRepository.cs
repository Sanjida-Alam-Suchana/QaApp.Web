using Microsoft.EntityFrameworkCore;
using QaApp.Models;

namespace QaApp.DAL
{
    public class QuestionRepository : BaseRepository<Question>, IQuestionRepository
    {
        public QuestionRepository(AppDbContext context) : base(context) { }

        public async Task<Question> GetWithAnswersAsync(int id)
        {
            return await _context.Questions
                .Include(q => q.Answers).ThenInclude(a => a.Comments)
                .Include(q => q.Comments)
                .Include(q => q.User)
                .FirstOrDefaultAsync(q => q.Id == id);
        }
    }
}