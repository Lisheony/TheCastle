using Microsoft.AspNetCore.Mvc;
using MytttonSchool.Models;

namespace MytttonSchool.Controllers
{
    public class EtudiantController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult create(EtudiantDto etudiantDto)
        {
            if (!ModelState.IsValid)
            {
                return View("Index");
            }
            return View("Index");
        }

    }
}
