using Microsoft.AspNetCore.Mvc;
using ShelfTrack.Data;
using ShelfTrack.Models;

namespace ShelfTrack.Controllers;

/// HomeController - pocetna strana aplikacije
public class HomeController : Controller
{


    private readonly AppDbContext db;


    public HomeController(AppDbContext db)
    {
        this.db = db;
    }



    /// Index - prikazuje pocetnu stranu
    public IActionResult Index()
    {

        List<Book> books = db.Books.OrderBy(b => b.Title).ToList();
        return View(books);

    }
}
