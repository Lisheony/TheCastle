using System.ComponentModel.DataAnnotations;

namespace FormulaireEtudiant.Models
{
    public class Personne
    {
            [Key]
            public int IdPersonne { get; set; }

            [Required(ErrorMessage = "Le nom est obligatoire.")]
            [StringLength(50, MinimumLength = 2, ErrorMessage = "Le nom doit avoir entre 2 et 50 caractères.")]
            [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ' -]+$", ErrorMessage = "Le nom contient des caractères invalides.")]
            public string nom { get; set; }

            [Required(ErrorMessage = "Le prénom est obligatoire.")]
            [StringLength(50, MinimumLength = 2, ErrorMessage = "Le prenom doit avoir entre 2 et 50 caractères.")]
            [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ' -]+$", ErrorMessage = "Le prenom contient des caractères invalides.")]
        public string prenom { get; set; }

            [Required(ErrorMessage = "Le sexe est obligatoire.")]
            [StringLength(1)]
            public string sexe { get; set; }

            [DataType(DataType.ImageUrl)]
            public string? ImageUrl { get; set; }
            
            // Relation 1-N avec Etudiant
            public virtual ICollection<Etudiant> Etudiants { get; set; } = new List<Etudiant>();
        }
    
}
