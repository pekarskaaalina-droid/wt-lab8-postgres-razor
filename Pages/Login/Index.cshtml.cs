using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Wt12Auth_pekarskaya.Data;

namespace Wt12Auth_pekarskaya.Pages.Login;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string Login { get; set; } = "";
    
    [BindProperty]
    public string Password { get; set; } = "";

    public string ErrorMessage { get; set; } = "";

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) 
            return Page();

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Login == Login && u.Password == Password);
        
        if (user != null)
        {
            HttpContext.Session.SetString("UserLogin", user.Login);
            return RedirectToPage("/Students/Index");
        }

        ErrorMessage = "Неверный логин или пароль";
        return Page();
    }
}