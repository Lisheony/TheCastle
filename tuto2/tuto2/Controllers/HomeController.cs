using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using tuto2.Models;

namespace tuto2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Liste()
        {
            List <string> Data = new List <string>()
                {
                "P-01",
                  "PC",
                 "8000$"
            };
            ViewData["data"] = "Bonjour viewData";
            ViewBag.Nom = "ASP.Net";
            TempData["Err"] = "Erreur";

            return View(Data);
        }

        private void list<T>()
        {
            throw new NotImplementedException();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
