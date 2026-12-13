using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace midterm_part_2_aballinger1.Models
{
    public class GradebookService
    {
        private readonly DBContext _context;

        public GradebookService(DBContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Student LoginOrRegister(string? studentIdString)
        {
            if (string.IsNullOrWhiteSpace(studentIdString) || !int.TryParse(studentIdString, out int studentId))
                throw new ArgumentException("StudentId cannot be empty or invalid", nameof(studentIdString));

            var student = _context.Students.FirstOrDefault(u => u.StudentId == studentId);

            if (student == null)
            {
                student = new Student { StudentId = studentId };
                _context.Students.Add(student);
                _context.SaveChanges();
            }

            return student;
        }

        public void ListAllCourses()
        {
            var courses = _context.Courses.ToList();
            foreach (var course in courses)
            {
                Console.WriteLine(course.Name); 
            }
        }

        public void ListAllEnrollments()
        {
            var enrollments = _context.Enrollments.ToList();
            foreach (var enrollment in enrollments)
            {
                Console.WriteLine(enrollment);
            }
        }

        public List<Student> GetAllStudents()
        {
            return _context.Students.ToList();
        }

        public void ListCoursesWithStudentsAndGPAs()
        {
            var courses = _context.Courses
                                  .Include(c => c.Enrollments)
                                  .ThenInclude(e => e.Student)
                                  .ToList();

            foreach (var course in courses)
            {
                Console.WriteLine($"Course: {course.Name}"); 
                Console.WriteLine("Students:");

                foreach (var enrollment in course.Enrollments?.OrderByDescending(e => e.GPA) ?? Enumerable.Empty<Enrollment>())
                {
                    if (enrollment.Student != null)
                    {
                        Console.WriteLine($"{enrollment.Student.FirstName} {enrollment.Student.LastName} - GPA: {enrollment.GPA}");
                    }
                    else
                    {
                        Console.WriteLine($"Unknown Student - GPA: {enrollment.GPA}");
                    }
                }
                Console.WriteLine();
            }
        }

        public bool UpdateStudentGPA(int studentId, int courseId, double newGPA)
        {
            if (newGPA < 0.0 || newGPA > 4.0)
                return false;

            var enrollment = _context.Enrollments.FirstOrDefault(e => e.StudentId == studentId && e.CourseId == courseId);

            if (enrollment != null)
            {
                enrollment.GPA = newGPA;
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public bool DropStudentFromCourse(int studentId, int courseId)
        {
            var enrollment = _context.Enrollments.FirstOrDefault(e => e.StudentId == studentId && e.CourseId == courseId);
            if (enrollment != null)
            {
                _context.Enrollments.Remove(enrollment);
                _context.SaveChanges();
                return true;
            }
            return false;
        }
    }
}