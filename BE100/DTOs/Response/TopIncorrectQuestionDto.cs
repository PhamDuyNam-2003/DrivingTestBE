namespace BE100.DTOs.Response
{
    public class TopIncorrectQuestionDto
    {
        public int QuestionId { get; set; }
        public string Content { get; set; }
        public int TotalWrong { get; set; }
    }
}
