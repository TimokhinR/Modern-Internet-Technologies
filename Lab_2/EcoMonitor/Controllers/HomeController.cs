using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EcoMonitor.Models;
using EcoMonitor.Core1.Models;
using EcoMonitor.Core1.Interfaces;

namespace EcoMonitor.Controllers;

public class HomeController : Controller
{
    private readonly IEcoMonitorRepository _repository;

    public HomeController(IEcoMonitorRepository repository)
    {
        _repository = repository;
    }

    public IActionResult Index()
    {
        var count = _repository.ReadAll<ApplicationUser>().Count();

        ViewBag.UserCount = count;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }
}
