using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShelfTrack.Data;
using ShelfTrack.Models;
using static ShelfTrack.Models.Enums;

namespace ShelfTrack.Controllers
{
    /// CollectionController - kolekcija knjiga: pregled, pretraga, dodavanje i izmena
    [Authorize]
    public class CollectionController : Controller
    {
        private readonly AppDbContext db;

        public CollectionController(AppDbContext db)
        {
            this.db = db;
        }

        /// CurrentUserId - id prijavljenog korisnika iz kolacica
        private int CurrentUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        /// Index - prikazuje kolekciju sa pretragom po naslovu/autoru i filterom po statusu
        public IActionResult Index(string search, string status)
        {
            int userId = CurrentUserId();
            List<BookCopy> copies = db.BookCopies
                .Include(c => c.Book)
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Book.Title)
                .ToList();

            List<BookCopy> result = new List<BookCopy>();
            foreach (BookCopy copy in copies)
            {
                if (!string.IsNullOrWhiteSpace(search))
                {
                    string text = search.Trim().ToLower();
                    bool inTitle = copy.Book.Title.ToLower().Contains(text);
                    bool inAuthor = copy.Book.Author.ToLower().Contains(text);
                    if (!inTitle && !inAuthor)
                    {
                        continue;
                    }
                }
                if (!string.IsNullOrEmpty(status) && copy.Status.ToString() != status)
                {
                    continue;
                }
                result.Add(copy);
            }

            ViewBag.Search = search;
            ViewBag.Status = status;
            return View(result);
        }

        /// Add - prikazuje formu za dodavanje knjige
        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Books = db.Books.OrderBy(b => b.Title).ToList();
            return View();
        }

        /// Add - dodaje knjigu iz kataloga ili rucnim unosom
        [HttpPost]
        public IActionResult Add(int? bookId, string title, string author, string isbn,
                                 string location, BookCondition condition, bool isRead, string notes)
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

                string cleanIsbn = CleanIsbn(isbn);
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

            bool alreadyOwned = db.BookCopies.Any(c => c.UserId == userId && c.BookId == book.Id);
            if (alreadyOwned)
            {
                return AddError("Knjiga \"" + book.Title + "\" je već u vašoj kolekciji.");
            }

            BookCopy copy = new BookCopy();
            copy.UserId = userId;
            copy.BookId = book.Id;
            copy.Status = CopyStatus.Available;
            copy.Condition = condition;
            copy.Location = EmptyToNull(location);
            copy.IsRead = isRead;
            copy.Notes = EmptyToNull(notes);
            copy.AddedAt = DateTime.UtcNow;

            db.BookCopies.Add(copy);
            db.SaveChanges();

            TempData["Success"] = "Knjiga \"" + book.Title + "\" je dodata u kolekciju.";
            return RedirectToAction("Index");
        }

        /// Edit - prikazuje formu za izmenu primerka
        [HttpGet]
        public IActionResult Edit(int id)
        {
            BookCopy copy = FindOwn(id);
            if (copy == null)
            {
                return NotFound();
            }
            return View(copy);
        }

        /// Edit - cuva lokaciju, stanje, procitanost, napomenu i oznaku izgubljena
        [HttpPost]
        public IActionResult Edit(int id, string location, BookCondition condition, bool isRead, string notes, bool isLost)
        {
            BookCopy copy = FindOwn(id);
            if (copy == null)
            {
                return NotFound();
            }

            copy.Location = EmptyToNull(location);
            copy.Condition = condition;
            copy.IsRead = isRead;
            copy.Notes = EmptyToNull(notes);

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

        /// AddError - vraca formu za dodavanje sa porukom o gresci
        private IActionResult AddError(string message)
        {
            ViewBag.Error = message;
            ViewBag.Books = db.Books.OrderBy(b => b.Title).ToList();
            return View("Add");
        }

        /// FindOwn - pronalazi primerak samo ako pripada prijavljenom korisniku
        private BookCopy FindOwn(int id)
        {
            int userId = CurrentUserId();
            return db.BookCopies.Include(c => c.Book).FirstOrDefault(c => c.Id == id && c.UserId == userId);
        }

        /// CleanIsbn - uklanja crtice i razmake; vraca null ako nije tacno 13 cifara
        private string CleanIsbn(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                return null;
            }
            string digits = "";
            foreach (char c in isbn)
            {
                if (char.IsDigit(c))
                {
                    digits = digits + c;
                }
                else if (c != '-' && c != ' ')
                {
                    return null;
                }
            }
            if (digits.Length != 13)
            {
                return null;
            }
            return digits;
        }

        /// EmptyToNull - prazan tekst cuva kao null
        private string EmptyToNull(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }
            return text.Trim();
        }
    }
}