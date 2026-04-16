using BE100.Data;
using BE100.DTOs.Response;
using Microsoft.EntityFrameworkCore;

namespace BE100.Services.Question
{
    public class TopQuestionInCorrect
    {
        private readonly AppDbContext _context;
        public TopQuestionInCorrect(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<QuestionDto>> GetTop20IncorrectQuestions()
        {
            var topQuestionIds = await _context.ExamAnswer
                .Where(ea => !ea.is_correct)
                .GroupBy(ea => ea.question_id)
                .OrderByDescending(g => g.Count())
                .Take(20)
                .Select(g => g.Key)
                .ToListAsync();
            return await _context.Question
                .Where(q => topQuestionIds.Contains(q.id))
                .Include(q=>q.Answers)
                .Select(q=>new QuestionDto
                {
                    Id = q.id,
                    Content = q.content,
                    ImageUrl = q.image_url,
                    CategoryId = q.category_id,
                    Answers = q.Answers.Select(a=>new AnswerDto
                    {
                        Id = a.id,
                        Content = a.content,
                        IsCorrect = a.is_correct
                    }).ToList()
                }).ToListAsync();
        }


    }
}
