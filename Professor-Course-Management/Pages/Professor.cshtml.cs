using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProfessorManagement.Models;
using System.Linq;
using System.Threading.Tasks;

public class ProfessorModel : PageModel
{
    private readonly ProfessorContext _context;

    public ProfessorModel(ProfessorContext context)
    {
        _context = context;
    }

    public SelectList? ProfessorsList { get; set; }
    public int? SelectedProfessor { get; set; }

    public async Task OnGetAsync()
    {
        var professors = await _context.Professors
                                       .Select(p => new { p.ID, p.FirstName })
                                       .ToListAsync();
        ProfessorsList = new SelectList(professors, "ID", "FirstName");
    }

    public async Task<IActionResult> OnPostAsync()
{
    if (SelectedProfessor.HasValue)
    {
        var professor = await _context.Professors
                                      .FirstOrDefaultAsync(p => p.ID == SelectedProfessor.Value);

        if (professor != null)
        {
            TempData["SelectedProfessorMessage"] = $"You Selected: {professor.FirstName} {professor.LastName}";
        }
        else
        {
            TempData["SelectedProfessorMessage"] = "Selected professor not found.";
        }
    }

    ProfessorsList = new SelectList(await _context.Professors
                                                  .Select(p => new { p.ID, p.FirstName })
                                                  .ToListAsync(), "ID", "FirstName");

    return Page();
}
}