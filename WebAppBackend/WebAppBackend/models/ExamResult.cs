namespace WebAppBackend.models
{
    public class ExamResult
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty; 
        public int Score { get; set; } 
        public int TotalQuestions { get; set; } 
        public DateTime ExamDate { get; set; } = DateTime.Now;
    }
}
