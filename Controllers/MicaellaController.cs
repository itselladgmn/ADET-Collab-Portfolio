using ADETPairPortfolio.Services;
using Microsoft.AspNetCore.Mvc;

namespace ADETPairPortfolio.Controllers;

public class MicaellaController : Controller
{
    private readonly IMicaellaPortfolioService _service;

    public MicaellaController(IMicaellaPortfolioService service)
    {
        _service = service;
    }

    // GET: /Micaella
    public IActionResult Index()
    {
        var model = _service.GetPortfolio();
        ViewData["Title"] = model.PageTitle;
        return View(model);
    }
}
