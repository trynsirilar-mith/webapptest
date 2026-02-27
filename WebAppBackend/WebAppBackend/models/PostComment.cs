namespace WebAppBackend.models
{
    public class PostComment
    {
        public int Id { get; set; }
        public string UserName { get; set; } = "Blend 285";
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
