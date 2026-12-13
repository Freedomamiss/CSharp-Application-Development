using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProfessorManagement.Models;
using System.Threading.Tasks;

namespace lab_11_aballinger1.Pages.Courses
{
    public class AddCourseModel : PageModel
    {
        private readonly ProfessorContext _context;
        public AddCourseModel(ProfessorContext context)
        {
            _context = context;
            Course = new Course(); // Initialize to avoid null warnings
        }

        [BindProperty]
        public Course Course { get; set; }

        public SelectList ProfessorsList { get; set; } = default!; // Initialize to avoid null warnings

        public async Task OnGetAsync()
        {
            ProfessorsList = new SelectList(await _context.Professors.ToListAsync(), "ID", "FullName");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Course.Professor");
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            _context.Courses.Add(Course);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
