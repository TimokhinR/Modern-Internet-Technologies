using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EcoMonitor.Models;
using EcoMonitor.Core1.Models;
using EcoMonitor.Core1.Interfaces;
using EcoMonitor.Models.Configurations;

namespace EcoMonitor.Controllers;

public class HomeController : Controller
{
    private readonly IEcoMonitorRepository _repository;
    private readonly EcoMonitorConfiguration _configuration;

    public HomeController(
        IEcoMonitorRepository repository,
        EcoMonitorConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
    }

    public IActionResult Index()
    {
        ViewBag.UserCount =
            _repository.ReadAll<ApplicationUser>().Count();

        ViewBag.ApplicationName =
            _configuration.ApplicationName;

        ViewBag.RefreshInterval =
            _configuration.MonitoringSettings.RefreshInterval;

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