using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShelfTrack.Data;
using ShelfTrack.Models;

namespace ShelfTrack.Controllers
{
    [Authorize]
    public class BorrowersController : Controller
    {
        private AppDbContext db;

        public BorrowersController(AppDbContext db)
        {
            this.db = db;
        }

        private int CurrentUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        public IActionResult Index()
        {
            int userId = CurrentUserId();
            List<Borrower> borrowers = db.Borrowers.Where(b => b.UserId == userId).OrderBy(b => b.FirstName).ToList();
            return View(borrowers);
        }

        public IActionResult Create()
        {
            return View("Form", new Borrower());
        }

        [HttpPost]
        public IActionResult Create(Borrower form)
        {
            string error = Validate(form);
            if (error != null)
            {
                ViewBag.Error = error;
                return View("Form", form);
            }

            Borrower borrower = new Borrower();
            borrower.UserId = CurrentUserId();
            CopyFields(form, borrower);
            db.Borrowers.Add(borrower);
            db.SaveChanges();

            TempData["Success"] = "Pozajmljivac " + borrower.FullName() + " je dodat.";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Borrower borrower = FindOwn(id);
            if (borrower == null)
            {
                return NotFound();
            }
            return View("Form", borrower);
        }

        [HttpPost]
        public IActionResult Edit(int id, Borrower form)
        {
            Borrower borrower = FindOwn(id);
            if (borrower == null)
            {
                return NotFound();
            }

            string error = Validate(form);
            if (error != null)
            {
                ViewBag.Error = error;
                form.Id = id;
                return View("Form", form);
            }

            CopyFields(form, borrower);
            db.SaveChanges();

            TempData["Success"] = "Izmene su sacuvane.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            Borrower borrower = FindOwn(id);
            if (borrower == null)
            {
                return NotFound();
            }

            if (db.Loans.Any(l => l.BorrowerId == id && l.ReturnedOn == null))
            {
                TempData["Error"] = borrower.FullName() + " ima aktivnu pozajmicu i ne moze da se obrise.";
                return RedirectToAction("Index");
            }

            db.Borrowers.Remove(borrower);
            db.SaveChanges();

            TempData["Success"] = "Pozajmljivac je obrisan.";
            return RedirectToAction("Index");
        }

        private string Validate(Borrower form)
        {
            bool hasPhone = !string.IsNullOrWhiteSpace(form.Phone);
            bool hasEmail = !string.IsNullOrWhiteSpace(form.Email);

            if (string.IsNullOrWhiteSpace(form.FirstName))
            {
                return "Ime je obavezno.";
            }
            if (!hasPhone && !hasEmail)
            {
                return "Unesite bar telefon ili email.";
            }
            if (hasPhone && !IsValidPhone(form.Phone))
            {
                return "Telefon nije u ispravnom formatu.";
            }
            if (hasEmail && !IsValidEmail(form.Email))
            {
                return "Email nije u ispravnom formatu.";
            }
            return null;
        }

        private bool IsValidPhone(string phone)
        {
            int digits = 0;
            foreach (char c in phone.Trim())
            {
                if (char.IsDigit(c))
                {
                    digits++;
                }
                else if (c != ' ' && c != '+' && c != '-' && c != '/')
                {
                    return false;
                }
            }
            return digits >= 6;
        }

        private bool IsValidEmail(string email)
        {
            email = email.Trim();
            int at = email.IndexOf('@');
            int dot = email.LastIndexOf('.');
            if (at <= 0 || at != email.LastIndexOf('@') || email.Contains(" "))
            {
                return false;
            }
            return dot > at + 1 && dot < email.Length - 1;
        }

        private Borrower FindOwn(int id)
        {
            int userId = CurrentUserId();
            return db.Borrowers.FirstOrDefault(b => b.Id == id && b.UserId == userId);
        }

        private void CopyFields(Borrower from, Borrower to)
        {
            to.FirstName = from.FirstName.Trim();
            to.LastName = "";
            to.Phone = null;
            to.Email = null;
            to.Note = null;

            if (!string.IsNullOrWhiteSpace(from.LastName))
            {
                to.LastName = from.LastName.Trim();
            }
            if (!string.IsNullOrWhiteSpace(from.Phone))
            {
                to.Phone = from.Phone.Trim();
            }
            if (!string.IsNullOrWhiteSpace(from.Email))
            {
                to.Email = from.Email.Trim().ToLower();
            }
            if (!string.IsNullOrWhiteSpace(from.Note))
            {
                to.Note = from.Note.Trim();
            }
        }
    }
}
