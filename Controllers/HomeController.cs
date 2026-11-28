using Microsoft.AspNetCore.Mvc;

namespace ADETPairPortfolio.Controllers;

public class HomeController : Controller
{
    // GET: /  (landing page linking to both portfolios)
    public IActionResult Index()
    {
        ViewData["Title"] = "ADET Pair Portfolio";
        return View();
    }

    // GET: /Home/Error
    public IActionResult Error()
    {
        return View();
    }
}
