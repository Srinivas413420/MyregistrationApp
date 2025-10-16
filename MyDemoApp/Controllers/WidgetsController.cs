using Microsoft.AspNetCore.Mvc;
using System;

namespace MyWidgetsApp.Controllers
{
    public class WidgetsController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.CurrentTime = DateTime.Now.ToString("hh:mm:ss tt");
            ViewBag.CurrentDate = DateTime.Now.ToString("dddd, MMMM dd yyyy");
            return View();
        }
    }
}
