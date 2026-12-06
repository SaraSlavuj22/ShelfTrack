using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShelfTrack.Data;
using ShelfTrack.Models;

namespace ShelfTrack.Controllers
{
    public class AuthController : Controller
    {
        private AppDbContext db;
        private PasswordHasher<User> hasher = new PasswordHasher<User>();

        public AuthController(AppDbContext db)
        {
            this.db = db;
        }

        private bool IsValidPassword(string password)
        {
            if (password == null || password.Length < 8)
            {
                return false;
            }
            foreach (char c in password)
            {
                if (char.IsDigit(c))
                {
                    return true;
                }
            }
            return false;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string username, string email, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Sva polja su obavezna.";
                return View();
            }
            if (!IsValidPassword(password))
            {
                ViewBag.Error = "Lozinka mora imati bar 8 karaktera i bar jednu cifru.";
                return View();
            }
            if (password != confirmPassword)
            {
                ViewBag.Error = "Lozinke se ne poklapaju.";
                return View();
            }

            email = email.Trim().ToLower();
            if (db.Users.Any(u => u.Email == email))
            {
                ViewBag.Error = "Korisnik sa tim email-om vec postoji.";
                return View();
            }

            User user = new User();
            user.Username = username.Trim();
            user.Email = email;
            user.Role = "User";
            user.PasswordHash = hasher.HashPassword(user, password);
            db.Users.Add(user);
            db.SaveChanges();

            TempData["Success"] = "Registracija uspesna. Prijavite se.";
            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Unesite email i lozinku.";
                return View();
            }

            email = email.Trim().ToLower();
            User user = db.Users.FromSql($"SELECT * FROM Users WHERE Email = {email}").FirstOrDefault();
            if (user == null || hasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "Pogresan email ili lozinka.";
                return View();
            }

            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, user.Username));
            claims.Add(new Claim(ClaimTypes.Role, user.Role));
            ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.SignInAsync(new ClaimsPrincipal(identity)).Wait();

            TempData["Success"] = "Dobrodosli, " + user.Username + "!";
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync().Wait();
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        public IActionResult ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            User user = db.Users.Find(userId);

            if (currentPassword == null || hasher.VerifyHashedPassword(user, user.PasswordHash, currentPassword) == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "Trenutna lozinka nije ispravna.";
                return View();
            }
            if (!IsValidPassword(newPassword))
            {
                ViewBag.Error = "Nova lozinka mora imati bar 8 karaktera i bar jednu cifru.";
                return View();
            }
            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Nove lozinke se ne poklapaju.";
                return View();
            }

            user.PasswordHash = hasher.HashPassword(user, newPassword);
            db.SaveChanges();

            TempData["Success"] = "Lozinka je uspesno promenjena.";
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
