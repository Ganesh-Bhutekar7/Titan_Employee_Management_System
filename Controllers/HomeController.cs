using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EMS.Models;
using EMS.Data;
using Microsoft.Data.SqlClient;

namespace EMS.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AdoHelper _ado;

    public HomeController(ILogger<HomeController> logger, AdoHelper ado)
    {
        _logger = logger;
        _ado = ado;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult About() => View();

    public IActionResult Services() => View();

    public IActionResult Pricing() => View();

    public IActionResult Contact() => View();

    [HttpPost]
    public async Task<IActionResult> Contact(ContactMessage message)
    {
        if (ModelState.IsValid)
        {
            var parameters = new[]
            {
                new SqlParameter("@Name", message.Name),
                new SqlParameter("@Email", message.Email),
                new SqlParameter("@Subject", message.Subject),
                new SqlParameter("@Message", message.Message)
            };
            await _ado.ExecuteNonQueryAsync("sp_InsertContactMessage", parameters);
            ViewBag.Success = "Your message has been sent!";
            return View(message);
        }
        return View(message);
    }

    public IActionResult Security()
    {
        return View();
    }

    public IActionResult Analytics()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

}
