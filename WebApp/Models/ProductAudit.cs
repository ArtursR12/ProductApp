namespace WebApp.Models
{
    public class ProductAudit
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Action { get; set; } = default!;
        public string ChangedBy { get; set; } = default!;
        public DateTime ChangedAtUtc { get; set; }
        public string? BeforeJson { get; set; }
        public string? AfterJson { get; set; }
    }
}
