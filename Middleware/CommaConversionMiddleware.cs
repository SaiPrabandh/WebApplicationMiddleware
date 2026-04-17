using System.Runtime.CompilerServices;

namespace WebApplicationMiddleware.Middleware
{
    public static class CommaConversionMiddleware
    {
        public static string ToComma(this int value)
        {
            return value.ToString("N0");
        }
    }
}
