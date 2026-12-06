using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShelfTrack.Data;
using ShelfTrack.Models;

namespace ShelfTrack.Controllers
{
    [Authorize]
    public class LoansController : Controller
    {
        private AppDbContext db;

        public LoansController(AppDbContext db)
        {
            this.db = db;
        }

        private int CurrentUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        public IActionResult Lend(int id)
        {
            BookCopy copy = FindOwnCopy(id);
            if (copy == null)
            {
                return NotFound();
            }
            if (copy.Status != CopyStatus.Available)
            {
                TempData["Error"] = "Knjiga \"" + copy.Book.Title + "\" trenutno ne može da se pozajmi.";
                return RedirectToAction("Index", "Collection");
            }

            ViewBag.DueDate = DateTime.Today.AddDays(14).ToString("yyyy-MM-dd");
            ViewBag.Borrowers = GetBorrowers();
            return View(copy);
        }

        [HttpPost]
        public IActionResult Lend(int id, int borrowerId, DateTime? dueDate, string note)
        {
            BookCopy copy = FindOwnCopy(id);
            if (copy == null)
            {
                return NotFound();
            }

            int userId = CurrentUserId();
            Borrower borrower = db.Borrowers.FirstOrDefault(b => b.Id == borrowerId && b.UserId == userId);

            string error = null;
            if (copy.Status == CopyStatus.Lent)
            {
                error = "Knjiga je već pozajmljena.";
            }
            else if (copy.Status == CopyStatus.Lost)
            {
                error = "Izgubljena knjiga ne može da se pozajmi.";
            }
            else if (borrower == null)
            {
                error = "Izaberite pozajmljivača.";
            }
            else if (dueDate != null && dueDate.Value < DateTime.Today)
            {
                error = "Rok za vraćanje ne može biti u prošlosti.";
            }

            if (error != null)
            {
                ViewBag.Error = error;
                ViewBag.BorrowerId = borrowerId;
                ViewBag.DueDate = "";
                if (dueDate != null)
                {
                    ViewBag.DueDate = dueDate.Value.ToString("yyyy-MM-dd");
                }
                ViewBag.Note = note;
                ViewBag.Borrowers = GetBorrowers();
                return View(copy);
            }

            Loan loan = new Loan();
            loan.BookCopyId = copy.Id;
            loan.BorrowerId = borrower.Id;
            loan.LentOn = DateTime.Today;
            loan.DueDate = dueDate;
            loan.Note = note;
            db.Loans.Add(loan);
            copy.Status = CopyStatus.Lent;
            db.SaveChanges();

            TempData["Success"] = "Knjiga \"" + copy.Book.Title + "\" je pozajmljena: " + borrower.FullName() + ".";
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        public IActionResult Return(int id, string returnTo)
        {
            BookCopy copy = FindOwnCopy(id);
            if (copy == null)
            {
                return NotFound();
            }

            Loan loan = db.Loans.FirstOrDefault(l => l.BookCopyId == id && l.ReturnedOn == null);
            if (loan == null)
            {
                TempData["Error"] = "Knjiga trenutno nije pozajmljena.";
            }
            else
            {
                loan.ReturnedOn = DateTime.Today;
                copy.Status = CopyStatus.Available;
                db.SaveChanges();
                TempData["Success"] = "Knjiga \"" + copy.Book.Title + "\" je vraćena.";
            }

            if (returnTo == "Collection")
            {
                return RedirectToAction("Index", "Collection");
            }
            return RedirectToAction("Index", "Dashboard");
        }

        private BookCopy FindOwnCopy(int id)
        {
            int userId = CurrentUserId();
            return db.BookCopies.Include(c => c.Book).FirstOrDefault(c => c.Id == id && c.UserId == userId);
        }

        private List<Borrower> GetBorrowers()
        {
            int userId = CurrentUserId();
            return db.Borrowers.Where(b => b.UserId == userId).OrderBy(b => b.FirstName).ToList();
        }
    }
}
