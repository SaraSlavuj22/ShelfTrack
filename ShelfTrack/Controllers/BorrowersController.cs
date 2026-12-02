using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShelfTrack.Data;
using ShelfTrack.Models;
using ShelfTrack.Services;

namespace ShelfTrack.Controllers
{
    /// BorrowersController - lista, dodavanje, izmena i brisanje pozajmljivaca
    [Authorize]
    public class BorrowersController : Controller
    {
        private readonly AppDbContext db;

        public BorrowersController(AppDbContext db)
        {
            this.db = db;
        }

        /// CurrentUserId - id prijavljenog korisnika iz kolacica
        private int CurrentUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        /// Index - prikazuje pozajmljivace prijavljenog korisnika
        public IActionResult Index()
        {
            int userId = CurrentUserId();
            List<Borrower> borrowers = db.Borrowers
                .Where(b => b.UserId == userId)
                .OrderBy(b => b.FirstName)
                .ThenBy(b => b.LastName)
                .ToList();
            return View(borrowers);
        }

        /// Create - prikazuje praznu formu
        [HttpGet]
        public IActionResult Create()
        {
            return View("Form", new Borrower());
        }

        /// Create - cuva novog pozajmljivaca
        [HttpPost]
        public IActionResult Create(Borrower form)
        {
            string error = BorrowerRules.Validate(form.FirstName, form.Phone, form.Email);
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

        /// Edit - prikazuje formu sa postojecim podacima
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Borrower borrower = FindOwn(id);
            if (borrower == null)
            {
                return NotFound();
            }
            return View("Form", borrower);
        }

        /// Edit - cuva izmene
        [HttpPost]
        public IActionResult Edit(int id, Borrower form)
        {
            Borrower borrower = FindOwn(id);
            if (borrower == null)
            {
                return NotFound();
            }

            string error = BorrowerRules.Validate(form.FirstName, form.Phone, form.Email);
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

        /// Delete - brise pozajmljivaca ako nema aktivnu pozajmicu
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Borrower borrower = FindOwn(id);
            if (borrower == null)
            {
                return NotFound();
            }

            bool hasActiveLoan = db.Loans.Any(l => l.BorrowerId == id && l.ReturnedOn == null);
            if (hasActiveLoan)
            {
                TempData["Error"] = borrower.FullName() + " ima aktivnu pozajmicu i ne moze da se obrise.";
                return RedirectToAction("Index");
            }

            db.Borrowers.Remove(borrower);
            db.SaveChanges();

            TempData["Success"] = "Pozajmljivac je obrisan.";
            return RedirectToAction("Index");
        }

        /// FindOwn - pronalazi pozajmljivaca samo ako pripada prijavljenom korisniku
        private Borrower FindOwn(int id)
        {
            int userId = CurrentUserId();
            return db.Borrowers.FirstOrDefault(b => b.Id == id && b.UserId == userId);
        }

        /// CopyFields - prepisuje podatke iz forme; prazna polja postaju null
        private void CopyFields(Borrower from, Borrower to)
        {
            to.FirstName = from.FirstName.Trim();
            to.LastName = from.LastName == null ? "" : from.LastName.Trim();
            to.Phone = string.IsNullOrWhiteSpace(from.Phone) ? null : from.Phone.Trim();
            to.Email = string.IsNullOrWhiteSpace(from.Email) ? null : from.Email.Trim().ToLower();
            to.Note = string.IsNullOrWhiteSpace(from.Note) ? null : from.Note.Trim();
        }
    }
}