using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShelfTrack.Data;
using ShelfTrack.Models;
using ShelfTrack.Services;

namespace ShelfTrack.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private AppDbContext db;

        public AdminController(AppDbContext db)
        {
            this.db = db;
        }

        public IActionResult Index()
        {
            ViewBag.UsedBookIds = db.BookCopies.Select(c => c.BookId).ToList();
            ViewBag.Users = db.Users.OrderBy(u => u.Username).ToList();
            ViewBag.CurrentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            List<Book> books = db.Books.OrderBy(b => b.Title).ToList();
            return View(books);
        }

        public IActionResult BookForm(int id)
        {
            Book book = new Book();
            if (id != 0)
            {
                book = db.Books.Find(id);
                if (book == null)
                {
                    return NotFound();
                }
            }
            return View(book);
        }

        [HttpPost]
        public IActionResult SaveBook(int id, string title, string author, string isbn13, int? publishedYear)
        {
            Book book = new Book();
            if (id != 0)
            {
                book = db.Books.Find(id);
                if (book == null)
                {
                    return NotFound();
                }
            }

            book.Title = title;
            book.Author = author;
            book.Isbn13 = isbn13;
            book.PublishedYear = publishedYear;

            string cleanIsbn = Helpers.CleanIsbn(isbn13);
            string error = null;
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
            {
                error = "Naslov i autor su obavezni.";
            }
            else if (!string.IsNullOrWhiteSpace(isbn13) && cleanIsbn == null)
            {
                error = "ISBN mora imati tačno 13 cifara.";
            }
            else if (cleanIsbn != null && db.Books.Any(b => b.Isbn13 == cleanIsbn && b.Id != id))
            {
                error = "Knjiga sa tim ISBN-om već postoji.";
            }

            if (error != null)
            {
                ViewBag.Error = error;
                return View("BookForm", book);
            }

            book.Isbn13 = cleanIsbn;
            if (id == 0)
            {
                db.Books.Add(book);
            }
            db.SaveChanges();

            TempData["Success"] = "Knjiga \"" + book.Title + "\" je sačuvana.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteBook(int id)
        {
            Book book = db.Books.Find(id);
            if (book == null)
            {
                return NotFound();
            }
            if (db.BookCopies.Any(c => c.BookId == id))
            {
                TempData["Error"] = "Knjiga \"" + book.Title + "\" je u nečijoj kolekciji i ne može da se obriše.";
                return RedirectToAction("Index");
            }

            db.Books.Remove(book);
            db.SaveChanges();

            TempData["Success"] = "Knjiga \"" + book.Title + "\" je obrisana.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            if (id == currentUserId)
            {
                TempData["Error"] = "Ne možete obrisati sopstveni nalog.";
                return RedirectToAction("Index");
            }

            User user = db.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            db.Users.Remove(user);
            db.SaveChanges();

            TempData["Success"] = "Korisnik " + user.Username + " je obrisan.";
            return RedirectToAction("Index");
        }
    }
}
