using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace midterm_part_2_aballinger1.Models
{
    public class DBContext : DbContext
    {
        public DBContext() { }
        public DBContext(DbContextOptions<DBContext> options) : base(options) { }
        public DBContext(DbContextOptions options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("DataSource=gradebook.db")
                         .LogTo(Console.WriteLine, LogLevel.Information);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seeding students
            modelBuilder.Entity<Student>().HasData(
                new Student { StudentId = 1, FirstName = "John", LastName = "Doe", GPA = "3.5" },
                new Student { StudentId = 2, FirstName = "Jane", LastName = "Smith", GPA = "3.2" },
                new Student { StudentId = 3, FirstName = "Bill", LastName = "Johnson", GPA = "3.8" },
                new Student { StudentId = 4, FirstName = "Mary", LastName = "Jones", GPA = "3.6" }
            );

            // Seeding courses
            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 1, Name = "Math 101" },
                new Course { CourseId = 2, Name = "History 101" }
            );

            // Seeding enrollments
            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment { EnrollmentId = 1, CourseId = 1, StudentId = 1 },
                new Enrollment { EnrollmentId = 2, CourseId = 1, StudentId = 2 },
                new Enrollment { EnrollmentId = 3, CourseId = 2, StudentId = 3 },
                new Enrollment { EnrollmentId = 4, CourseId = 2, StudentId = 4 },
                new Enrollment { EnrollmentId = 5, CourseId = 1, StudentId = 3 },
                new Enrollment { EnrollmentId = 6, CourseId = 2, StudentId = 1 }
            );
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }   
    }
}