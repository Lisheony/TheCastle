using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace FormulaireEtudiant.Models
{
    public class PersonneDto
    {
        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Le nom doit avoir entre 2 et 50 caractères.")]
        [Display(Name = "Votre nom")]
        public string nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Le prénom doit avoir entre 2 et 50 caractères.")]
        public string prenom { get; set; } = string.Empty;

        [StringLength(1)]
        public string sexe { get; set; } = string.Empty;

        public IFormFile? ImageUrl { get; set; }
    }
}
