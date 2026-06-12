using System.ComponentModel.DataAnnotations;

namespace MytttonSchool.Models
{
    public class EtudiantDto
    {
   
        public string Id { get; set; } = DateTime.Now.ToString("yyyymmddhhmmssff");

        [MaxLength(50)]
        [Required(ErrorMessage ="Nom Obligatoire")]
        [StringLength(40,MinimumLength =2,ErrorMessage ="Nom incorect")]
        [Display(Name = "Nom de l'etudiant")]
        public string nom { get; set; } = "";

        [Required(ErrorMessage = "Prenom Obligatoire")]
        [StringLength(40, MinimumLength = 2, ErrorMessage = "Prenom incorect")]
        [Display(Name = "Prenom de l'etudiant")]
        public string prenom { get; set; } = "";

        [MaxLength(100)]
        public string adresse { get; set; } = "";
        
        public IFormFile? imgURL { get; set; }

        public string codeEtudiant { get; set; } = "";

        public DateTime dateAjout { get; set; } = DateTime.Now;

    }
}
