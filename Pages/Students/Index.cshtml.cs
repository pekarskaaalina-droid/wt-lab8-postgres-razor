using Microsoft.AspNetCore.Mvc.RazorPages;
using Wt8RazorPages_pekarskaya.Data;
using Wt8RazorPages_pekarskaya.Models;

namespace Wt8RazorPages_pekarskaya.Pages.Students;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public IList<Student> Students { get;set; } = default!;
    
    // Свойство для хранения строки поиска
    public string? SearchString { get; set; }

    public void OnGet(string? searchString)
    {
        var students = _context.Students.AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            students = students.Where(s => s.FullName.Contains(searchString));
        }

        Students = students.ToList();
        SearchString = searchString;
    }
}