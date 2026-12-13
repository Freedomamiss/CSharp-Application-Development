using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProfessorManagement.Models;

namespace lab_11_aballinger1.Pages_Professors
{
    public class DetailsModel : PageModel
    {
        private readonly ProfessorManagement.Models.ProfessorContext _context;

        public DetailsModel(ProfessorManagement.Models.ProfessorContext context)
        {
            _context = context;
        }

        public Professor? Professor { get; set; } 

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Professor = await _context.Professors
                                      .Include(p => p.Courses)
                                      .FirstOrDefaultAsync(m => m.ID == id);

            if (Professor == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteCourseAsync(int? id, int courseId)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses.FindAsync(courseId);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { id = id });
        }
    }
}