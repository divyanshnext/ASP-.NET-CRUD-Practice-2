using Microsoft.AspNetCore.Mvc;
using Practice_2.Data;
using Practice_2.DTO;
using Practice_2.Models;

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

        [HttpPost]
        public IActionResult Register(RegisterDto dto)
        {
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = dto.Password
            };

            _context.Users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }

    }
}
