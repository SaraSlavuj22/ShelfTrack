using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShelfTrack.Data;
using ShelfTrack.Models;
using static ShelfTrack.Models.Enums;

namespace ShelfTrack.Controllers
{
    /// DashboardController - kontrolna tabla i istorija pozajmica
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext db;

        public DashboardController(AppDbContext db)
        {
            this.db = db;
        }

        /// CurrentUserId - id prijavljenog korisnika iz kolacica
        private int CurrentUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        /// UserLoans - sve pozajmice prijavljenog korisnika sa knjigom i pozajmljivacem
        private List<Loan> UserLoans()
        {
            int userId = CurrentUserId();
            return db.Loans
                .Include(l => l.BookCopy).ThenInclude(c => c.Book)
                .Include(l => l.Borrower)
                .Where(l => l.BookCopy.UserId == userId)
                .ToList();
        }

        /// Index - brojaci, najcesci pozajmljivac i aktivne pozajmice (zakasnele prve)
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

            List<Loan> loans = UserLoans();
            Dictionary<int, int> loansPerBorrower = new Dictionary<int, int>();
            List<Loan> overdue = new List<Loan>();
            List<Loan> onTime = new List<Loan>();

            foreach (Loan loan in loans)
            {
                if (loansPerBorrower.ContainsKey(loan.BorrowerId))
                {
                    loansPerBorrower[loan.BorrowerId]++;
                }
                else
                {
                    loansPerBorrower[loan.BorrowerId] = 1;
                }

                if (loan.IsOverdue())
                {
                    overdue.Add(loan);
                }
                else if (loan.IsActive())
                {
                    onTime.Add(loan);
                }
            }

            model.Overdue = overdue.Count;
            model.ActiveLoans.AddRange(overdue.OrderBy(l => l.DueDate));
            model.ActiveLoans.AddRange(onTime.OrderBy(l => l.DueDate == null).ThenBy(l => l.DueDate));

            int topId = 0;
            int topCount = 0;
            foreach (KeyValuePair<int, int> pair in loansPerBorrower)
            {
                if (pair.Value > topCount)
                {
                    topId = pair.Key;
                    topCount = pair.Value;
                }
            }
            if (topCount > 0)
            {
                foreach (Loan loan in loans)
                {
                    if (loan.BorrowerId == topId)
                    {
                        model.TopBorrower = loan.Borrower.FullName();
                        model.TopBorrowerLoans = topCount;
                        break;
                    }
                }
            }

            return View(model);
        }

        /// BookHistory - istorija pozajmica jednog primerka knjige
        public IActionResult BookHistory(int id)
        {
            int userId = CurrentUserId();
            BookCopy copy = db.BookCopies.Include(c => c.Book).FirstOrDefault(c => c.Id == id && c.UserId == userId);
            if (copy == null)
            {
                return NotFound();
            }

            List<Loan> history = new List<Loan>();
            foreach (Loan loan in UserLoans())
            {
                if (loan.BookCopyId == id)
                {
                    history.Add(loan);
                }
            }

            ViewBag.Heading = "Istorija pozajmica: " + copy.Book.Title;
            ViewBag.ShowBook = false;
            return View("History", history.OrderByDescending(l => l.LentOn).ToList());
        }

        /// BorrowerHistory - istorija pozajmica jednog pozajmljivaca
        public IActionResult BorrowerHistory(int id)
        {
            int userId = CurrentUserId();
            Borrower borrower = db.Borrowers.FirstOrDefault(b => b.Id == id && b.UserId == userId);
            if (borrower == null)
            {
                return NotFound();
            }

            List<Loan> history = new List<Loan>();
            foreach (Loan loan in UserLoans())
            {
                if (loan.BorrowerId == id)
                {
                    history.Add(loan);
                }
            }

            ViewBag.Heading = "Istorija pozajmica: " + borrower.FullName();
            ViewBag.ShowBook = true;
            return View("History", history.OrderByDescending(l => l.LentOn).ToList());
        }
    }
}