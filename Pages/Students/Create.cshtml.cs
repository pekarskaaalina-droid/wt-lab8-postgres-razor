using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Wt12Auth_pekarskaya.Data;
using Wt12Auth_pekarskaya.Models;

namespace Wt12Auth_pekarskaya.Pages.Students;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context;
    public CreateModel(AppDbContext context) => _context = context;

    [BindProperty]
    public Student NewStudent { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        _context.Students.Add(NewStudent);
        await _context.SaveChangesAsync();
        return RedirectToPage("/Students/Index");
    }
}