using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using homework_6_aballinger1.Models;

namespace homework_6_aballinger1.Pages_Movies
{
    public class IndexModel : PageModel
    {
        private readonly homework_6_aballinger1.Models.MovieContext _context;

        public IndexModel(homework_6_aballinger1.Models.MovieContext context)
        {
            _context = context;
        }

        public IList<Movie> Movie { get;set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Movies != null)
            {
            Movie = await _context.Movies.ToListAsync();
            }
        }
    }
}