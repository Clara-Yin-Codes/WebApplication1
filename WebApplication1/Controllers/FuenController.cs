using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
	public class FuenController : Controller
	{
		public IActionResult Index()  //Action函式
		{
			return View();  //預設抓取Views/Fuen/Index.cshtml(預設方法名為Index)
		}
	}
}
