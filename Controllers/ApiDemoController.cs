using Microsoft.AspNetCore.Mvc;

namespace AspNetWeek5.Mvc.Controllers;

public class ApiDemoController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}