namespace WebApplicationMiddleware.Middleware
{
    public static class DateTimeFormatterMiddleware
    {
        public static string ToDateTimeFormat(this DateTime date, string str)
        {
            return date.ToString(str);
        }
    }
}
