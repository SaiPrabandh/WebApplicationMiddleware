using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplicationMiddleware.Middleware;
using WebApplicationMiddleware.Models;

namespace WebApplicationMiddleware.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        //public IActionResult Index()
        //{
        //    var result = 10.ToCurrency("USD") +"\n"+ 10.ToCurrency("INR");
        //    return Content(result);
        //}

        //public IActionResult Index()
        //{
        //    var result = 1000.ToComma() + "\n" + 1000000.ToComma();
        //    return Content(result);
        //}

        //public IActionResult Index()
        //{
        //    var result = DateTime.Now.ToDateTimeFormat("MM-yyyy");
        //    return Content(result);
        //}

        public IActionResult Index()
        { 
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
