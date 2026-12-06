using Microsoft.AspNetCore.Mvc;

namespace ShelfTrack.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
