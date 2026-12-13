using Microsoft.EntityFrameworkCore;

namespace ProfessorManagement.Models
{
    public class ProfessorContext : DbContext
    {
        public ProfessorContext(DbContextOptions<ProfessorContext> options)
            : base(options)
        {
        }

        public DbSet<Professor> Professors { get; set; }
        public DbSet<Course> Courses { get; set; }
    }
}