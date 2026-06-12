using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MytttonSchool.Controllers
{
    public class TutoController : Controller
    {
        // GET: TutoController
        public ActionResult Index()
        {
            return View();
        }

        // GET: TutoController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: TutoController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TutoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TutoController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TutoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TutoController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TutoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
