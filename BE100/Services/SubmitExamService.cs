using BE100.Data;
using BE100.DTOs.Request;
using BE100.DTOs.Response;
using BE100.Entities;
using BE100.Entities.Enum;
using Microsoft.EntityFrameworkCore;

namespace BE100.Services
{
    public class SubmitExamService
    {
        private readonly AppDbContext _context;
        public SubmitExamService(AppDbContext context)
        {
            _context = context;

        }
        public async Task<SubmitExamResultDto> SubmitExam(SubmitExamRequest request)
        {
            int totalCorrect = 0;
            bool hasDangerousWrong = false;

            foreach (var item in request.Answer)
            {
                var correctAnswer = await _context.Answer
                    .Where(a => a.question_id == item.QuestionId && a.is_correct)
                    .FirstOrDefaultAsync();
                bool isCorrect = correctAnswer != null
                    && correctAnswer.id == item.SelectedAnswerId;
                if (isCorrect) {

                    totalCorrect++;

                }
                var questionDangerous = await _context.Question
                                    .FirstOrDefaultAsync(q => q.id == item.QuestionId);
                if (!isCorrect && questionDangerous.question_type == QuestionType.Liet)
                {
                    hasDangerousWrong = true;
                }

                var examAnswer = new ExamAnswer
                {
                    exam_history_id = request.ExamHistoryId,
                    question_id = item.QuestionId,
                    answer_id = item.SelectedAnswerId,
                    is_correct = isCorrect
                };
                _context.ExamAnswer.Add(examAnswer);
            }

            await _context.SaveChangesAsync();
            bool isPassed = totalCorrect >= 21 && !hasDangerousWrong;
            return new SubmitExamResultDto
            {
                TotalCorrect = totalCorrect,
                TotalWrong = request.Answer.Count - totalCorrect,
                IsPassed = isPassed,
                HasDangerousWrong = hasDangerousWrong
            };
        }
    }

}
