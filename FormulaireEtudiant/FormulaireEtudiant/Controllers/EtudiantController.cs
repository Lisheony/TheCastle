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

        public EtudiantController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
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
                string dossier = Path.Combine(_env.WebRootPath, "images", "profile");
                if (!Directory.Exists(dossier))
                    Directory.CreateDirectory(dossier);

                string fileName = DateTime.Now.ToString("yyyymmddhhmmssfff") + Path.GetExtension(uploadedFile.FileName);
                string chemin = Path.Combine(dossier, fileName);
                using (var stream = new FileStream(chemin, FileMode.Create))
                {
                    await uploadedFile.CopyToAsync(stream);
                }

                personne.ImageUrl = "/images/profile/" + fileName;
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
                string dossier = Path.Combine(_env.WebRootPath, "images", "profile");
                if (!Directory.Exists(dossier))
                    Directory.CreateDirectory(dossier);

                // Supprimer ancienne image si existe
                if (!string.IsNullOrEmpty(etu.Personne?.ImageUrl))
                {
                    string oldImageFullPath = Path.Combine(_env.WebRootPath, etu.Personne.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldImageFullPath))
                        System.IO.File.Delete(oldImageFullPath);
                }

                string fileName = DateTime.Now.ToString("yyyymmddhhmmssfff") + Path.GetExtension(uploadedFile.FileName);
                string chemin = Path.Combine(dossier, fileName);
                using (var stream = new FileStream(chemin, FileMode.Create))
                {
                    await uploadedFile.CopyToAsync(stream);
                }

                etu.Personne.ImageUrl = "/images/profile/" + fileName;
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
                        string oldImageFullPath = Path.Combine(_env.WebRootPath, personne.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImageFullPath))
                            System.IO.File.Delete(oldImageFullPath);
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
