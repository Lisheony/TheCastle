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

        public HomeController(ApplicationDbContext context,IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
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
                string dossier = Path.Combine(_env.WebRootPath, "images", "profile");
                if (!Directory.Exists(dossier))
                {
                    Directory.CreateDirectory(dossier);
                }

                string fileName = DateTime.Now.ToString("yyyymmddhhmmssfff") + Path.GetExtension(etu.imgURL.FileName);
                string chemin = Path.Combine(dossier, fileName);
                using (var stream = new FileStream(chemin, FileMode.Create))
                {
                    await etu.imgURL.CopyToAsync(stream);
                }
                StrImage = "/images/profile/" + fileName;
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
                // Dossier de stockage (uniformisé en /images/profile)
                string dossier = Path.Combine(_env.WebRootPath, "images", "profile");
                if (!Directory.Exists(dossier))
                    Directory.CreateDirectory(dossier);

                // Supprimer l'ancienne image si elle existe
                if (!string.IsNullOrEmpty(etu.imgURL))
                {
                    string oldImageFullPath = Path.Combine(_env.WebRootPath, etu.imgURL.TrimStart('/'));
                    if (System.IO.File.Exists(oldImageFullPath))
                        System.IO.File.Delete(oldImageFullPath);
                }

                // Générer un nom unique
                string fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(uploadedFile.FileName);
                string chemin = Path.Combine(dossier, fileName);

                using (var stream = new FileStream(chemin, FileMode.Create))
                {
                    await uploadedFile.CopyToAsync(stream);   // Note : stream en minuscule
                }

                // Mise à jour du chemin dans l'entité
                etu.imgURL = "/images/profile/" + fileName;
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
