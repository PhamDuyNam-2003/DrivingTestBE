using BE100.Services.Question;
using Microsoft.AspNetCore.Mvc;

namespace BE100.Controllers.QuestionController
{
    [ApiController]
    [Route("api/question")]
    public class QuestionNotCorrectController : ControllerBase
    {
        private readonly ListQuestionCompletedNotCorrect _listQuestionNotCorrect;
        public QuestionNotCorrectController(ListQuestionCompletedNotCorrect listQuestionNotCorrect)
        {
            _listQuestionNotCorrect = listQuestionNotCorrect;
        }
        [HttpGet("notCorrrect/userId")]
       // GET /api/question/notCorrect/5
        public async Task<IActionResult> GetQuestionNotCorrect(int userId) {
            var questions = await _listQuestionNotCorrect.GetQuestionsCompletedNotCorrect(userId);
            return Ok(questions);
        }
    }
}
