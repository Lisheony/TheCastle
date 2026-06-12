using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace MytttonSchool.Models
{
    public class Etudiant
    {
        [Key]
        [MaxLength(50)]
        public string Id { get; set; } = DateTime.Now.ToString("yyyymmddhhmmssff");

        [MaxLength(50)]
        public string nom { get; set; } = "";
        [MaxLength(100)]
        public string prenom { get; set; } = "";

        [MaxLength(100)]
        public string adresse { get; set; } = "";

        [MaxLength(100)]
        public string? imgURL { get; set; }

        public DateTime dateAjout { get; set; } = DateTime.Now;
    }
}
