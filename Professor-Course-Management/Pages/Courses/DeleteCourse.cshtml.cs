using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProfessorManagement.Models;

namespace lab_11_aballinger1.Pages.Courses
{
    public class DeleteCourseModel : PageModel
    {
        private readonly ProfessorContext _context;

        public DeleteCourseModel(ProfessorContext context)
        {
            _context = context;
            CoursesList = new SelectList(Enumerable.Empty<SelectListItem>()); // Initialize CoursesList to avoid null warning
        }

        [BindProperty]
        public int SelectedCourseId { get; set; }
        public SelectList CoursesList { get; set; }

        public async Task OnGetAsync()
        {
            var courses = await _context.Courses
                                        .Include(c => c.Professor)
                                        .Select(c => new { c.CourseId, CourseInfo = c.Description + " (" + c.Professor.FirstName + " " + c.Professor.LastName + ")" })
                                        .ToListAsync();

            CoursesList = new SelectList(courses, "CourseId", "CourseInfo");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var courseToRemove = await _context.Courses.FindAsync(SelectedCourseId);
            if (courseToRemove != null)
            {
                _context.Courses.Remove(courseToRemove);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index"); 
        }
    }
}