namespace BE100.DTOs.Response
{
    public class SubmitExamResultDto
    {
        public int TotalCorrect { get; set; }
        public int TotalWrong { get; set; }
        public bool IsPassed { get; set; }
        public bool HasDangerousWrong { get; set; }
    }
}
