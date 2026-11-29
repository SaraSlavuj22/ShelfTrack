using Microsoft.AspNetCore.Mvc;

namespace ShelfTrack.Controllers;

/// HomeController - pocetna strana aplikacije
public class HomeController : Controller
{
    /// Index - prikazuje pocetnu stranu
    public IActionResult Index()
    {
        return View();
    }
}
