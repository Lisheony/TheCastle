using FormulaireEtudiant.Models;
using FormulaireEtudiant.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using System.IO;

namespace FormulaireEtudiant.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IImageService _imageService;

        public HomeController(ApplicationDbContext context, IWebHostEnvironment env, IImageService imageService)
        {
            _context = context;
            _env = env;
            _imageService = imageService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.PersonneId = new SelectList(_context.tbPersonne, "IdPersonne", "nom");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Personne personne)
        {
            string strImage = "";
            if (!ModelState.IsValid)
            {
                TempData["er"] = "Tout bagay pa byen pase";
                ViewBag.PersonneId = new SelectList(_context.tbPersonne, "IdPersonne", "nom");
                return View(personne);
            }

            // Récupération du fichier uploadé (si présent)
            IFormFile? uploadedFile = Request.Form.Files["ImageUrl"];
            if (uploadedFile != null && uploadedFile.Length > 0)
            {
                var validationError = _imageService.Validate(uploadedFile);
                if (validationError != null)
                {
                    ModelState.AddModelError("ImageUrl", validationError);
                    ViewBag.PersonneId = new SelectList(_context.tbPersonne, "IdPersonne", "nom");
                    return View(personne);
                }

                var save = await _imageService.SaveAsync(uploadedFile);
                if (!save.Success)
                {
                    ModelState.AddModelError("ImageUrl", save.ErrorMessage ?? "Erreur lors de la sauvegarde de l'image");
                    ViewBag.PersonneId = new SelectList(_context.tbPersonne, "IdPersonne", "nom");
                    return View(personne);
                }

                personne.ImageUrl = save.Url;
            }

            _context.tbPersonne.Add(personne);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Inscription reussi";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var personne = await _context.tbPersonne.FindAsync(id);
            if (personne == null)
                return NotFound();

            // Passer l'image actuelle à la vue via TempData
            TempData["img"] = personne.ImageUrl;
            return View(personne);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Personne model)
        {
            if (id != model.IdPersonne)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                TempData["er"] = "Données invalides";
                TempData["img"] = model.ImageUrl;
                return View(model);
            }

            var personne = await _context.tbPersonne.FindAsync(id);
            if (personne == null)
                return NotFound();

            // Récupération du fichier uploadé (s'il existe)
            IFormFile? uploadedFile = Request.Form.Files["ImageUrl"];

            if (uploadedFile != null && uploadedFile.Length > 0)
            {
                var validationError = _imageService.Validate(uploadedFile);
                if (validationError != null)
                {
                    ModelState.AddModelError("ImageUrl", validationError);
                    TempData["img"] = model.ImageUrl;
                    return View(model);
                }

                // Supprimer l'ancienne image si elle existe
                if (!string.IsNullOrEmpty(personne.ImageUrl))
                {
                    await _imageService.DeleteAsync(personne.ImageUrl);
                }

                var save = await _imageService.SaveAsync(uploadedFile);
                if (!save.Success)
                {
                    ModelState.AddModelError("ImageUrl", save.ErrorMessage ?? "Erreur lors de la sauvegarde de l'image");
                    TempData["img"] = model.ImageUrl;
                    return View(model);
                }

                personne.ImageUrl = save.Url;
            }

            // Mettre à jour les autres champs (si l'image n'est pas modifiée, elle reste)
            personne.nom = model.nom;
            personne.prenom = model.prenom;
            personne.sexe = model.sexe;

            _context.tbPersonne.Update(personne);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Modification reussie";
            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
