using Microsoft.AspNetCore.Mvc;
using CalendarWidgetDemo.Models;
using System;
using System.Collections.Generic;

namespace CalendarWidgetDemo.Controllers
{
    public class WidgetController : Controller
    {
        public IActionResult Calendar()
        {
            return View();
        }

        // API endpoint to provide events as JSON
        public JsonResult GetEvents()
        {
            var events = new List<CalendarEvent>
            {
                new CalendarEvent { Title = "Project Meeting", Start = DateTime.Now.AddDays(1) },
                new CalendarEvent { Title = "Conference", Start = DateTime.Now.AddDays(3), End = DateTime.Now.AddDays(4) },
                new CalendarEvent { Title = "Workshop", Start = DateTime.Now.AddDays(7) }
            };

            return Json(events);
        }
    }
}
