using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Wt12Auth_pekarskaya.Pages.Profile;

public class IndexModel : PageModel
{
    public string UserLogin { get; set; } = "";

    public IActionResult OnGet()
    {
        var login = HttpContext.Session.GetString("UserLogin");
        if (string.IsNullOrEmpty(login)) return RedirectToPage("/Login/Index");
        UserLogin = login;
        return Page();
    }

    public IActionResult OnPostLogout()
    {
        HttpContext.Session.Clear();
        return RedirectToPage("/Login/Index");
    }
}
