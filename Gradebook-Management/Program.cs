using Microsoft.EntityFrameworkCore;
using System;
using midterm_part_2_aballinger1.Models;

using var context = new DBContext();
context.Database.Migrate();
var service = new GradebookService(context);

Console.WriteLine("Midterm part 2");
Console.Write("Please enter student ID # : ");
var studentIdInput = Console.ReadLine();

var student = service.LoginOrRegister(studentIdInput);
if (student == null || (student.FirstName == null && student.LastName == null))
{
    Console.WriteLine("Student not found. Please try a different number.");
    return;
}
else
{
    Console.WriteLine($"Welcome {student.FirstName} {student.LastName}");
}

bool runProgram = true;
while (runProgram)
{
    Console.WriteLine("\nGradebook Menu:");
    Console.WriteLine("1. List courses with students and GPAs");
    Console.WriteLine("2. Update student GPA");
    Console.WriteLine("3. Drop student from course (Extra Credit)");
    Console.WriteLine("4. Exit");
    Console.Write("Enter your choice: ");

    var choice = Console.ReadLine();
    if (choice == null) break;
    switch (choice)
    {
        case "1":
            service.ListCoursesWithStudentsAndGPAs();
            break;
        case "2":
            UpdateStudentGPA(service);
            break;
        case "3":
            DropStudentFromCourse(service);
            break;
        case "4":
            Console.WriteLine("Exiting the program.");
            runProgram = false;
            break;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
}

Console.WriteLine("Thank you");

void UpdateStudentGPA(GradebookService service)
{
    Console.Write("Enter the StudentId of the student whose GPA you want to update: ");
    if (int.TryParse(Console.ReadLine(), out int studentId))
    {
        Console.Write("Enter the CourseId for which you want to update the GPA: ");
        if (int.TryParse(Console.ReadLine(), out int courseId))
        {
            Console.Write("Enter the new GPA (0.0 to 4.0): ");
            if (double.TryParse(Console.ReadLine(), out double newGPA) && newGPA >= 0.0 && newGPA <= 4.0)
            {
                bool success = service.UpdateStudentGPA(studentId, courseId, newGPA);
                if (success)
                {
                    Console.WriteLine("Student GPA updated successfully.");
                }
                else
                {
                    Console.WriteLine("Student not found or invalid GPA. No changes were made.");
                }
            }
            else
            {
                Console.WriteLine("Invalid GPA format. Please enter a value between 0.0 and 4.0.");
            }
        }
        else
        {
            Console.WriteLine("Invalid CourseId format. Please enter a valid CourseId.");
        }
    }
    else
    {
        Console.WriteLine("Invalid StudentId format. Please enter a valid StudentId.");
    }
}

void DropStudentFromCourse(GradebookService service)
{
    Console.Write("Enter the StudentId of the student to drop from the course: ");
    if (int.TryParse(Console.ReadLine(), out int studentId))
    {
        Console.Write("Enter the CourseId of the course: ");
        if (int.TryParse(Console.ReadLine(), out int courseId))
        {
            bool success = service.DropStudentFromCourse(studentId, courseId);
            if (success)
            {
                Console.WriteLine("Student dropped from the course successfully.");
            }
            else
            {
                Console.WriteLine("Student not found or not enrolled in the course.");
            }
        }
        else
        {
            Console.WriteLine("Invalid CourseId format. Please enter a valid CourseId.");
        }
    }
    else
    {
        Console.WriteLine("Invalid StudentId format. Please enter a valid StudentId.");
    }
}
