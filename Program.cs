using System.Diagnostics;
using System.Security.Cryptography;
using WebApplicationMiddleware.Middleware;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}














//practicing run,use,map

//app.Use(async (context, next) =>
//{
//    if (context.Request.Path == "/stop")
//    {
//        await context.Response.WriteAsync("Stopped");
//        return;
//    }
//    await context.Response.WriteAsync("M1 start\n");
//    await next();
//    await context.Response.WriteAsync("M1 end\n");
//});
//app.Use(async (context, next) =>
//{
//    await context.Response.WriteAsync("M2 started\n");
//    await next();
//    await context.Response.WriteAsync("M2 ended\n");
//});
//app.Run(async context =>
//{
//    await context.Response.WriteAsync("Run\n");
//});


//logging using middleware

//app.Use(async (context, next) =>
//{
//    await context.Response.WriteAsync($"Request: {context.Request.Path}\n");
//    await next();
//    await context.Response.WriteAsync($"Response: {context.Response.StatusCode}\n");
//});
//app.Run(async context =>
//{
//    await context.Response.WriteAsync("Run\n");
//});


// timing
//app.Use(async (context, next) =>
//{
//    var stopWatch = Stopwatch.StartNew();
//    await next();
//    stopWatch.Stop();
//    await context.Response.WriteAsync($"Request took {stopWatch.ElapsedMilliseconds} ms");
//});
//app.Run(async context =>
//{
//    await Task.Delay(500);
//    await context.Response.WriteAsync("Run\n");
//});


//app.Use(async (context, next) =>
//{
//    var stopWatch = Stopwatch.StartNew();
//    await next();
//    stopWatch.Stop();
//    await context.Response.WriteAsync($"Request took {stopWatch.ElapsedMilliseconds} ms");
//});
//app.Run(async context =>
//{
//    await Task.Delay(500);
//    await context.Response.WriteAsync("Run\n");
//});


// custom middleware practice using class

// app.UseMiddleware<LoggingMiddleware>();


//custom middleware practice using method

// app.UseLogging();



app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();