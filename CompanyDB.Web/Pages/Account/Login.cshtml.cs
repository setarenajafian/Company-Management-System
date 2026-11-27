using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CompanyDB.Web.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompanyDB.Web.Pages.Account;

public sealed class LoginModel : PageModel
{
    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = UserStore.Validate(Input.Username, Input.Password);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "نام کاربری یا گذرواژه نادرست است.");
            return Page();
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(ClaimTypes.GivenName, user.DisplayName)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return RedirectToPage("/Index");
    }

    public sealed class LoginInput
    {
        [Required(ErrorMessage = "نام کاربری را وارد کنید.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "گذرواژه را وارد کنید.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
