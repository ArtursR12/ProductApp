namespace WebApp.ViewModels
{
    public class ProductVm
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalWithVat { get; set; }
    }
}
