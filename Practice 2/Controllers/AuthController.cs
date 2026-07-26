using Microsoft.AspNetCore.Mvc;
using Practice_2.Data;

namespace Practice_2.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context; //Underscore for _context is just a naming convention for private fields

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View();
        }


    }
}
