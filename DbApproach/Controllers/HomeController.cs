using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DbApproach.Models;

namespace DbApproach.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly StudentDBContext context;

    public HomeController(ILogger<HomeController> logger,StudentDBContext context)
    {
        _logger = logger;
        this.context = context;
    }

    public IActionResult Index()
    {
        var data=context.Students.ToList();
        return View(data);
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
