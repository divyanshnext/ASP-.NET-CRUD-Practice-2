using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Practice_2.Data;
using Practice_2.DTO;
using Practice_2.Models;
using System.Security.Claims;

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
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var existingUser = _context.Users.FirstOrDefault(x => x.Email == dto.Email);

            if (existingUser != null)
            {
                return Content("Email already exists");
            }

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
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == dto.Email && x.Password == dto.Password);
            if(user == null)
            {
                return Content("Email ID or Password is incorrect");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var identity = new ClaimsIdentity(claims, "myCookieAuth");

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MyCookieAuth", principal);

            return RedirectToAction("Index", "Dashboard");

        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction("Login", "Auth");
        }
    }
}
