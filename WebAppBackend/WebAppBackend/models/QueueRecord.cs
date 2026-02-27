namespace WebAppBackend.models
{
    public class QueueRecord
    {
        public int Id { get; set; }
        public string Letter { get; set; } = "A";
        public int Number { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
