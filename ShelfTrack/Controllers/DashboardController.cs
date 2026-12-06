using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShelfTrack.Data;
using ShelfTrack.Models;

namespace ShelfTrack.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private AppDbContext db;

        public DashboardController(AppDbContext db)
        {
            this.db = db;
        }

        private int CurrentUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        private List<Loan> GetLoans()
        {
            int userId = CurrentUserId();
            return db.Loans
                .Include(l => l.BookCopy).ThenInclude(c => c.Book)
                .Include(l => l.Borrower)
                .Where(l => l.BookCopy.UserId == userId)
                .OrderBy(l => l.DueDate)
                .ToList();
        }

        public IActionResult Index()
        {
            int userId = CurrentUserId();
            DashboardViewModel model = new DashboardViewModel();

            List<BookCopy> copies = db.BookCopies.Where(c => c.UserId == userId).ToList();
            foreach (BookCopy copy in copies)
            {
                model.Total++;
                if (copy.Status == CopyStatus.Available)
                {
                    model.Available++;
                }
                if (copy.Status == CopyStatus.Lent)
                {
                    model.Lent++;
                }
            }

            List<Loan> loans = GetLoans();
            foreach (Loan loan in loans)
            {
                if (loan.IsOverdue())
                {
                    model.ActiveLoans.Add(loan);
                    model.Overdue++;
                }
            }
            foreach (Loan loan in loans)
            {
                if (loan.IsActive() && !loan.IsOverdue() && loan.DueDate != null)
                {
                    model.ActiveLoans.Add(loan);
                }
            }
            foreach (Loan loan in loans)
            {
                if (loan.IsActive() && loan.DueDate == null)
                {
                    model.ActiveLoans.Add(loan);
                }
            }

            List<Borrower> borrowers = db.Borrowers.Where(b => b.UserId == userId).ToList();
            foreach (Borrower borrower in borrowers)
            {
                int count = 0;
                foreach (Loan loan in loans)
                {
                    if (loan.BorrowerId == borrower.Id)
                    {
                        count++;
                    }
                }
                if (count > model.TopBorrowerLoans)
                {
                    model.TopBorrowerLoans = count;
                    model.TopBorrower = borrower.FullName();
                }
            }

            return View(model);
        }

        public IActionResult BookHistory(int id)
        {
            int userId = CurrentUserId();
            BookCopy copy = db.BookCopies.Include(c => c.Book).FirstOrDefault(c => c.Id == id && c.UserId == userId);
            if (copy == null)
            {
                return NotFound();
            }

            List<Loan> history = new List<Loan>();
            foreach (Loan loan in GetLoans())
            {
                if (loan.BookCopyId == id)
                {
                    history.Add(loan);
                }
            }

            ViewBag.Heading = "Istorija pozajmica: " + copy.Book.Title;
            ViewBag.ShowBook = false;
            return View("History", history);
        }

        public IActionResult BorrowerHistory(int id)
        {
            int userId = CurrentUserId();
            Borrower borrower = db.Borrowers.FirstOrDefault(b => b.Id == id && b.UserId == userId);
            if (borrower == null)
            {
                return NotFound();
            }

            List<Loan> history = new List<Loan>();
            foreach (Loan loan in GetLoans())
            {
                if (loan.BorrowerId == id)
                {
                    history.Add(loan);
                }
            }

            ViewBag.Heading = "Istorija pozajmica: " + borrower.FullName();
            ViewBag.ShowBook = true;
            return View("History", history);
        }
    }
}
