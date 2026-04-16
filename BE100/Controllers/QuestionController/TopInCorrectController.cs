using BE100.Services.Question;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BE100.Controllers.QuestionController
{
    [Route("api/[controller]")]
    [ApiController]
    public class TopInCorrectController : ControllerBase
    {
        private readonly TopQuestionInCorrect _service;

        public TopInCorrectController(TopQuestionInCorrect service)
        {
            _service = service;
        }

        [HttpGet("topIncorrect")]
        public async Task<IActionResult> GetTopIncorrectQuestions()
        {
         
            var topIncorrectQuestions = await _service.GetTop20IncorrectQuestions();
            return Ok(topIncorrectQuestions);
        }
    }
}
