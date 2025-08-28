using CostomerWebSite.Models;
using CostomerWebSite.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;
using System.Text.Json;

namespace CostomerWebSite.Controllers
{
	public class HomeController : Controller
	{
		NorthwindContext _context;
		IMemoryCache _cache;

		private readonly ILogger<HomeController> _logger;
	
		public HomeController(ILogger<HomeController> logger,NorthwindContext context, IMemoryCache cache)
		{
			_logger = logger;
			_context = context;
			_cache = cache;
		}

		public IActionResult Index()
		{
			//新ViewBag寫法
			ViewBag.CustomerCountry = new SelectList(_context.Customers.Select(c => c.Country).Distinct());
			//舊ViewData寫法
			//ViewData["CustomerCountry"] = new SelectList(_context.Customers.Select(c => c.Country).Distinct());
			ViewBag.Script = $"alert('客戶人數:{_context.Customers.Count()}')";
			HttpContext.Session.SetString("SessionKey", "SessionValue");
			//設定Cache
			MemoryCacheEntryOptions cacheOptions = new MemoryCacheEntryOptions();
			cacheOptions.SetSlidingExpiration(TimeSpan.FromDays(1));
			cacheOptions.SetPriority(CacheItemPriority.Normal);
			_cache.Set<string>("CacheKey", "Cachevalue");
			//設定Cookie
			CookieOptions cookieOptions = new CookieOptions();
			cookieOptions.Expires = DateTime.Now.AddYears(30);//最長效期400天
			cookieOptions.HttpOnly = true;
			cookieOptions.Secure = true;
			Response.Cookies.Append("CookieKey", "CookieValue",cookieOptions);
			return View();
		}

		public IActionResult Privacy()
		{
			string? sessionValue = HttpContext.Session.GetString("SessionKey");
			if (sessionValue != null)
			{

			}
			string? cacheValue = _cache.Get<string>("CacheKey");
			if (cacheValue != null)
			{

			}
			string? CookieValue = Request.Cookies["CookieKey"];	
			if (CookieValue != null)
			{
			}
			return View();
		}

		public IActionResult Customers()
		{
			//return View(_context.Customers);
			//NorthwindContext contest = new NorthwindContext();
			//return View(contest.Customers); //回傳IEnumerable
			return View();
		}

		//GET/Home/Contact
		[HttpGet]
		//生畫面
		public IActionResult Contact()
		{
			return View();
		}

		//POST/Home/Contact
		//收submit
		[HttpPost]
		//防偽標籤
		[ValidateAntiForgeryToken]
		public IActionResult Contact([Bind("Name,Email")]ContactViewModel cvm)
		{
			if (ModelState.IsValid)//server端驗證通過
			{
				//TempData比ViewBag或ViewData多一個請求生命週期
				TempData["Message"] = "成功";
				return RedirectToAction("Index","Home");
			}
			return View(cvm);
		}


		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}
	}
}
