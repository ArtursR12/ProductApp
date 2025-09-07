using WebApp.Services;

namespace WebApp.Tests
{
    public class PriceServiceTests
    {
        [Theory]
        [InlineData(1, 100.00, 0.21, 121.00)]
        [InlineData(5, 19.99, 0.21, 120.94)]
        [InlineData(0, 9.99, 0.21, 0.00)]

        public void CalcTotalWithVat_Works(int qty, decimal price, decimal vat, decimal expected)
        {
            var svc = new PriceService();
            var total = svc.CalcTotalWithVat(qty, price, vat);
            Assert.Equal(expected, total);
        }
    }
}
