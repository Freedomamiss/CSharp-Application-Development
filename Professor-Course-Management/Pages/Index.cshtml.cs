using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProfessorManagement.Models; 
using System.Collections.Generic;
using System.Threading.Tasks;

namespace lab_11_aballinger1.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ProfessorContext _context;

        public IndexModel(ProfessorContext context)
{
    _context = context;
    Professors = new List<Professor>(); // Initialize the list here
}

        public IList<Professor> Professors { get; set; }

        public async Task OnGetAsync()
        {
            Professors = await _context.Professors.ToListAsync();
        }
    }
}