using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TipCalculation.Models;

namespace TipCalculation.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        ViewBag.Tip = 0;
        return View();
    }

        [HttpPost]
    public IActionResult Index(TipModel model)
    {
        if (ModelState.IsValid)
        {
            ViewBag.Tip = model.CalculateTip();
        }
        else
        {
            ViewBag.FV = 0;
        }
        return View(model);
    }
   

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
