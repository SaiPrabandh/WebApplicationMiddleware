
namespace WebApplicationMiddleware.Middleware
{
    public static class ConversionDollars
    {
        public static string ToCurrency(this int value,string currency)
        {
                return $"{value} {currency}";   
        }
    }
}
