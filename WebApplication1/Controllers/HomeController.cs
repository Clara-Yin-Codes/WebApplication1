using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // GET HOME/Index(URI包含動詞)
        [HttpGet]
        public IActionResult Index()
        {
            return View();//Index.cshtml
		}

		//POST HOME/Index(URI包含動詞)動詞改成POST所以會用到這個Action
		[HttpPost]
        public IActionResult Index(string name)
        {
            // Process the name or perform some action
            //ViewBag.Message = $"Hello, {name}!";
            return View(); // Return the same view with a message
		}

		public IActionResult Privacy()
        {
            //int x = 0;
            //int y = 10;
            //int z = y / x; // This will cause a divide by zero exception
			return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
