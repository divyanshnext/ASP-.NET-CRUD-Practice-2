using Microsoft.AspNetCore.Mvc;

namespace Practice_2.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
}
