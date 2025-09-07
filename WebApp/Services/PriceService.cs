namespace WebApp.Services
{
    public class PriceService : IPriceService
    {
        public decimal CalcTotalWithVat(int q, decimal p, decimal vat)
            => Math.Round(q * p * (1 + vat), 2, MidpointRounding.AwayFromZero);
    }
}
