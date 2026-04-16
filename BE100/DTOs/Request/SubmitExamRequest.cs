
namespace BE100.DTOs.Request
{
    public class SubmitExamRequest
    {
        public int ExamHistoryId { get; set; }
        public List<SubmitAnswerDto> Answer { get; set; }
    }
}
