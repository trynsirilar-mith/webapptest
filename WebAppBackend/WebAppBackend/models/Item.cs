namespace WebAppBackend.models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; } 
        public string Status { get; set; } = "รออนุมัติ"; 
        public string? Reason { get; set; } 
    }
}
