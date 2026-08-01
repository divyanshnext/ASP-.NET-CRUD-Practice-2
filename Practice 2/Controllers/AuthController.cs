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
            _context = context; // Constructor dependency injection to get the instance of AppDbContext
        }

        public IActionResult Register() // this is a Get Action
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterDto dto) // this is a Post Action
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

        public IActionResult Login() // this is a Get Action
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == dto.Email && x.Password == dto.Password);
            if(user == null)
            {
                return Content("Email ID or Password is incorrect");
            }
            return RedirectToAction("Index", "Dashboard");

        }
    }
}
