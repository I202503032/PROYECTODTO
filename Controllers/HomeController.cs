using Microsoft.AspNetCore.Mvc;

namespace TiendaWeb.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
