using Microsoft.AspNetCore.Mvc;

namespace FormulaireEtudiant.Controllers
{
    public class PersonneController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
