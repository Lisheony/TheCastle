using FormulaireEtudiant.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FormulaireEtudiant.Services
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {}

        public DbSet<Etudiant> tbEtudiant { get; set; }
        public DbSet<Personne> tbPersonne { get; set; }

    }
}
