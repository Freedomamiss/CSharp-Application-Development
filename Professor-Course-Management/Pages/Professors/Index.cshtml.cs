using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProfessorManagement.Models;

namespace lab_11_aballinger1.Pages_Professors
{
    public class IndexModel : PageModel
    {
        private readonly ProfessorManagement.Models.ProfessorContext _context;

        public IndexModel(ProfessorManagement.Models.ProfessorContext context)
        {
            _context = context;
        }

        public IList<Professor> Professor { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Professor = await _context.Professors.ToListAsync();
        }
    }
}
