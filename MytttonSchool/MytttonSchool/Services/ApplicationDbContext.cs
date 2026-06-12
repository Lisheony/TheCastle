using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using MytttonSchool.Models;

namespace MytttonSchool.Services
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions options) :base(options) { }

        public DbSet<Etudiant> tbEtu { get; set; }
    }
}
