using System.Diagnostics;
using Meleh.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Meleh.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {

            ViewData["text"] = "Лабораторная работа № 2";

            var listData = new List<ListDemo>
            {
                new ListDemo { Id = 1, Name = "Item 1" },
                new ListDemo { Id = 2, Name = "Item 2" },
                new ListDemo { Id = 3, Name = "Item 3" },
                new ListDemo { Id = 4, Name = "Item 4" }
            };

            var data = new SelectList(listData, "Id", "Name");

            return View(data);
        }

        [Authorize(Policy ="admin")]
        public IActionResult ProtectedPage()
        {
            return View();
        }


    }

    public class ListDemo
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}