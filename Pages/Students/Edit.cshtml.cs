using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Wt12Auth_pekarskaya.Data;
using Wt12Auth_pekarskaya.Models;
using Microsoft.EntityFrameworkCore;

namespace Wt12Auth_pekarskaya.Pages.Students;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;
    public EditModel(AppDbContext context) => _context = context;

    [BindProperty]
    public Student Student { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var student = await _context.Students.FirstOrDefaultAsync(m => m.Id == id);
        if (student == null) return NotFound();
        Student = student;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        _context.Attach(Student).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return RedirectToPage("/Students/Index");
    }
}