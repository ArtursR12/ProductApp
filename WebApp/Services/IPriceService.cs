namespace WebApp.Services
{
    public interface IPriceService
    {
        decimal CalcTotalWithVat(int quantity, decimal pricePerItem, decimal vatRate);
    }
}
