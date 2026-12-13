using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProfessorManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace lab_11_aballinger1.Pages.Courses
{
    public class IndexModel : PageModel
    {
        private readonly ProfessorContext _context;

        public IndexModel(ProfessorContext context)
        {
            _context = context;
            Courses = new List<Course>(); // Initialize Courses as an empty list
        }

        public IList<Course> Courses { get; set; }

        public async Task OnGetAsync()
        {
            Courses = await _context.Courses
                                    .Include(c => c.Professor)
                                    .ToListAsync();
        }
    }
}