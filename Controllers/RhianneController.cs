using ADETPairPortfolio.Services;
using Microsoft.AspNetCore.Mvc;

namespace ADETPairPortfolio.Controllers;

public class RhianneController : Controller
{
    private readonly IRhiannePortfolioService _service;

    public RhianneController(IRhiannePortfolioService service)
    {
        _service = service;
    }

    // GET: /Rhianne
    public IActionResult Index()
    {
        ViewData["Title"] = "Rhianne Joy A. Largo | Portfolio";
        return View(_service.GetProfile());
    }

    // GET: /Rhianne/Profile
    public IActionResult Profile()
    {
        ViewData["Title"] = "Profile | Rhianne Joy A. Largo";
        return View(_service.GetProfile());
    }
}
