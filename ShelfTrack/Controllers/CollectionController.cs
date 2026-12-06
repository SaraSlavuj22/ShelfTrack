using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShelfTrack.Data;
using ShelfTrack.Models;
using ShelfTrack.Services;

namespace ShelfTrack.Controllers
{
    [Authorize]
    public class CollectionController : Controller
    {
        private AppDbContext db;

        public CollectionController(AppDbContext db)
        {
            this.db = db;
        }

        private int CurrentUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        public IActionResult Index(string search, string status)
        {
            int userId = CurrentUserId();
            List<BookCopy> copies = db.BookCopies.Include(c => c.Book).Where(c => c.UserId == userId).OrderBy(c => c.Book.Title).ToList();

            List<BookCopy> result = new List<BookCopy>();
            foreach (BookCopy copy in copies)
            {
                bool matchesSearch = true;
                bool matchesStatus = true;

                if (!string.IsNullOrWhiteSpace(search))
                {
                    string text = search.Trim().ToLower();
                    matchesSearch = copy.Book.Title.ToLower().Contains(text) || copy.Book.Author.ToLower().Contains(text);
                }
                if (!string.IsNullOrEmpty(status))
                {
                    matchesStatus = copy.Status.ToString() == status;
                }

                if (matchesSearch && matchesStatus)
                {
                    result.Add(copy);
                }
            }

            ViewBag.Search = search;
            ViewBag.Status = status;
            return View(result);
        }

        public IActionResult Add()
        {
            ViewBag.Books = db.Books.OrderBy(b => b.Title).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Add(int? bookId, string title, string author, string isbn, string location, BookCondition condition, bool isRead, string notes)
        {
            int userId = CurrentUserId();
            Book book = null;

            if (bookId != null)
            {
                book = db.Books.Find(bookId.Value);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
                {
                    return AddError("Izaberite knjigu iz kataloga ili unesite naslov i autora.");
                }

                string cleanIsbn = Helpers.CleanIsbn(isbn);
                if (!string.IsNullOrWhiteSpace(isbn) && cleanIsbn == null)
                {
                    return AddError("ISBN mora imati tačno 13 cifara.");
                }

                if (cleanIsbn != null)
                {
                    book = db.Books.FirstOrDefault(b => b.Isbn13 == cleanIsbn);
                }
                if (book == null)
                {
                    string t = title.Trim().ToLower();
                    string a = author.Trim().ToLower();
                    book = db.Books.FirstOrDefault(b => b.Title.ToLower() == t && b.Author.ToLower() == a);
                }
                if (book == null)
                {
                    book = new Book();
                    book.Title = title.Trim();
                    book.Author = author.Trim();
                    book.Isbn13 = cleanIsbn;
                    db.Books.Add(book);
                    db.SaveChanges();
                }
            }

            if (book == null)
            {
                return AddError("Izabrana knjiga ne postoji.");
            }
            if (db.BookCopies.Any(c => c.UserId == userId && c.BookId == book.Id))
            {
                return AddError("Knjiga \"" + book.Title + "\" je već u vašoj kolekciji.");
            }

            BookCopy copy = new BookCopy();
            copy.UserId = userId;
            copy.BookId = book.Id;
            copy.Status = CopyStatus.Available;
            copy.Condition = condition;
            copy.Location = location;
            copy.IsRead = isRead;
            copy.Notes = notes;
            db.BookCopies.Add(copy);
            db.SaveChanges();

            TempData["Success"] = "Knjiga \"" + book.Title + "\" je dodata u kolekciju.";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            BookCopy copy = FindOwn(id);
            if (copy == null)
            {
                return NotFound();
            }
            return View(copy);
        }

        [HttpPost]
        public IActionResult Edit(int id, string location, BookCondition condition, bool isRead, string notes, bool isLost)
        {
            BookCopy copy = FindOwn(id);
            if (copy == null)
            {
                return NotFound();
            }

            copy.Location = location;
            copy.Condition = condition;
            copy.IsRead = isRead;
            copy.Notes = notes;

            if (copy.Status != CopyStatus.Lent)
            {
                if (isLost)
                {
                    copy.Status = CopyStatus.Lost;
                }
                else
                {
                    copy.Status = CopyStatus.Available;
                }
            }
            db.SaveChanges();

            TempData["Success"] = "Izmene su sačuvane.";
            return RedirectToAction("Index");
        }

        private IActionResult AddError(string message)
        {
            ViewBag.Error = message;
            ViewBag.Books = db.Books.OrderBy(b => b.Title).ToList();
            return View("Add");
        }

        private BookCopy FindOwn(int id)
        {
            int userId = CurrentUserId();
            return db.BookCopies.Include(c => c.Book).FirstOrDefault(c => c.Id == id && c.UserId == userId);
        }
    }
}
