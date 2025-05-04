using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace TableTab.Pages
{
public class RegistrationModel : PageModel
{
    [BindProperty]
    public RegisterInput User { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Add user to database or whatever logic
        // For now, just redirect to a success page or show a message
        return RedirectToPage("/RegisterSuccess");
    }
}

public class RegisterInput
{
    [Required]
    [Display(Name = "Username")]
    public string Username { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }
}

}
