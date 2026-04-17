using System.Runtime.CompilerServices;

namespace WebApplicationMiddleware.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext ctx)
        {
            await ctx.Response.WriteAsync($"Path: {ctx.Request.Path} \n HTTP Method : {ctx.Request.Method}");
            await _next(ctx);
            await ctx.Response.WriteAsync($"Response Status Code: {ctx.Response.StatusCode}");
        }
    }

    public static class LoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LoggingMiddleware>();
        }
    }
}
