using QaApp.DAL;
using QaApp.Models;

namespace QaApp.BLL
{
    public class QuestionService : IQuestionService
    {
        private readonly IQuestionRepository _repo;
        private readonly IAnswerRepository _answerRepo; // Inject if needed

        public QuestionService(IQuestionRepository repo, IAnswerRepository answerRepo)
        {
            _repo = repo;
            _answerRepo = answerRepo;
        }

        public async Task<IEnumerable<Question>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Question> GetByIdAsync(int id) => await _repo.GetWithAnswersAsync(id); // Includes answers/comments

        public async Task CreateAsync(Question question, string userId)
        {
            question.UserId = userId;
            await _repo.AddAsync(question);
            await _repo.SaveChangesAsync();
        }

        public async Task UpdateAsync(Question question, string userId)
        {
            var existing = await _repo.GetByIdAsync(question.Id);
            if (existing == null || existing.UserId != userId) throw new UnauthorizedAccessException("Not your question");
            existing.Title = question.Title;
            existing.Body = question.Body;
            _repo.Update(existing);
            await _repo.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id, string userId)
        {
            var question = await _repo.GetByIdAsync(id);
            if (question == null || question.UserId != userId) throw new UnauthorizedAccessException("Not your question");
            _repo.Delete(question);
            await _repo.SaveChangesAsync();
        }

        public async Task AcceptAnswerAsync(int questionId, int answerId, string userId)
        {
            var question = await _repo.GetByIdAsync(questionId);
            if (question == null || question.UserId != userId) throw new UnauthorizedAccessException("Not your question");
            var answer = await _answerRepo.GetByIdAsync(answerId);
            if (answer == null || answer.QuestionId != questionId) throw new Exception("Invalid answer");
            // Unaccept others
            var allAnswers = await _answerRepo.FindAsync(a => a.QuestionId == questionId);
            foreach (var a in allAnswers) a.IsAccepted = false;
            answer.IsAccepted = true;
            _answerRepo.Update(answer);
            await _answerRepo.SaveChangesAsync();
        }
    }
}