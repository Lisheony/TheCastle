using FormulaireEtudiant.Models;
using FormulaireEtudiant.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace FormulaireEtudiant.Controllers
{
    public class EtudiantController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IImageService _imageService;

        public EtudiantController(ApplicationDbContext context, IWebHostEnvironment env, IImageService imageService)
        {
            _context = context;
            _env = env;
            _imageService = imageService;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _context.tbEtudiant.Include(e => e.Personne).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create()
        {
            // Lire les champs du formulaire (vue actuelle poste Nom, Prenom, Sexe, etc.)
            var nom = Request.Form["Nom"].ToString();
            var prenom = Request.Form["Prenom"].ToString();
            var sexe = Request.Form["Sexe"].ToString();
            var discipline = Request.Form["Discipline"].ToString();

            var personne = new Personne
            {
                nom = nom,
                prenom = prenom,
                sexe = sexe
            };

            // Si un fichier d'image est uploadé, le sauvegarder (nom attendu "ImageUrl")
            IFormFile? uploadedFile = Request.Form.Files["ImageUrl"];
            if (uploadedFile != null && uploadedFile.Length > 0)
            {
                var validationError = _imageService.Validate(uploadedFile);
                if (validationError != null)
                {
                    TempData["er"] = validationError;
                    return RedirectToAction("Index");
                }

                var save = await _imageService.SaveAsync(uploadedFile);
                if (!save.Success)
                {
                    TempData["er"] = save.ErrorMessage ?? "Erreur lors de la sauvegarde de l'image";
                    return RedirectToAction("Index");
                }

                personne.ImageUrl = save.Url;
            }

            _context.tbPersonne.Add(personne);
            await _context.SaveChangesAsync();

            var etudiant = new Etudiant
            {
                discipline = string.IsNullOrWhiteSpace(discipline) ? "" : discipline,
                IdPersonne = personne.IdPersonne
            };

            _context.tbEtudiant.Add(etudiant);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Inscription reussie";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var etu = await _context.tbEtudiant.Include(e => e.Personne).FirstOrDefaultAsync(e => e.Id == id);
            if (etu == null)
                return NotFound();

            TempData["img"] = etu.Personne?.ImageUrl;
            return View(etu);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Etudiant model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                TempData["img"] = model.Personne?.ImageUrl;
                return View(model);
            }

            var etu = await _context.tbEtudiant.Include(e => e.Personne).FirstOrDefaultAsync(e => e.Id == id);
            if (etu == null)
                return NotFound();

            var nom = Request.Form["nom"].ToString();
            var prenom = Request.Form["prenom"].ToString();
            var sexe = Request.Form["sexe"].ToString();

            IFormFile? uploadedFile = Request.Form.Files["ImageUrl"];
            if (uploadedFile != null && uploadedFile.Length > 0)
            {
                var validationError = _imageService.Validate(uploadedFile);
                if (validationError != null)
                {
                    TempData["er"] = validationError;
                    TempData["img"] = etu.Personne?.ImageUrl;
                    return View(model);
                }

                // Supprimer l'ancienne image si elle existe
                if (!string.IsNullOrEmpty(etu.Personne?.ImageUrl))
                {
                    await _imageService.DeleteAsync(etu.Personne.ImageUrl);
                }

                var save = await _imageService.SaveAsync(uploadedFile);
                if (!save.Success)
                {
                    TempData["er"] = save.ErrorMessage ?? "Erreur lors de la sauvegarde de l'image";
                    TempData["img"] = etu.Personne?.ImageUrl;
                    return View(model);
                }

                etu.Personne.ImageUrl = save.Url;
            }

            if (!string.IsNullOrEmpty(nom)) etu.Personne.nom = nom;
            if (!string.IsNullOrEmpty(prenom)) etu.Personne.prenom = prenom;
            if (!string.IsNullOrEmpty(sexe)) etu.Personne.sexe = sexe;

            etu.discipline = model.discipline;

            _context.tbPersonne.Update(etu.Personne);
            _context.tbEtudiant.Update(etu);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Modification reussie";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var etu = await _context.tbEtudiant.Include(e => e.Personne).FirstOrDefaultAsync(e => e.Id == id);
            if (etu == null)
                return NotFound();

            var personne = etu.Personne;

            _context.tbEtudiant.Remove(etu);

            // Si la personne n'a plus d'autres étudiants, supprimer la personne et son image
            if (personne != null)
            {
                var count = await _context.tbEtudiant.CountAsync(e => e.IdPersonne == personne.IdPersonne);
                if (count <= 1)
                {
                    // supprimer image
                    if (!string.IsNullOrEmpty(personne.ImageUrl))
                    {
                        await _imageService.DeleteAsync(personne.ImageUrl);
                    }

                    _context.tbPersonne.Remove(personne);
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Suppression reussie";
            return RedirectToAction("Index");
        }
    }
}
