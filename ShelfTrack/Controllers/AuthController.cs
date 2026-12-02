using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ShelfTrack.Data;
using ShelfTrack.Models;

namespace ShelfTrack.Controllers
{
    /// AuthController - registracija, prijava, odjava i promena lozinke
    public class AuthController : Controller
    {
        private readonly AppDbContext db;
        private readonly IPasswordHasher<User> hasher;

        public AuthController(AppDbContext db, IPasswordHasher<User> hasher)
        {
            this.db = db;
            this.hasher = hasher;
        }

        /// IsValidPassword - lozinka mora imati bar 8 karaktera i bar jednu cifru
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

        /// Register - prikazuje formu za registraciju
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        /// Register - cuva novog korisnika
        [HttpPost]
        public IActionResult Register(string username, string email, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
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
            user.CreatedAt = DateTime.UtcNow;
            user.PasswordHash = hasher.HashPassword(user, password);

            db.Users.Add(user);
            db.SaveChanges();

            TempData["Success"] = "Registracija uspesna. Prijavite se.";
            return RedirectToAction("Login");
        }

        /// Login - prikazuje formu za prijavu
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        /// Login - proverava email i lozinku i prijavljuje korisnika
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Unesite email i lozinku.";
                return View();
            }

            email = email.Trim().ToLower();
            User user = db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null || hasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "Pogresan email ili lozinka.";
                return View();
            }

            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, user.Username));
            claims.Add(new Claim(ClaimTypes.Email, user.Email));
            claims.Add(new Claim(ClaimTypes.Role, user.Role));

            ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity)).Wait();

            TempData["Success"] = "Dobrodosli, " + user.Username + "!";
            return RedirectToAction("Index", "Home");
        }

        /// Logout - odjavljuje korisnika
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).Wait();
            return RedirectToAction("Index", "Home");
        }

        /// ChangePassword - prikazuje formu za promenu lozinke
        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        /// ChangePassword - proverava trenutnu lozinku i cuva novu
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
            return RedirectToAction("Index", "Home");
        }
    }
}