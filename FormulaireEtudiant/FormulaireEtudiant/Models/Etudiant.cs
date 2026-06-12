using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FormulaireEtudiant.Models
{
    public class Etudiant
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La discipline est obligatoire.")]
        [MaxLength(100)]
        public string discipline { get; set; }

        // Clé étrangère
        [Required(ErrorMessage = "La référence à la personne est obligatoire.")]
        public int IdPersonne { get; set; }

        // Navigation
        [ForeignKey("IdPersonne")]
        public virtual Personne Personne { get; set; }
    }
}

