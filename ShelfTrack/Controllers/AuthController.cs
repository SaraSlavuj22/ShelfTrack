using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ShelfTrack.Data;
using ShelfTrack.Models;
using System.Security.Claims;

namespace ShelfTrack.Controllers
{
    public class AuthController : Controller
    {

        private readonly AppDbContext db;
        private readonly IPasswordHasher<User> hasher;

        public AuthController(AppDbContext db, IPasswordHasher<User> hasher)
        {
            this.db = db;
            this.hasher = hasher;
        }
        public IActionResult Index()
        {
            return View();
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
  
            return RedirectToAction("Index", "Home");
        }


        /// Register - cuva novog korisnika
        [HttpPost]
        public IActionResult Register(string username, string email, string password, string confirmPassword)
        {

            /* Example for the class 
              
                  ViewBag.Error = "Korisnik sa tim email-om vec postoji.";
                 db.Users.Add(user);
                 db.SaveChanges();
                 TempData["Message"] = "Registracija uspesna. Prijavite se.";

            */
            return RedirectToAction("Login");
        }

        /// Register - prikazuje formu za registraciju
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).Wait();
            return RedirectToAction("Index", "Home");
        }

    }
}
