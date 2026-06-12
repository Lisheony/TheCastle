using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MytttonSchool.Models;
using MytttonSchool.Services;
using System.Diagnostics;
using System.IO;

namespace MytttonSchool.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public readonly IWebHostEnvironment _env;
        private readonly IImageService _imageService;

        public HomeController(ApplicationDbContext context,IWebHostEnvironment env, IImageService imageService)
        {
            _context = context;
            _env = env;
            _imageService = imageService;
        }
        public async Task<ActionResult> Index()
        {
            var etudts = await _context.tbEtu.ToListAsync();
            return View(etudts);
        }
        public bool existeNom(string n)
        {
            return _context.tbEtu.Any(e => e.nom == n);
        }

        [HttpGet]
        public IActionResult Create()
        {
            perso();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(EtudiantDto etu)
        {
            string StrImage = "";
            if(!ModelState.IsValid)
            {
                TempData["n"] = "Tout se passe bien";
                return View();
            }
            // Gestion de l'image (si fournie)
            if (etu.imgURL != null && etu.imgURL.Length > 0)
            {
                var validationError = _imageService.Validate(etu.imgURL);
                if (validationError != null)
                {
                    ModelState.AddModelError("imgURL", validationError);
                    return View(etu);
                }

                var save = await _imageService.SaveAsync(etu.imgURL);
                if (!save.Success)
                {
                    ModelState.AddModelError("imgURL", save.ErrorMessage ?? "Erreur lors de la sauvegarde de l'image");
                    return View(etu);
                }

                StrImage = save.Url;
            }

            // Créer et sauvegarder l'entité même si aucune image n'a été fournie
            var etude = new Etudiant()
            {
                Id = etu.Id,
                nom = etu.nom,
                prenom = etu.prenom,
                adresse = etu.adresse,
                imgURL = string.IsNullOrEmpty(StrImage) ? null : StrImage,
                dateAjout = etu.dateAjout
            };

            _context.tbEtu.Add(etude);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");

           // if (existeNom(etu.nom)) 
           // {
             //   TempData["n"] = "Nom existe déjà";
             //   return RedirectToAction(nameof(Index));
          //  }

           // _context.tbEtu.Add(etu);
           // await _context.SaveChangesAsync();
            //return View(_context.tbEtu.ToListAsync());
            //return RedirectToAction(nameof(Index));
        }


        //fonction

        public void perso()
        {
             ViewBag.EtudiantId = new SelectList(
                _context.tbEtu, "Id", "nom");
        }
        public async Task<IActionResult> Details(string id)
        {
            var etu = await _context.tbEtu.FindAsync(id);
            if (etu == null)
            {
                return NotFound();
            }
            return View(etu);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var etu = await _context.tbEtu.FindAsync(id);

            if (etu == null)
                return NotFound();

            // Mapping Entité -> DTO
            var dto = new EtudiantDto
            {
                Id = etu.Id,
                nom = etu.nom,
                prenom = etu.prenom,
                adresse = etu.adresse,
                // Ne pas mettre imgURL = etu.imgURL, car le DTO attend un IFormFile
                // On passe le chemin de l'image actuelle via ViewBag
                dateAjout = etu.dateAjout
            };

            // Transmettre le chemin de l'image existante à la vue (TempData attendu par la vue Edit)
            TempData["img"] = etu.imgURL;

            return View(dto); // On envoie le DTO, pas l'entité
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string id, Etudiant etudiant)
        {
            if (!ModelState.IsValid)
                return View(etudiant);

            var etu = await _context.tbEtu.FindAsync(id);
            if (etu == null)
                return NotFound();

            // Récupération du fichier uploadé (s'il existe)
            IFormFile? uploadedFile = Request.Form.Files["imgURL"];

            if (uploadedFile != null && uploadedFile.Length > 0)
            {
                var validationError = _imageService.Validate(uploadedFile);
                if (validationError != null)
                {
                    ModelState.AddModelError("imgURL", validationError);
                    return View(etudiant);
                }

                // Supprimer l'ancienne image si elle existe
                if (!string.IsNullOrEmpty(etu.imgURL))
                {
                    await _imageService.DeleteAsync(etu.imgURL);
                }

                var save = await _imageService.SaveAsync(uploadedFile);
                if (!save.Success)
                {
                    ModelState.AddModelError("imgURL", save.ErrorMessage ?? "Erreur lors de la sauvegarde de l'image");
                    return View(etudiant);
                }

                etu.imgURL = save.Url;
            }

            // Mise à jour des autres champs (sauf l'image si non modifiée)
            etu.nom = etudiant.nom;
            etu.prenom = etudiant.prenom;
            etu.adresse = etudiant.adresse;

            _context.tbEtu.Update(etu);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string id)
        {
            var etu = await _context.tbEtu.FindAsync(id);
            if (etu == null)
            {
                return NotFound();
            }
            string OldImageFullPath = Path.Combine(_env.WebRootPath);
            await Delete(OldImageFullPath);
            //System.IO.File.Delete(OldImageFullPath);

            _context.tbEtu.Remove(etu);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Inscription()
        {
            ViewData["Data"] = "bonjour viewData";
            ViewBag.Nom = "ASP";
            //TempData["Err"] = "Erreur";
            return View();
        }
        
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
