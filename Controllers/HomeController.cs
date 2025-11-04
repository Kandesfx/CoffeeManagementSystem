using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QuanLyCaPheMVC.Models;
using QuanLyCaPheMVC.Helpers;

namespace QuanLyCaPheMVC.Controllers;

public class HomeController : BaseController
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        // Redirect đến trang sản phẩm
        return RedirectToAction("Index", "SanPham");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
