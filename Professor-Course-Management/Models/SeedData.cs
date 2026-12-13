using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace ProfessorManagement.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ProfessorContext(
                serviceProvider.GetRequiredService<DbContextOptions<ProfessorContext>>()))
            {
                // Seed Professors
                if (!context.Professors.Any())
                {
                    var professors = new Professor[]
                    {
                        new Professor { FirstName = "John", LastName = "Doe" },
                        new Professor { FirstName = "Jane", LastName = "Smith" },
                        new Professor { FirstName = "Emily", LastName = "Johnson" }
                    };

                    foreach (var professor in professors)
                    {
                        context.Professors.Add(professor);
                    }
                    context.SaveChanges();
                }

                // Seed Courses
                if (!context.Courses.Any())
                {
                    var professorJohn = context.Professors.FirstOrDefault(p => p.FirstName == "John" && p.LastName == "Doe");
                    var professorJane = context.Professors.FirstOrDefault(p => p.FirstName == "Jane" && p.LastName == "Smith");

                    // Ensure that professors are found before adding courses
                    if (professorJohn != null && professorJane != null)
                    {
                        var courses = new Course[]
                        {
                            new Course { Description = "Introduction to Programming", ProfessorId = professorJohn.ID },
                            new Course { Description = "Advanced Databases", ProfessorId = professorJane.ID },
                            // Add more courses as needed
                        };

                        foreach (var course in courses)
                        {
                            context.Courses.Add(course);
                        }
                        context.SaveChanges();
                    }
                }
            }
        }
    }
}