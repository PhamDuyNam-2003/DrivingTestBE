using BE100.DTOs.Request;
using BE100.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BE100.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubmitExamController : ControllerBase
    {
        private readonly SubmitExamService _submitExamService;
        public SubmitExamController(SubmitExamService submitExamService)
        {
            _submitExamService = submitExamService;
        }
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitExam(SubmitExamRequest request)
        {
            var result = await _submitExamService.SubmitExam(request);
            return Ok(result);
        }
    }
}
